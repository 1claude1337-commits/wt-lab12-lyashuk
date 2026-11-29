using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_lyashuk.Data;
using wt_lab12_12auth_validation_lyashuk.Models;

namespace wt_lab12_12auth_validation_lyashuk.Pages.Players;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Player> Players { get; set; } = new();

    public async Task OnGetAsync()
    {
        Players = await _context.Players
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player != null)
        {
            _context.Players.Remove(player);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}