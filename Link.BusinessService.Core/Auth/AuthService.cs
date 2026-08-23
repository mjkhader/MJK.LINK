using Link.BusinessModel.Auth.Token;
using Link.BusinessModel.Core.Auth.Model;
using Link.BusinessModel.Core.Helper;
using Link.DataAccess.DBContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Link.BusinessService.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly JWT _jwt;
        private readonly HealthDbContext _dbContext;

        public AuthService(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, IOptions<JWT> jwt, HealthDbContext dbContext)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwt = jwt.Value;
            _dbContext = dbContext;
        }
        public async Task<AuthModel> RegisterAsync(RegisterModel model)
        {
            if (await _userManager.FindByEmailAsync(model.Email) is not null)
                return new AuthModel { Message = "Email is already regisstered" };

            if (await _userManager.FindByNameAsync(model.UserName) is not null)
                return new AuthModel { Message = "Username is already regisstered" };

            // Use a DB transaction so Identity and profile rows are persisted together.
            var roleName = string.IsNullOrWhiteSpace(model.Role) ? "User" : model.Role;

            using var tx = await _dbContext.Database.BeginTransactionAsync();

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = string.Empty;

                foreach (var error in result.Errors)
                {
                    errors += $"{error.Description}, ";
                }

                await tx.RollbackAsync();
                return new AuthModel { Message = errors };
            }

            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new ApplicationRole { Name = roleName });

            var addRoleResult = await _userManager.AddToRoleAsync(user, roleName);

            if (!addRoleResult.Succeeded)
            {
                await tx.RollbackAsync();
                return new AuthModel { Message = "Failed to assign role" };
            }

            // create profile row depending on role
            try
            {
                switch (roleName)
                {
                    case "Nutritionist":
                        var nutr = new Nutritionist
                        {
                            AspNetUserId = user.Id,
                            UserName = model.UserName,
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            Phone = model.Phone ?? string.Empty,
                            Email = model.Email
                        };
                        _dbContext.Nutritionists.Add(nutr);
                        break;
                    case "Restaurant":
                        var rest = new Restaurant
                        {
                            AspNetUserId = user.Id,
                            UserName = model.UserName,
                            Name = model.RestaurantName ?? model.UserName,
                            Phone = model.Phone ?? string.Empty
                        };
                        _dbContext.Restaurants.Add(rest);
                        break;
                    case "Driver":
                        var drv = new Driver
                        {
                            AspNetUserId = user.Id,
                            UserName = model.UserName,
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            Phone = model.Phone ?? string.Empty,
                            Email = model.Email,
                            VehicleType = model.VehicleType
                        };
                        _dbContext.Drivers.Add(drv);
                        break;
                    default:
                        var usr = new User
                        {
                            AspNetUserId = user.Id,
                            UserName = model.UserName,
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            Phone = model.Phone ?? string.Empty,
                            Email = model.Email
                        };
                        _dbContext.Users.Add(usr);
                        break;
                }

                await _dbContext.SaveChangesAsync();
                await tx.CommitAsync();
            }
