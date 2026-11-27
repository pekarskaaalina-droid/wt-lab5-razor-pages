using Microsoft.AspNetCore.Mvc.RazorPages;
using Wt5Final.Models;
namespace Wt5Final.Pages.Students;
public class IndexModel : PageModel
{
    public List<Student> Students { get; set; } = new();
    public void OnGet() => Students = StudentStore.Students;
}
