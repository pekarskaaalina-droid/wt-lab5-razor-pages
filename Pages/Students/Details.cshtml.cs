using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Wt5Final.Models;
namespace Wt5Final.Pages.Students;
public class DetailsModel : PageModel
{
    public Student? Student { get; set; }
    public IActionResult OnGet(int id)
    {
        Student = StudentStore.Students.FirstOrDefault(s => s.Id == id);
        return Student == null ? NotFound() : Page();
    }
}
