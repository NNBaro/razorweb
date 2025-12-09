using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NNB.Helpers;
using razorweb.Models;


namespace razorweb.Pages_Blog
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly razorweb.Models.MyBlogContext _context;

        public IndexModel(razorweb.Models.MyBlogContext context)
        {
            _context = context;
        }
        public PagingModel Paging { get; set; } = default!;

        public IList<Article> Article { get; set; } = default!;

        public const int PAGE_SIZE = 15;

        [BindProperty(SupportsGet = true, Name = "p")]        
        public int currentPage { get; set; } 

        public int countPages { get; set; }

        public async Task OnGetAsync(string? searchString)

        {
            // Article = await _context.Articles.ToListAsync();

            int totaArticles = await _context.Articles.CountAsync();
            countPages = (int)Math.Ceiling((double)totaArticles / PAGE_SIZE);

            if (currentPage < 1) currentPage = 1;
            if (currentPage > countPages) currentPage = countPages;
            var qr = (from a in _context.Articles
                     orderby a.Created descending
                     select a).Skip((currentPage - 1) * PAGE_SIZE).Take(PAGE_SIZE);
            if (!string.IsNullOrEmpty(searchString))
            {
                Article = qr.Where(a => a.Title.Contains(searchString)).ToList();
            }
            else
            {
                Article = await qr.ToListAsync();
            }
            
        }
    }
}
