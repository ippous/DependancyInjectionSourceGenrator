using System;
using InjectionSourceGenerator.Attributes;
using Microsoft.Extensions.Logging;

namespace SampleApp
{
    public interface ICustomerRepository
    {
        void Save(string name);
    }

    public class CustomerRepository : ICustomerRepository
    {
        public void Save(string name)
        {
            Console.WriteLine($"Customer '{name}' saved.");
        }
    }

    [Register(typeof(ICustomerService), ServiceLifetime.Scoped)]
    public partial class CustomerService : ICustomerService
    {
        [Inject] private readonly ICustomerRepository _repository;
        [Inject] private readonly ILogger<CustomerService> _logger;

        public void AddCustomer(string name)
        {
            _logger.LogInformation($"Adding customer: {name}");
            _repository.Save(name);
        }
    }

    public interface ICustomerService
    {
        void AddCustomer(string name);
    }
}