catch
            {
                await tx.RollbackAsync();
                return new AuthModel { Message = "Failed to create profile" };
            }

            var jwtSecurityToken = await CreateJwtToken(user);

            return new AuthModel
            {
                Email = user.Email,
                ExpiresOn = jwtSecurityToken.ValidTo,
                IsAuthenticated = true,
                Roles = new List<string> { roleName },
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                Username = user.UserName
            };
        }
        public async Task<AuthModel> GetTokenAsync(TokenRequestModel model)
        {
            var authModel = new AuthModel();

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                authModel.Message = "Email or Password is incorrect";
                return authModel;
            }

            var jwtSecurityToken = await CreateJwtToken(user);

            var rolesList = await _userManager.GetRolesAsync(user);


            authModel.IsAuthenticated = true;
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            authModel.Email = user.Email;
            authModel.Username = user.UserName;
            authModel.ExpiresOn = jwtSecurityToken.ValidTo;


            authModel.Roles = rolesList.ToList();

            // Populate profile ids created during registration
            try
            {
                var aspId = user.Id;

                var profileUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.AspNetUserId == aspId);
                var profileNutritionist = await _dbContext.Nutritionists.FirstOrDefaultAsync(n => n.AspNetUserId == aspId);
                var profileRestaurant = await _dbContext.Restaurants.FirstOrDefaultAsync(r => r.AspNetUserId == aspId);
                var profileDriver = await _dbContext.Drivers.FirstOrDefaultAsync(d => d.AspNetUserId == aspId);

                authModel.UserId = profileUser?.Id;
                authModel.NutritionistId = profileNutritionist?.Id;
                authModel.RestaurantId = profileRestaurant?.Id;
                authModel.DriverId = profileDriver?.Id;
            }
            catch
            {
                // ignore profile lookup errors; token still returned
            }


            return authModel;
        }


        public async Task<string> AddRoleAsync(AddRoleModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user is null)
                return "Invalid user ID";

            var newRole = model.Role?.Trim();
            if (string.IsNullOrEmpty(newRole))
                return "Role Is Invalid";

            if (!await _roleManager.RoleExistsAsync(newRole))
                await _roleManager.CreateAsync(new ApplicationRole { Name = newRole });

            if (await _userManager.IsInRoleAsync(user, newRole))
                return "User already assigned to this role";

            // Determine current profile role (if any)
            var profileRoles = new[] { "User", "Driver", "Nutritionist", "Restaurant" };
            var userRoles = await _userManager.GetRolesAsync(user);
            string currentProfileRole = null;
            foreach (var r in userRoles)
            {
                if (Array.IndexOf(profileRoles, r) >= 0)
                {
                    currentProfileRole = r;
                    break;
                }
            }

            // Assign the new role first
            var addRes = await _userManager.AddToRoleAsync(user, newRole);
            if (!addRes.Succeeded)
            {
                return "Failed to assign role";
            }

            // If profile role changed, migrate profile data between tables
            if (!string.IsNullOrEmpty(currentProfileRole) && currentProfileRole != newRole)
            {
                using var tx = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    var aspId = user.Id;

                    // helper: copy common fields
                    static void CopyCommon(dynamic src, dynamic dst)
                    {
                        try { dst.UserName = src.UserName; } catch { }
                        try { dst.FirstName = src.FirstName; } catch { }
                        try { dst.LastName = src.LastName; } catch { }
                        try { dst.Phone = src.Phone; } catch { }
                        try { dst.Email = src.Email; } catch { }
                    }

                    // Move from User -> other
                    if (currentProfileRole == "User")
                    {
                        var u = await _dbContext.Users.FirstOrDefaultAsync(x => x.AspNetUserId == aspId);
                        if (u != null)
                        {
                            if (newRole == "Driver")
                            {
                                var drv = new Driver { AspNetUserId = aspId };
                                CopyCommon(u, drv);
                                drv.VehicleType = null;
                                _dbContext.Drivers.Add(drv);
                                _dbContext.Users.Remove(u);
                            }
                            else if (newRole == "Nutritionist")
                            {
                                var nutr = new Nutritionist { AspNetUserId = aspId };
                                CopyCommon(u, nutr);
                                _dbContext.Nutritionists.Add(nutr);
                                _dbContext.Users.Remove(u);
                            }
                            else if (newRole == "Restaurant")
                            {
                                var rest = new Restaurant { AspNetUserId = aspId, Name = u.UserName };
                                CopyCommon(u, rest);
                                _dbContext.Restaurants.Add(rest);
                                _dbContext.Users.Remove(u);
                            }
                        }
                    }
                    // Move from Driver -> other
                    else if (currentProfileRole == "Driver")
                    {
                        var d = await _dbContext.Drivers.FirstOrDefaultAsync(x => x.AspNetUserId == aspId);
                        if (d != null)
                        {
                            if (newRole == "User")
                            {
                                var usr = new User { AspNetUserId = aspId };
                                CopyCommon(d, usr);
                                _dbContext.Users.Add(usr);
                                _dbContext.Drivers.Remove(d);
                            }
                            else if (newRole == "Nutritionist")
                            {
                                var nutr = new Nutritionist { AspNetUserId = aspId };
                                CopyCommon(d, nutr);
                                _dbContext.Nutritionists.Add(nutr);
                                _dbContext.Drivers.Remove(d);
                            }
                            else if (newRole == "Restaurant")
                            {
                                var rest = new Restaurant { AspNetUserId = aspId, Name = d.UserName };
                                CopyCommon(d, rest);
                                _dbContext.Restaurants.Add(rest);
                                _dbContext.Drivers.Remove(d);
                            }
                        }
                    }
                    // Move from Nutritionist -> other
                    else if (currentProfileRole == "Nutritionist")
                    {
                        var n = await _dbContext.Nutritionists.FirstOrDefaultAsync(x => x.AspNetUserId == aspId);
                        if (n != null)
                        {
                            if (newRole == "User")
                            {
                                var usr = new User { AspNetUserId = aspId };
                                CopyCommon(n, usr);
                                _dbContext.Users.Add(usr);
                                _dbContext.Nutritionists.Remove(n);
                            }
                            else if (newRole == "Driver")
                            {
                                var drv = new Driver { AspNetUserId = aspId };
                                CopyCommon(n, drv);
                                _dbContext.Drivers.Add(drv);
                                _dbContext.Nutritionists.Remove(n);
                            }
                            else if (newRole == "Restaurant")
                            {
                                var rest = new Restaurant { AspNetUserId = aspId, Name = n.UserName };
                                CopyCommon(n, rest);
                                _dbContext.Restaurants.Add(rest);
                                _dbContext.Nutritionists.Remove(n);
                            }
                        }
                    }
                    // Move from Restaurant -> other
                    else if (currentProfileRole == "Restaurant")
                    {
                        var r = await _dbContext.Restaurants.FirstOrDefaultAsync(x => x.AspNetUserId == aspId);
                        if (r != null)
                        {
                            if (newRole == "User")
                            {
                                var usr = new User { AspNetUserId = aspId };
                                CopyCommon(r, usr);
                                _dbContext.Users.Add(usr);
                                _dbContext.Restaurants.Remove(r);
                            }
                            else if (newRole == "Driver")
                            {
                                var drv = new Driver { AspNetUserId = aspId };
                                CopyCommon(r, drv);
                                _dbContext.Drivers.Add(drv);
                                _dbContext.Restaurants.Remove(r);
                            }
                            else if (newRole == "Nutritionist")
                            {
                                var nutr = new Nutritionist { AspNetUserId = aspId };
                                CopyCommon(r, nutr);
                                _dbContext.Nutritionists.Add(nutr);
                                _dbContext.Restaurants.Remove(r);
                            }
                        }
                    }

                    await _dbContext.SaveChangesAsync();

                    // remove old profile role from Identity
                    if (!string.IsNullOrEmpty(currentProfileRole))
                        await _userManager.RemoveFromRoleAsync(user, currentProfileRole);

                    await tx.CommitAsync();
                }
                catch
                {
                    await tx.RollbackAsync();
                    // revert role assignment
                    await _userManager.RemoveFromRoleAsync(user, newRole);
                    return "Failed to migrate profile data";
                }
            }

            return string.Empty;
        }
        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = new List<Claim>();

            foreach (var role in roles)
                roleClaims.Add(new Claim("roles", role));

            var claims = new[]
            {
             new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
             new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
             new Claim(JwtRegisteredClaimNames.Email, user.Email),
             new Claim("uid", user.Id)
         }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(_jwt.DurationInDays),
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }
    }
}