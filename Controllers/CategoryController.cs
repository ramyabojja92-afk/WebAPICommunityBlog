using Microsoft.AspNetCore.Mvc;
using WebAPICommunityBlog.Data;
using WebAPICommunityBlog.Data.Entities;

namespace WebAPICommunityBlog.Controllers
{
    
        [Route("api/[controller]")]
        [ApiController]
        public class CategoryController : ControllerBase
        {
            private readonly AppDbContext _context;

            public CategoryController(AppDbContext context)
            {
                _context = context;
            }

            [HttpPost]
            public IActionResult Create(Category category)
            {
                _context.Categories.Add(category);
                _context.SaveChanges();

                return Ok(category);
            }

            [HttpGet]
            public IActionResult GetAll()
            {
                return Ok(_context.Categories.ToList());
            }
        }
    }

