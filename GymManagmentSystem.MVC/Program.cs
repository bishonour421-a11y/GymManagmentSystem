using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using GymManagmentSystem.BLL;
using GymManagmentSystem.BLL.Extention;
using GymManagmentSystem.BLL.Profiles;
using GymManagmentSystem.BLL.Services.Analytics.Calsses;
using GymManagmentSystem.BLL.Services.Analytics.Interfaces;
using GymManagmentSystem.BLL.Services.Attachment.Classes;
using GymManagmentSystem.BLL.Services.Attachment.Interfaces;
using GymManagmentSystem.BLL.Services.Members.Classes;
using GymManagmentSystem.BLL.Services.Members.Interfaces;
using GymManagmentSystem.BLL.Services.Sessions;
using GymManagmentSystem.BLL.Services.Sessions.Classes;
using GymManagmentSystem.BLL.Services.Sessions.Interfaces;
using GymManagmentSystem.BLL.Validators.SessionValidators;
using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Data.DataSeed;
using GymManagmentSystem.DAL.Extentions;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Classes;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using GymManagmentSystem.PL;
using GymManagmentSystem.PL.Extentions;
using GymManagmentSystem.PL.Hubs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Reflection;

namespace GymManagmentSystem.MVC
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .CreateBootstrapLogger();

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                #region Dependancy Container
                // Add services to the container.
                builder.Services.AddControllersWithViews();

                builder.Services.AddDataAccess(builder.Configuration);

                builder.Services.AddBLLServices();

                builder.Services.AddAutoMapper(cfg => { }, typeof(MemberProfile).Assembly);

                builder.Services.AddScoped<IAnalyticsNotifier, AnalyticsNotifier>();

                builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
                {
                    //config.Password.RequireLowercase = true;
                    //config.Password.RequireUppercase = true;
                    //config.Password.RequiredLength = 6;

                    config.User.RequireUniqueEmail = true;
                    config.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
                    config.Lockout.MaxFailedAccessAttempts = 5;
                }).AddEntityFrameworkStores<GymDbContext>();

                //builder.Services.ConfigureApplicationCookie(option =>
                //{
                //    option.LoginPath = "/Account/Login";
                //    option.AccessDeniedPath = "/Account/AccessDenied";
                //});

                #endregion

                #region Validators Contatainer

                ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;

                builder.Services.AddFluentValidationAutoValidation();
                builder.Services.AddFluentValidationClientsideAdapters();
                builder.Services.AddValidatorsFromAssemblyContaining<CreateSessionViewModelValidator>();


                #endregion

                #region Logs To Console And Text File

                builder.AddAppLogging();

                #endregion

                builder.Services.AddSignalR();

                var app = builder.Build();

                app.MapHub<AnalyticsHub>("/hubs/analytics");

                await app.SeedDateAndApplyPendingMigrations();


                // Configure the HTTP request pipeline.
                if (!app.Environment.IsDevelopment())
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseRouting();

                app.UseAuthentication();
                app.UseAuthorization();

                app.MapStaticAssets();
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Account}/{action=Login}/{id?}")
                    .WithStaticAssets();

                await app.RunAsync();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application terminated unexpectedly");
            }
            finally
            {
                await Log.CloseAndFlushAsync();
            }
        }
    }
}
