using BankingSystemWebAPI.Models.Entities;
using BankingSystemWebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystemWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly AccountService _accountService = new AccountService();
    
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _accountService.GetAccountsAsync();
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var account = await _accountService.GetAccountByIdAsync(id);
        if (account == null)
            return NotFound();

        return Ok(account);
    }

    [HttpPost]
    public async Task<IActionResult> Post(Account account)
    {
        if (account == null)
            return BadRequest();

        await _accountService.AddAccountAsync(account);
        return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
    }

    [HttpPut]
    public async Task<IActionResult> Update(Account account)
    {
        await _accountService.UpdateAccountAsync(account);
        return Ok("Account updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _accountService.GetAccountByIdAsync(id);
        if (existing == null)
            return NotFound($"Account with id {id} not found");

        await _accountService.DeleteAccountAsync(id);
        return NoContent();
    }
}