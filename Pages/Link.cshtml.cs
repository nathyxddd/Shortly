using Microsoft.AspNetCore.Mvc.RazorPages;
using Shortly.Application.Interfaces;
using Shortly.Domain.Entities;

namespace Shortly.Pages;

public class LinksModel : PageModel
{
    private readonly ILinkService _linkService;
    public List<Link> Links { get; set; } = new();

    public LinksModel(ILinkService linkService)
    {
        _linkService = linkService;
    }

    public async Task OnGetAsync()
    {
        Links = await _linkService.GetAllLinks();
    }
}
