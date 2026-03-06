using BusinessObjects.Models;
using DinhNgocThienRazorPages.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repositories.Repositories;


namespace DinhNgocThienRazorPages.Pages.Staff
{
    public class MyNewsModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepository;

        public MyNewsModel(INewsArticleRepository newsRepository)
        {
            _newsRepository = newsRepository;
        }

        public List<NewsArticle> MyNewsArticles { get; set; } = new List<NewsArticle>();

        public IActionResult OnGet()
        {
            var role = HttpContext.Session.GetInt32(SessionHelper.SessionKeyAccountRole);
            if (role != UserRoles.Staff)
            {
                return RedirectToPage("/Login");
            }

            var accountId = (short)HttpContext.Session.GetInt32(SessionHelper.SessionKeyAccountId)!;
            MyNewsArticles = _newsRepository.GetNewsArticlesByCreator(accountId);

            return Page();
        }
    }
}
