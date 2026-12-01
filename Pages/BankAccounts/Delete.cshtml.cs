using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab8_8razor_postgresql_besman.Data;
using wt_lab8_8razor_postgresql_besman.Models;

namespace wt_lab8_8razor_postgresql_besman.Pages.BankAccounts;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public BankAccount BankAccount { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // Используем FindAsync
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // Используем FindAsync
        var bankaccount = await _context.BankAccounts.FindAsync(id);
        if (bankaccount != null)
        {
            BankAccount = bankaccount;
            _context.BankAccounts.Remove(BankAccount);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}