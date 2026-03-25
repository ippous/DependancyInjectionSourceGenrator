
using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace SampleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var services = new ServiceCollection();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddLogging(builder => builder.AddConsole());
            // Normally, you'd want to call a generated registration extension here
            services.AddScoped<ICustomerService, CustomerService>();

            var provider = services.BuildServiceProvider();
            var customerService = provider.GetRequiredService<ICustomerService>();
            customerService.AddCustomer("Alice");
        }
    }
}
