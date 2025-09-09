namespace Assign02MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            var app = builder.Build();
            if(app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseRouting();
           // app.MapGet("/", () => "Hello World!");


            app.MapControllerRoute(name:"default",pattern:"{controller}/{action}/{Id:int?}",
                defaults:new {action="Index",controller="Movie"}
                //constraints: new {Id=@"d/2"}
                
                );

            app.Run();
        }
    }
}
