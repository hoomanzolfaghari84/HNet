using HNet.FileStorage.API.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HNet.FileStorage.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {

        [HttpPost("/upload-link")]
        public async Task<string> GetUploadLink(string fileName, string contentType, long size)
        {
            var payload = new UploadTokenPayload
            {
                FileId = Guid.NewGuid(),
                FileName = fileName,
                ContentType = contentType,
                Size = size,
                Bucket = "files",
                Exp = DateTimeOffset.UtcNow.AddMinutes(2).ToUnixTimeSeconds()
            };

            var token = _signedUrl.CreateUploadToken(payload);

            return $"/files/upload?token={token}";
        }

        // GET: api/<FileController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<FileController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<FileController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<FileController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<FileController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
