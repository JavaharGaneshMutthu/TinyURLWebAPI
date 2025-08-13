using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repository;

namespace WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class TinyUrl : ControllerBase
    {
        public readonly SampleRepository _repo;

        public TinyUrl(SampleRepository repo)
        {
            _repo = repo;
        }
        [Route("add")]
        [HttpPost]
        public async Task<ActionResult> Add([FromBody] URLRequest urlRequest)
        {
            try
            {
                var shortURL= await _repo.Save(urlRequest.OriginalURL, urlRequest.IsPrivate);
                return Ok(new { shortURL = shortURL });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [Route("delete/{code}")]
        [HttpDelete]
        public async Task<ActionResult> Delete(string code)
        {
            try
            {
                bool result = await _repo.Delete(code);
                if (!result)
                    return NotFound($"URL with code {code} not found.");

                return Ok("URL deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

       
        [Route("delete-all")]
        [HttpDelete]
        public async Task<ActionResult> DeleteAll(string secretToken)
        {
            try
            {
                if (secretToken == "t!nyu6!")
                {
                    bool result = await _repo.DeleteAll();
                    if (!result)
                        return NotFound("No URLs to delete.");

                    return Ok("All URLs deleted successfully.");
                }
                else
                {
                    return Unauthorized("No Permisson to delete");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
      
        [Route("update/{code}")]
        [HttpPut]
        public async Task<ActionResult> Update(string code)
        {
            try
            {
                await _repo.Update(code);
                return Ok("Click count updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

       
        [Route("{code}")]
        [HttpGet]
        public async Task<ActionResult<TinyURL>> Get(string code)
        {
            try
            {
                var tinyURL = await _repo.GetTinyURL(code);
                if (tinyURL == null)
                    return NotFound($"TinyURL with code {code} not found.");

                return Ok(tinyURL);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        
        [Route("public")]
        [HttpGet]
        public async Task<ActionResult<List<TinyURL>>> GetAll()
        {
            try
            {
                var tinyURLs = await _repo.GetTinyURLList();
                return Ok(tinyURLs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
