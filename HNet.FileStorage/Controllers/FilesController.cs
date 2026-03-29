using HNet.FileStorage.API.Application.Abstractions;
using HNet.FileStorage.API.Models;
using HNet.FileStorage.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HNet.FileStorage.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly ILogger<FilesController> _logger;

        public FilesController(IFileService fileService, ILogger<FilesController> logger)
        {
            _fileService = fileService;
            _logger = logger;
        }

        [HttpPost("upload-url")] // called by another backend, like the HNet.Social service
        [Authorize(Roles ="Admin, HNetService")]
        public async Task<IActionResult> GetUploadUrl([FromBody] GetUploadUrlRequest request, CancellationToken ct)
        {
            (Guid id, string url )= await _fileService.GetUploadUrlAsync(
                fileName: request.FileName,
                bucket: request.Bucket,
                contentType: request.ContentType,
                extension: request.Extension,
                size: request.Size,
                ttl: TimeSpan.FromMinutes(request.TtlMinutes),//TODO: decide a better logic for ttls.
                ct);

            return Ok(new GetUploadUrlResponse(id, url));
        }

        [HttpPut("upload/{uploadId:guid}")] // public upload endpoint
        //[Authorize]
        [AllowAnonymous]
        public async Task<ActionResult> Upload(Guid uploadId, [FromQuery] string token, [FromForm]IFormFile file, CancellationToken ct)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required.");

            await using var stream = file.OpenReadStream();
            _logger.LogInformation("Upload started for {UploadId}", uploadId);
            var fileId = await _fileService.UploadFromUrlAsync(stream, uploadId, token, ct);
            return Ok(new { FileId = fileId, Message = "File uploaded successfully" });
        }

        [HttpGet("download-url/{fileId:guid}")]
        [Authorize(Roles = "Admin, HNetService")]
        public async Task<IActionResult> GetDownloadUrl(Guid fileId, [FromQuery] int ttlMinutes = 10, CancellationToken ct = default)
        {
            var metadata = await _fileService.GetFileAsync(fileId, ct);
            if (metadata == null)
                return NotFound("File not found.");

            var url = await _fileService.GetDownloadUrlAsync(metadata, TimeSpan.FromMinutes(ttlMinutes));
            return Ok(new { DownloadUrl = url });
        }

        [HttpGet("download/{fileId:guid}")]
        //[Authorize]
        [AllowAnonymous]
        public async Task<IActionResult> Download(Guid fileId, [FromQuery] string token, CancellationToken ct)
        {
            var (stream, contentType, fileName) = await _fileService.DownloadFromUrlAsync(fileId, token, ct);
            return File(stream, contentType, fileName, enableRangeProcessing: true);
        }

        // Admin CRUD:

        // GET: api/<FileController>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<FileMetadata>>> Get(
                                                            [FromQuery] int page = 1,
                                                            [FromQuery] int pageSize = 50,
                                                            CancellationToken ct = default)
        {
            throw new NotImplementedException();
            //var files = await _fileService.GetFilesAsync(page, pageSize, ct);
            //return Ok(files);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<FileMetadata>> Get(Guid id, CancellationToken ct)
        {
            var metadata = await _fileService.GetFileAsync(id, ct);

            if (metadata == null)
                return NotFound();

            return Ok(metadata);
        }

        [HttpPost("direct-upload")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Guid>> Post(
                                            [FromForm] IFormFile file,
                                            [FromForm] string bucket,
                                            //[FromForm] DirectFileUploadRequest request,
                                            CancellationToken ct)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File required");

            await using var stream = file.OpenReadStream();

            var metadata = await _fileService.SaveFileAsync(
                stream,
                file.FileName,
                bucket,
                file.ContentType,
                Path.GetExtension(file.FileName),
                ct);

            return Ok(new { FileId = metadata.Id });
        }

        // PUT api/<FileController>/5
        //[HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> UpdateMetadata(Guid id, [FromBody] UpdateFileRequest request)
        //{
        //    await _fileService.UpdateMetadataAsync(id, request);
        //    return NoContent();
        //}

        // DELETE api/<FileController>/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            throw new NotImplementedException();
            //await _fileService.DeleteFileAsync(id, ct);
            //return NoContent();
        }

        //[HttpPost("{id}/repair")]
    }
}
