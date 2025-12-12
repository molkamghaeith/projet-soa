using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SoapCore;
using BillingServiceDotnet.Services;

namespace BillingServiceDotnet
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSoapCore();
            services.AddScoped<IBillingService, BillingService>();
            services.AddControllers();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
                app.UseDeveloperExceptionPage();

            app.UseRouting();

            // === SOAP ENDPOINT ===
            app.UseSoapEndpoint<IBillingService>(
                "/soap/billingservice.asmx",           // URL de l’endpoint SOAP
                new SoapEncoderOptions(),
                SoapSerializer.XmlSerializer           // ou SoapSerializer.DataContractSerializer
            );

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();            // Pour les controllers REST si besoin
            });
        }
    }
}
