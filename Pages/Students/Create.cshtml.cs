using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Wt5Final.Models;
namespace Wt5Final.Pages.Students;
public class CreateModel : PageModel
{
    [BindProperty] public Student NewStudent { get; set; } = new();
    public void OnGet() { }
    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        NewStudent.Id = StudentStore.Students.Any() ? StudentStore.Students.Max(s => s.Id) + 1 : 1;
        StudentStore.Students.Add(NewStudent);
        return RedirectToPage("/Students/Index");
    }
}
