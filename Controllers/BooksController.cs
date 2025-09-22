using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using restapi.Services;

namespace restapi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    IBooksService booksService;

    public BooksController(IBooksService _booksService)
    {
        booksService = _booksService;
    }

    [HttpGet("{id}", Name = "GetBook")]
    public IActionResult Get(Guid id)
    {
        try
        {
            var book = booksService.Read(id);
            if (book == null)
            {
                return NotFound();
            }

            return Ok();
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal server error, try again.");
        }
    }

    [HttpGet(Name = "GetBookList")]
    public IActionResult Get()
    {
        try
        {
            return Ok(booksService.Read());
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal server error, try again.");
        }
    }

    [HttpPost(Name = "PostBook")]
    public async Task<IActionResult> Post(CreateBook payload)
    {
        try
        {
            var Book = await booksService.Create(payload);
            return Ok(Book);
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal server error, try again.");
        }
    }

    [HttpDelete("{id}", Name = "DeleteBook")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await booksService.Delete(id);
            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal server error, try again.");
        }
    }
}