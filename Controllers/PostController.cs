using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPICommunityBlog.Core.Interfaces;
using WebAPICommunityBlog.Data.DTOs;
using WebAPICommunityBlog.Data.Entities;

namespace WebAPICommunityBlog.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpPost]
        public IActionResult Create(PostCreateDto dto)
        {
            var post = _postService.Create(dto);
            return Ok(post);
        }
       

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_postService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var post = _postService.GetById(id);
            if (post == null) return NotFound();
            return Ok(post);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, PostCreateDto dto)
        {
            var updatedPost = _postService.Update(id, dto);

            if (updatedPost == null)
                return NotFound();

            return Ok(updatedPost);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _postService.Delete(id);
            if (!deleted) return NotFound();
            return Ok();
        }

        [HttpGet("search")]
        public IActionResult SearchByTitle(string title)
        {
            var results = _postService.SearchByTitle(title);

            if (!results.Any())
                return NotFound();

            return Ok(results);
        }
    }
}
