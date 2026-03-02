using Api.PL.Helper;
using Core;
using Core.Enteties;
using Core.Entities;
using Core.Enums;
using Core.Repository;
using Core.ServiceContract;
using EducationalPlatform.DTO;
using EduMaster.App.Helper;
using EduMaster.App.SignalR;
using Fawaterak.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Repository;
using Repository.Repository;
using RepositoryProject.Repository;
using Service;
using Services;
using System.Text;
using System.Text.Json.Serialization;

namespace EduMaster.App
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            #region CORS Configuration
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAllPolicy", policy =>
                {
                    policy.AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowAnyOrigin(); // ›Ì »Ì∆… «·≈‰ «Ã° ÌÃ»  ÕœÌœ «·„’«œ— «·„”„ÊÕ »Â«
                });
            });
            #endregion
            #region Core Services Configuration

            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler=ReferenceHandler.IgnoreCycles;

                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

            builder.Services.AddHttpClient();

            builder.Services.AddDbContext<EduMasterDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            },ServiceLifetime.Scoped);
            builder.Services.ConfigureApplicationCookie(options =>
            {
                // Important for localhost testing and cross-site requests
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            builder.Services.Configure<FawaterakOptions>
                (
                  builder.Configuration.GetSection("Fawaterak")
                );

            builder.Services.AddHttpClient();
            builder.Services.AddScoped<IFawaterakPaymentService, FawaterakPaymentService>();


            #endregion
            #region Application Services DI

            builder.Services.AddAutoMapper(typeof(MappingProfile));

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
            builder.Services.AddScoped<IEmailService, EmailService>();

            builder.Services.Configure<ZoomSetting>(builder.Configuration.GetSection("Zoom"));
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<IZoomService, ZoomService>();
            builder.Services.AddScoped<IExamService, ExamService>();
           // builder.Services.AddScoped<IFileService, FileServices>();

            ;
            builder.Services.AddSignalR();
            // builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddScoped<IMessageService, MessageService>();

            //  ”ÃÌ· «·Œœ„«  «·√Œ—Ï
            builder.Services.AddScoped<ITokenServices, TokenServices>();
            builder.Services.AddScoped<IOtpService, OtpService>();
            builder.Services.AddScoped<IFawaterakPaymentService, FawaterakPaymentService>();
            //builder.Services.AddScoped<FawaterakPaymentService>();
            builder.Services.AddTransient<Core.ServiceContract.IEmailSender, Service.EmailSender>();


            #endregion
            #region Identity & Authentication

            builder.Services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<EduMasterDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                var keyString = builder.Configuration["Jwt:key"] ?? throw new InvalidOperationException("JWT key is not configured");
                var key = Encoding.UTF8.GetBytes(keyString);
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("Admin", policy => policy.RequireRole(UserRole.Admin.ToString()));
                options.AddPolicy("Student", policy => policy.RequireRole(UserRole.Student.ToString()));
                options.AddPolicy("Teacher", policy => policy.RequireRole(UserRole.Teacher.ToString()));
            });

            #endregion

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
           
            #region Swagger Configuration

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "EduMaster API", Version = "v1" });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your valid token.",
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        new string[] {}
                    }
                });
            });

            #endregion

            // ?? ??? ??? ????? ???
            builder.Services.AddDistributedMemoryCache();

            // ?? ???? ???? ??? ??? Session
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            app.UseSession();

            #region Update Database And Seeding
            async Task SeedDataAsync(IHost app)
            {
                using (var scope = app.Services.CreateScope())
                {
                    var services = scope.ServiceProvider;
                    var loggerFactory = services.GetRequiredService<ILoggerFactory>();
                    try
                    {
                        var userManager = services.GetRequiredService<UserManager<AppUser>>();
                        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                        var dbContext = services.GetRequiredService<EduMasterDbContext>();  
                        await dbContext.Database.MigrateAsync();
                        var logger = loggerFactory.CreateLogger<Program>();

                        // SEED ROLES
                        string[] roles = { "Admin", "Student", "Teacher" };
                        foreach (var role in roles)
                        {
                            if (!await roleManager.RoleExistsAsync(role))
                            {
                                await roleManager.CreateAsync(new IdentityRole(role));
                            }
                        }

                        // SEED ADMIN USER
                        var adminEmail = "naderrahoumah@gmail.com";
                        var adminUser = await userManager.FindByEmailAsync(adminEmail);
                        if (adminUser == null)
                        {
                            adminUser = new AppUser
                            {
                                UserName = adminEmail.Split('@')[0],
                                Email = adminEmail,
                                FullName= "Nader Rahoumah",
                                Role = UserRole.Admin,
                                EmailConfirmed = true

                            };
                            var adminResult = await userManager.CreateAsync(adminUser, "Admin123!");
                            if (adminResult.Succeeded)
                            {
                                await userManager.AddToRoleAsync(adminUser, "Admin");
                                logger.LogInformation("Admin user created successfully");
                            }
                        }

                    
                        // SEED TEACHER USER
                        var teacherEmail = "teacher@test.com";
                        var teacherUser = await userManager.FindByEmailAsync(teacherEmail);
                        if (teacherUser == null)
                        {
                           
                            teacherUser = new AppUser
                            {
                                UserName = teacherEmail.Split('@')[0],
                                Email = teacherEmail,
                               FullName="Teacher Test",
                                Role = UserRole.Teacher,
                                PhoneNumber = "01100000000",
                                EmailConfirmed = true  
                            };

                            var teacherResult = await userManager.CreateAsync(teacherUser, "Teacher123!");
                            if (teacherResult.Succeeded)
                            {
                                await userManager.AddToRoleAsync(teacherUser, "Teacher");
                                logger.LogInformation("Teacher user created successfully");

                                 
                                var newTeacherProfile = new TeacherProfile
                                {
                                    UserId = teacherUser.Id,  
                                    Specelization = "Mathematics",
                                    Bio = "Experienced math teacher with 10 years of experience.",
                                    Rating = 4.5m
                                };

                                 
                                await dbContext.TeacherProfiles.AddAsync(newTeacherProfile);
                                await dbContext.SaveChangesAsync();  
                                logger.LogInformation("Teacher profile created and linked successfully");
                            }
                            else
                            {
                               
                                logger.LogError($"Failed to create teacher user: {string.Join(", ", teacherResult.Errors.Select(e => e.Description))}");
                            }
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        var logger = loggerFactory.CreateLogger<Program>();
                        logger.LogError(ex, "An Error Occurred During Data Seeding");
                    }
                }
            }
            await SeedDataAsync(app);

            #endregion

           
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("AllowAll");
            app.UseAuthentication();
            app.Use(async (context, next) =>
            {
                // ÿ»«⁄… „Õ ÊÏ ÂÌœ— «·„’«œﬁ…
                var authHeader = context.Request.Headers["Authorization"];
                System.Diagnostics.Debug.WriteLine($"--> Auth Header: {authHeader}");

                // ÿ»«⁄… Õ«·… «·„’«œﬁ… ··„” Œœ„
                System.Diagnostics.Debug.WriteLine($"--> User Is Authenticated: {context.User.Identity?.IsAuthenticated}");

                // ÿ»«⁄… «·‹ Claims ≈–« ﬂ«‰ «·„” Œœ„ „”Ã· œŒÊ·Â
                if (context.User.Identity?.IsAuthenticated ?? false)
                {
                    foreach (var claim in context.User.Claims)
                    {
                        System.Diagnostics.Debug.WriteLine($"--> Claim: {claim.Type} = {claim.Value}");
                    }
                }

                await next(context);
            });
            // -->> ‰Â«Ì… «·ﬂÊœ «·„÷«› <<--
            app.UseAuthorization();

          
            app.MapControllers();
            app.MapHub<NotificationHup>("/notificationHup");

            app.Run();
        }
    }
}
