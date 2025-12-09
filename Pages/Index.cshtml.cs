
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using razorweb.Models;

namespace razorweb.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly MyBlogContext myContext;
    public IndexModel(ILogger<IndexModel> logger, MyBlogContext _myContext)
    {
        _logger = logger;
        myContext = _myContext;
    }

    public IList<Article> Posts { get; set; } = new List<Article>();

    public void OnGet()
    {
        var posts = (from a in myContext.Articles
                     orderby a.Created descending
                     select a).ToList();
        ViewData["Posts"] = posts;
    }
}
