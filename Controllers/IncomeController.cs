using Microsoft.AspNetCore.Mvc;
using FinancialApi.Models;
using FinancialApi.DTOs;

namespace FinancialApi.Controllers
{
    [Route("/incomes")]
    [ApiController]
    public class IncomeController : ControllerBase
    {
        public static List<Income> incomes = new()
        {
            new Income
            {
                Description = "Monthly Salary",
                Category = "Employment",
                Amount = 5000.00m,
                EstimatedDate = new DateOnly(2026, 03, 05),
                Note = "Regular monthly paycheck",
                Status = "Received",
                ReceivedDate = new DateTime(2026, 03, 05)
            },
            new Income
            {
                Description = "Freelance Project",
                Category = "Self-Employment",
                Amount = 1200.00m,
                EstimatedDate = new DateOnly(2026, 03, 15),
                Note = "Web development project for client",
                Status = "Pending"
            },
            new Income
            {
                Description = "Investment Dividends",
                Category = "Investments",
                Amount = 350.50m,
                EstimatedDate = new DateOnly(2026, 03, 20),
                Note = "Quarterly dividend payment",
                Status = "Pending"
            }
        };
        // Get all
        [HttpGet()]
        public ActionResult FindAll()
        {
            return Ok(incomes);
        }
        // Get by ID
        [HttpGet("{id}")]
        public ActionResult FindById(Guid id)
        {
            var income = incomes.FirstOrDefault(x => x.Id == id);
            if (income is null)
                return NotFound(new { message = $"Income #{id} was not found." });

            return Ok(income);
        }
        // Post
        [HttpPost()]
        public ActionResult Create([FromBody] IncomeDto newIncome)
        {
            var income = new Income
            {
                Description = newIncome.Description,
                Category = newIncome.Category,
                Amount = newIncome.Amount,
                EstimatedDate = newIncome.EstimatedDate,
                Note = newIncome.Note,
                Status = "Pending"
            };

            incomes.Add(income);
            return Created("", newIncome);
        }
        // Update
        [HttpPut("{id}")]
        public ActionResult Update(Guid id, [FromBody] UpdateIncomeDto incomeDto)
        {
            var income = incomes.FirstOrDefault(x => x.Id == id);
            if (income is null)
                return NotFound(new { message = $"Income #{id} was not found." });

            income.Description = incomeDto.Description;
            income.Category = incomeDto.Category;
            income.Amount = incomeDto.Amount;
            income.EstimatedDate = incomeDto.EstimatedDate;
            income.Note = incomeDto.Note;
            income.Status = incomeDto.Status;
            income.ReceivedDate = incomeDto.ReceivedDate;

            return Ok(income);
        }
        // Delete
        [HttpDelete("{id}")]
        public ActionResult Remove(Guid id)
        {
            var income = incomes.FirstOrDefault(x => x.Id == id);
            if (income is null)
                return NotFound(new { message = $"Income #{id} was not found." });

            incomes.Remove(income);
            return NoContent();
        }
    }
}
