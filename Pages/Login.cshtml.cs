using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MidtermLogIn.Models;

namespace MidtermLogIn.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]

        public Users Users { get; set; } = new Users();
        public IActionResult OnPost()
        {
            if(Users.Username == "Admin" && Users.Password == "Admin123")
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }
    }
}
