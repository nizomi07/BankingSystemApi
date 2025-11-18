using BankingSystemWebAPI.Models.Entities;

namespace BankingSystemWebAPI.Services;

public interface IAccountService
{
    public Task AddAccountAsync(Account account);
    public Task UpdateAccountAsync(Account account);
    public Task DeleteAccountAsync(int id);
    public Task<Account> GetAccountByIdAsync(int id);
    public Task<IEnumerable<Account>> GetAccountsAsync();
}