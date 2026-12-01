using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab8_8razor_postgresql_besman.Data;   // Ваше пространство имен Data
using wt_lab8_8razor_postgresql_besman.Models; // Ваше пространство имен Models

namespace wt_lab8_8razor_postgresql_besman.Pages.BankAccounts;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    // 1. Свойство для поиска (связывается с формой)
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    // Список для отображения
    public List<BankAccount> BankAccounts { get; set; } = new();

    public async Task OnGetAsync()
    {
        // 2. Формируем запрос
        var query = _context.BankAccounts.AsQueryable();

        // 3. Если есть строка поиска — фильтруем (по Владельцу или Номеру счета)
        if (!string.IsNullOrWhiteSpace(Search))
        {
            query = query.Where(b => b.Owner.Contains(Search) || b.AccountNumber.Contains(Search));
        }

        // 4. Сортируем и сохраняем результат
        BankAccounts = await query
            .OrderBy(b => b.Id)
            .ToListAsync();
    }
}