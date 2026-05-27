using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shortly.Application.Interfaces;
using Shortly.Domain.Entities;

namespace Shortly.Pages;

public class RegisterModel : PageModel
{
    private readonly IUserService _userService;
    public string? ErrorMessage { get; set; }

    public RegisterModel(IUserService userService)
    {
        _userService = userService;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string email, string password)
    {
        try
        {
            var user = new User(email, password);
            await _userService.Register(user);
            return RedirectToPage("/Login");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}
