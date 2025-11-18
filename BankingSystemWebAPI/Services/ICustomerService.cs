using BankingSystemWebAPI.Models.Entities;

namespace BankingSystemWebAPI.Services;

public interface ICustomerService
{
    public Task AddCustomerAsync(Customer customer);
    public Task DeleteCustomerAsync(int id);
    public Task UpdateCustomerAsync(Customer customer);
    public Task<Customer> GetCustomerByIdAsync(int id);
    public Task<IEnumerable<Customer>> GetCustomersAsync();
}