using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab12_12auth_validation_lyashuk.Data;
using wt_lab12_12auth_validation_lyashuk.Models;

namespace wt_lab12_12auth_validation_lyashuk.Pages.Players;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Player Player { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var player = await _context.Players.FindAsync(id.Value);
        if (player == null)
        {
            return NotFound();
        }

        Player = player;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existingPlayer = await _context.Players.FindAsync(Player.Id);
        if (existingPlayer == null)
        {
            return NotFound();
        }

        existingPlayer.Nickname = Player.Nickname;
        existingPlayer.Role = Player.Role;
        existingPlayer.Rating = Player.Rating;
        existingPlayer.IsActive = Player.IsActive;

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}