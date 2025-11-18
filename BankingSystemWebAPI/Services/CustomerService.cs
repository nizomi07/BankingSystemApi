using BankingSystemWebAPI.Data;
using BankingSystemWebAPI.Models.Entities;
using Dapper;

namespace BankingSystemWebAPI.Services;

public class CustomerService : ICustomerService
{
    private readonly DataContext _context;

    public CustomerService()
    {
        _context = new DataContext();
    }
    
    public async Task AddCustomerAsync(Customer customer)
    {
        using var connection = _context.GetConnection();
        await connection.OpenAsync();

        string insertQuery = @"INSERT INTO customer(name, email, phone, address) VALUES(@name,  @email, @phone, @address);";
        await connection.ExecuteAsync(insertQuery, new { customer.Name, customer.Email, customer.Phone, customer.Address });
    }

    public async Task DeleteCustomerAsync(int id)
    {
        using var connection = _context.GetConnection();
        await connection.OpenAsync();
        
        string deleteQuery = @"DELETE FROM customer WHERE id = @id;";
        await connection.ExecuteAsync(deleteQuery, new { id });
    }

    public async Task UpdateCustomerAsync(Customer customer)
    {
        using var connection = _context.GetConnection();
        await connection.OpenAsync();
        
        string updateQuery = @"UPDATE customer SET name=@name, email=@email, phone=@phone, address=@address WHERE id = @id;";
        await connection.ExecuteAsync(updateQuery, new { customer.Name, customer.Email, customer.Phone, customer.Address, customer.Id});
    }

    public async Task<Customer> GetCustomerByIdAsync(int id)
    {
        using var connection = _context.GetConnection();
        await connection.OpenAsync();
        
        string getQuery = @"SELECT * FROM customer WHERE id = @id;";
        return await connection.QueryFirstOrDefaultAsync<Customer>(getQuery, new { id });
    }

    public async Task<IEnumerable<Customer>> GetCustomersAsync()
    {
        using var connection = _context.GetConnection();
        await connection.OpenAsync();
        
        string selectQuery = @"SELECT * FROM customer;";
        var result = await connection.QueryAsync<Customer>(selectQuery);
        return result.ToList();
    }
}