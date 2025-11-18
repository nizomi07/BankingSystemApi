using BankingSystemWebAPI.Data;
using BankingSystemWebAPI.Models.Entities;
using Dapper;

namespace BankingSystemWebAPI.Services;

public class AccountService : IAccountService
{
    private readonly DataContext _context;

    public AccountService()
    {
        _context = new DataContext();
    }

    public async Task AddAccountAsync(Account account)
    {
        using var connection = _context.GetConnection();
        connection.OpenAsync();
        
        string insertQuery = "INSERT INTO account(accountNumber, accountType, balance, customerId) VALUES(@accountNumber, @accountType, @balance, @customerId);";
        await connection.ExecuteAsync(insertQuery, new {  account.AccountNumber, account.AccountType, account.Balance, account.CustomerId });
    }

    public async Task UpdateAccountAsync(Account account)
    {
        using var connection = _context.GetConnection();
        await connection.OpenAsync();
        
        string updateQuery = "UPDATE account SET accountNumber = @accountNumber, accountType = @accountType, balance = @balance WHERE id = @id;";
        await connection.ExecuteAsync(updateQuery, new { account.AccountNumber, account.AccountType, account.Balance, account.Id });
    }

    public async Task DeleteAccountAsync(int id)
    {
        using var connection = _context.GetConnection();
        await connection.OpenAsync();
        
        string deleteQuery = @"DELETE FROM account WHERE id = @id;";
        await connection.ExecuteAsync(deleteQuery, new { id });
    }

    public async Task<Account> GetAccountByIdAsync(int id)
    {
        using var connection = _context.GetConnection();
        await connection.OpenAsync();
        
        string getQuery = @"SELECT * FROM account WHERE id = @id;";
        return await connection.QueryFirstOrDefaultAsync<Account>(getQuery, new { id });
    }

    public async Task<IEnumerable<Account>> GetAccountsAsync()
    {
        using var connection = _context.GetConnection();
        await connection.OpenAsync();
        
        string selectQuery = @"SELECT * FROM account;";
        var result = await connection.QueryAsync<Account>(selectQuery);
        return result.ToList();
    }
}