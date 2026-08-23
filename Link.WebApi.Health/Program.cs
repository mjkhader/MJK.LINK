using Link.BusinessModel.Core.Helper;
using Link.BusinessService.Auth;
using Link.BusinessService.Core.Token;
using Link.DataAccess.Core.Base;
using Link.DataAccess.Core.Repository.Interface.Meals;
using Link.DataAccess.DBContext;
using Link.DataAccess.Repository;
using Link.DataAccess.UnitOfWork;
using Link.Utilitty;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


#region Constants 

Constants.ConnectionString = builder.Configuration.GetConnectionString("HealthDB");
Constants.Swagger = builder.Configuration.GetValue<string>("Swagger");

#endregion

#region Configuration Database

var cs = builder.Configuration.GetConnectionString("HealthDB");
Console.WriteLine("===== DB CONNECTION STRING =====");
Console.WriteLine(cs);
Console.WriteLine("================================");

builder.Services.AddDbContext<HealthDbContext>(options =>
{
    options.UseSqlServer(Constants.ConnectionString);
});

// to know we will work with identity
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>()
    .AddEntityFrameworkStores<HealthDbContext>()
    .AddDefaultTokenProviders();


#endregion


builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

})
   .AddJwtBearer(o =>
   {
       o.RequireHttpsMetadata = false;
       o.SaveToken = false;
       o.TokenValidationParameters = new TokenValidationParameters
       {
           ValidateIssuerSigningKey = true,
           ValidateIssuer = true,
           ValidateAudience = true,
           ClockSkew = TimeSpan.Zero,
           ValidateLifetime = true,
           ValidIssuer = builder.Configuration["JWT:Issuer"],
           ValidAudience = builder.Configuration["JWT:Audience"],
           IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
       };
   });


//builder.Services.AddAuthorization(options =>
//{
//    // Project Management Permissions
//    options.AddPolicy(Permission.Project.Create, policy => policy.RequireClaim("permission", Permission.Project.Create));
//    options.AddPolicy(Permission.Project.Read, policy => policy.RequireClaim("permission", Permission.Project.Read));
//    options.AddPolicy(Permission.Project.Update, policy => policy.RequireClaim("permission", Permission.Project.Update));
//    options.AddPolicy(Permission.Project.Delete, policy => policy.RequireClaim("permission", Permission.Project.Delete));
//    options.AddPolicy(Permission.Project.AssignMember, policy => policy.RequireClaim("permission", Permission.Project.AssignMember));
//    options.AddPolicy(Permission.Project.ManageBudget, policy => policy.RequireClaim("permission", Permission.Project.ManageBudget));

//    // Task Management Permissions (demonstrating granularity)
//    options.AddPolicy(Permission.Task.Create, policy => policy.RequireClaim("permission", Permission.Task.Create));
//    options.AddPolicy(Permission.Task.Read, policy => policy.RequireClaim("permission", Permission.Task.Read));
//    options.AddPolicy(Permission.Task.Update, policy => policy.RequireClaim("permission", Permission.Task.Update));
//    options.AddPolicy(Permission.Task.Delete, policy => policy.RequireClaim("permission", Permission.Task.Delete));
//    options.AddPolicy(Permission.Task.AssignUser, policy => policy.RequireClaim("permission", Permission.Task.AssignUser));
//    options.AddPolicy(Permission.Task.UpdateStatus, policy => policy.RequireClaim("permission", Permission.Task.UpdateStatus));
//    options.AddPolicy(Permission.Task.Comment, policy => policy.RequireClaim("permission", Permission.Task.Comment));
//});


builder.Services.AddScoped<JwtTokenProvider>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddCors();

builder.Services.AddSwaggerGen(options =>
{
    // fisrt we can change the swagger UI that take name(string) the second documantaion info 
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "TestApi", //change the title
        Description = "My first api",
        TermsOfService = new Uri("https://www.google.com"),// terms of service
        Contact = new OpenApiContact
        {               //contact
            Name = "Muhammad",
            Email = "test@domain.com",
            Url = new Uri("https://www.google.com")
        },
        License = new OpenApiLicense
        {              //License
            Name = "My license",
            Url = new Uri("https://www.google.com")
        },

    });

    options.CustomSchemaIds(type => type.FullName); // to avoid the problem of same name class in different namespace
});


builder.Services.AddTransient(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddTransient <IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IDeliveryRepository, DeliveryRepository>();
builder.Services.AddScoped<IDriversRepository, DriversRepository>();
builder.Services.AddScoped<IDriverLocationRepository, DriverLocationRepository>();

builder.Services.AddScoped<IDietPlanRepository, DietPlanRepository>();

builder.Services.AddScoped<IDoctorRestaurantDiscountRepository, DoctorRestaurantDiscountRepository>();


builder.Services.AddScoped<IUserCondition, UserConditionIM>();
builder.Services.AddScoped<IConditionRepository, ConditionRepository>();

builder.Services.AddScoped<IMealRepository, MealRepository>();

builder.Services.AddScoped<IMealTagRepository, MealTagRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();

builder.Services.AddScoped<INutritionistRepository, NutritionistRepository>();
builder.Services.AddScoped<IPatientNutritionistRepository, PatientNutritionistRepository>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();

builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();

builder.Services.AddScoped<ISubscriptionDayMealRepository, SubscriptionDayMealRepository>();
builder.Services.AddScoped<ISubscriptionDayRepository, SubscriptionDayRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(c => c.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:3000"));

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
