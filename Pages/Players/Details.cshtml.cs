using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab12_12auth_validation_lyashuk.Data;
using wt_lab12_12auth_validation_lyashuk.Models;

namespace wt_lab12_12auth_validation_lyashuk.Pages.Players;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public Player? Player { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        Player = await _context.Players.FindAsync(id.Value);
        if (Player == null)
        {
            return NotFound();
        }

        return Page();
    }
}