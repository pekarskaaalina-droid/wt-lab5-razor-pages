using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Wt5Final.Models;
namespace Wt5Final.Pages.Students;
public class DeleteModel : PageModel
{
    public Student? Student { get; set; }
    public IActionResult OnGet(int id)
    {
        Student = StudentStore.Students.FirstOrDefault(s => s.Id == id);
        return Student == null ? NotFound() : Page();
    }
    public IActionResult OnPost(int id)
    {
        var student = StudentStore.Students.FirstOrDefault(s => s.Id == id);
        if (student != null) StudentStore.Students.Remove(student);
        return RedirectToPage("/Students/Index");
    }
}
