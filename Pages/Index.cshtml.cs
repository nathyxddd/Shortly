using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shortly.Application.Interfaces;
using Shortly.Domain.Entities;

namespace Shortly.Pages;

public class IndexModel : PageModel
{
    private readonly ILinkService _linkService;
    private readonly IUserService _userService;

    public string? ShortUrl { get; set; }
    public string? ErrorMessage { get; set; }

    public IndexModel(ILinkService linkService, IUserService userService)
    {
        _linkService = linkService;
        _userService = userService;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string url, string email)
    {
        try
        {
            var user = await _userService.GetUserByEmail(email);
            var shortCode = Guid.NewGuid().ToString("N")[..7];
            var link = new Link(url, shortCode, user.Id);
            var created = await _linkService.CreateLink(link);
            ShortUrl = $"{Request.Scheme}://{Request.Host}/r/{created.ShortUrl}";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        return Page();
    }
}
