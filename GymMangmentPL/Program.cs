using GymMangmentBLL;
using GymMangmentDAL.Data.Contexts;
using GymMangmentDAL.Data.DataSeed;
using GymMangmentDAL.Entites;
using GymMangmentDAL.Reposatories.Class;
using GymMangmentDAL.Reposatories.Interface;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GymMangmentPL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<GymDbcontext>(options =>
            {
                //options.UseSqlServer("Server = .; Database =GymMangmentGroup01 ; Trusted_Connection = true; TrustServerCertificate=true"); 

                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));


            });

            //builder.Services.AddScoped<IGenaricReposatory<Member>, GenaricReposatory<Member>>(); 

            //builder.Services.AddScoped(typeof(GenaricReposatory<>),typeof(GenaricReposatory<>));
            //builder.Services.AddScoped(typeof(IGenaricReposatory<>),typeof(GenaricReposatory<>));
           
            //builder.Services.AddScoped<IPlanReposatory,PlanPorsatories>();

            builder.Services.AddScoped<IUniteOfWork, UniteOfWork>();
            builder.Services.AddScoped<ISesstionReposatory,SesstionReposatory>();
            builder.Services.AddAutoMapper(x => x.AddProfile(new MappingProfile()));

            var app = builder.Build();

            #region SeedData-migrateDB

          using var Scoped= app.Services.CreateScope();

            var dbContext = Scoped.ServiceProvider.GetRequiredService<GymDbcontext>();
            var PindingMigratoins= dbContext.Database.GetPendingMigrations();
            if(PindingMigratoins?.Any()??false)
                dbContext.Database.Migrate();

            GymDbContextDataSeeding.DataSeed(dbContext);


            #endregion





            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "Trainer",
                pattern: "coach/{action}",
                defaults :new {controllers= "Trainer" , action = "Index" })
                .WithStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
