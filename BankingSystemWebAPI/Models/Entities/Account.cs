namespace BankingSystemWebAPI.Models.Entities;

public class Account
{
    public int Id { get; set; }
    public string? AccountNumber { get; set; }
    public string? AccountType { get; set; }
    public decimal Balance { get; set; }
    public int CustomerId { get; set; }
    
    public Account () { }

    public Account(string accountNumber, string accountType, decimal balance, int customerId)
    {
        AccountNumber = accountNumber;
        AccountType = accountType;
        Balance = balance;
        CustomerId = customerId;
    }
}