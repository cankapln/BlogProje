using BlogV1.Context;
using BlogV1.Identity;
using BlogV1.Models;
using BlogV1.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BlogV1.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly BlogDbContext _context;
        private readonly UserManager<BlogIdentityUser> _userManager;
        private readonly SignInManager<BlogIdentityUser> _signInManager;

        public AdminController(BlogDbContext context, UserManager<BlogIdentityUser> userManager, SignInManager<BlogIdentityUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            var dashboard = new DashboardViewModel();

            var toplamblogsayisi = _context.Blogs.Count();
            var toplamgoruntulenme = _context.Blogs.Select(x => x.ViewCount).Sum();
            var count = _context.Blogs.Count();
            var encokgoruntulenenblog = _context.Blogs.OrderByDescending(x => x.ViewCount).FirstOrDefault()?.Name; // Null kontrolü ekledim
            var ensonyayinlananblog = _context.Blogs.OrderByDescending(x => x.PublishDate).FirstOrDefault();
            var toplamyorumsayisi = _context.Comments.Count();
            var encokyorumalanblogId = _context.Comments.GroupBy(x => x.BlogId).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
            var ebcokyorumalanblog = _context.Blogs.Where(x => x.Id == encokyorumalanblogId).FirstOrDefault();
            var bugunyapilanyorumsayisi = _context.Comments.Where(x => x.PublishDate.Date == DateTime.Now.Date).Count();

            dashboard.TotalBlogCount = toplamblogsayisi;
            dashboard.TotalViewCount = toplamgoruntulenme;
            dashboard.MostViewedBlog = encokgoruntulenenblog;
            dashboard.LatesBlog = ensonyayinlananblog;
            dashboard.TotalCommentCount = toplamyorumsayisi;
            dashboard.TodayCommentCount = bugunyapilanyorumsayisi;
            dashboard.MostCommentedBlog = ebcokyorumalanblog; 

            return View(dashboard);
        }
        public IActionResult Blogs()
        {
            var blogs = _context.Blogs.ToList();
            return View(blogs);
        }
        public IActionResult EditBlog(int id)
        {
            var blog = _context.Blogs.Where(x => x.Id == id).FirstOrDefault();
            return View(blog);
        }

        //Blog Silme İşlemi
        public IActionResult DeleteBlog(int id)
        {
            var blog = _context.Blogs.Where(x => x.Id == id).FirstOrDefault();
            _context.Blogs.Remove(blog);
            _context.SaveChanges();
            return RedirectToAction("Blogs");
        }

        //edit post işlemi
        [HttpPost]
        public IActionResult EditBlog(Blog model)
        {
            var blog = _context.Blogs.Where(x => x.Id == model.Id).FirstOrDefault();
            blog.Name = model.Name;
            blog.Description = model.Description;
            blog.Tags = model.Tags;
            blog.ImageUrl = model.ImageUrl;
            _context.SaveChanges();
            return RedirectToAction("Blogs");
        }

        //status ac kapa blog
        public IActionResult ToggleStatus(int id)
        {
            var blog = _context.Blogs.Where(x => x.Id == id).FirstOrDefault();
            if(blog.Status == 1)
            {
                blog.Status = 0;
            }else
            {
                blog.Status=1;
            }
            _context.SaveChanges();
    
            return RedirectToAction("Blogs");
        }

        public IActionResult CreateBlog()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBlog(Blog model)
        {
            model.PublishDate = DateTime.Now;
            model.Status = 1 ;
            _context.Blogs.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Blogs");
        }
        public IActionResult Comments(int? blogid)
        {
            var comments = new List<Comment>();
            if(blogid == null)
            {
                 comments = _context.Comments.ToList();

            }
            else
            {
                 comments = _context.Comments.Where(x => x.BlogId == blogid).ToList();
            }
                return View(comments);
        }
        public IActionResult DeleteComment(int id)
        {

            var comment = _context.Comments.Where(x => x.Id == id).FirstOrDefault();
            _context.Comments.Remove(comment);
            _context.SaveChanges();
            return RedirectToAction("Comments");
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.Password == model.RePassword)
            {
                var user = new BlogIdentityUser
                {
                    Name = model.Name,
                    Surname = model.Surname,
                    Email = model.Email,
                    UserName = model.Email,
                    
                };
                var result = await _userManager.CreateAsync(user,model.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View();
                }
            }
            else
            {
                return View();
            }

        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index","Blogs");
        }

        public IActionResult Contact()
        {
            var Contact = _context.Contacts.ToList();
            return View(Contact);
        }
    }
}
