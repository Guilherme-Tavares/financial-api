using Microsoft.AspNetCore.Mvc;
using FinancialApi.Models;
using FinancialApi.DTOs;

namespace FinancialApi.Controllers
{
    [Route("/expenses")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        public static List<Expense> expenses = new()
        {
            new Expense
            {
                Description = "Internet",
                Category = "Housing",
                Cost = 49.90m,
                DueDate = new DateOnly(2026, 02, 20),
                Status = "Paid",
                PaymentDate = new DateTime(2026, 02, 20)
            },
            new Expense
            {
                Description = "Internet",
                Category = "Housing",
                Cost = 49.90m,
                DueDate = new DateOnly(2026, 03, 20),
                Status = "Pending"
            },
            new Expense
            {
                Description = "Internet",
                Category = "Housing",
                Cost = 49.90m,
                DueDate = new DateOnly(2026, 04, 20),
                Status = "Pending"
            }
        };
        // Get all
        [HttpGet()]
        public ActionResult FindAll()
        {
            return Ok(expenses);
        }
        // Get by ID
        [HttpGet("{id}")]
        public ActionResult FindById(Guid id)
        {
            var expense = expenses.FirstOrDefault(x => x.Id == id);
            if (expense is null)
                return NotFound(new { message = $"Expense #{id} was not found." });

            return Ok(expense);
        }
        // Post
        [HttpPost()]
        public ActionResult Create([FromBody] ExpenseDto newExpense)
        {
            var expense = new Expense
            {
                Description = newExpense.Description,
                Category = newExpense.Category,
                Cost = newExpense.Cost,
                DueDate = newExpense.DueDate,
                Status = "Pending"
            };

            expenses.Add(expense);
            return Created("", newExpense);
        }
        // Update
        [HttpPut("{id}")]
        public ActionResult Update(Guid id, [FromBody] UpdateExpenseDto expenseDto)
        {
            var expense = expenses.FirstOrDefault(x => x.Id == id);
            if (expense is null)
                return NotFound(new { message = $"Expense #{id} was not found." });

            expense.Description = expenseDto.Description;
            expense.Category = expenseDto.Category;
            expense.Cost = expenseDto.Cost;
            expense.DueDate = expenseDto.DueDate;
            expense.Status = expenseDto.Status;
            expense.PaymentDate = expenseDto.PaymentDate;

            return Ok(expense);
        }
        // Delete
        [HttpDelete("{id}")]
        public ActionResult Remove(Guid id)
        {
            var expense = expenses.FirstOrDefault(d => d.Id == id);
            if (expense is null)
                return NotFound(new { message = $"Expense #{id} was not found." });

            expenses.Remove(expense);
            return NoContent();
        }
    }
}
