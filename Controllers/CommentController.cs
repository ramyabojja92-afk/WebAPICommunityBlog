using Microsoft.AspNetCore.Mvc;
using WebAPICommunityBlog.Core.Interfaces;
using WebAPICommunityBlog.Data.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace WebAPICommunityBlog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost]
        public IActionResult Create(CommentDto dto)
        {
            var comment = _commentService.Create(dto);
            if (comment == null)
                return BadRequest("You cannot comment on your own post");
            return Ok(comment);
        }

        [HttpGet("post/{postId}")]
        public IActionResult GetByPost(int postId)
        {
            var comments = _commentService.GetByPostId(postId);
            return Ok(comments);
        }
    }
}
