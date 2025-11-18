using BankingSystemWebAPI.Models.Entities;
using BankingSystemWebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystemWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly CustomerService _customerService = new CustomerService();
    
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _customerService.GetCustomersAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await _customerService.GetCustomerByIdAsync(id);
        if (customer == null)
            return NotFound();

        return Ok(customer);
    }

    [HttpPost]
    public async Task<IActionResult> Post(Customer customer)
    {
        if (customer == null)
            return BadRequest();

        await _customerService.AddCustomerAsync(customer);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpPut]
    public async Task<IActionResult> Update(Customer customer)
    {
        await _customerService.UpdateCustomerAsync(customer);
        return Ok("Customer updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _customerService.GetCustomerByIdAsync(id);
        if (existing == null)
            return NotFound($"Customer with id {id} not found");

        await _customerService.DeleteCustomerAsync(id);
        return NoContent();
    }
    
}