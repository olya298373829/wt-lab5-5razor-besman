using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab8_8razor_postgresql_besman.Data;
using wt_lab8_8razor_postgresql_besman.Models;

namespace wt_lab8_8razor_postgresql_besman.Pages.BankAccounts;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public BankAccount BankAccount { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // Используем FindAsync для поиска по ID (как требует лаба)
        var bankaccount = await _context.BankAccounts.FindAsync(id);
        
        if (bankaccount == null)
        {
            return NotFound();
        }
        else
        {
            BankAccount = bankaccount;
        }
        return Page();
    }
}