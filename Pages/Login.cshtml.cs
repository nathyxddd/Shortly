using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shortly.Application.Interfaces;

namespace Shortly.Pages;

public class LoginModel : PageModel
{
    private readonly IUserService _userService;
    public string? ErrorMessage { get; set; }

    public LoginModel(IUserService userService)
    {
        _userService = userService;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string email, string password)
    {
        try
        {
            await _userService.Login(email, password);
            return RedirectToPage("/Index");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}
