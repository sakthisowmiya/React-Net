//using Microsoft.AspNetCore.Mvc;
//using React_.Net.Interface;

//namespace React_.Net.Controllers
//{
//    public class DocumentController
//    {
//    }
//}
using Microsoft.AspNetCore.Mvc;
using React_.Net.Models;
using React_.Net.Interface;

namespace React_.Net.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentProvider _documentProvider;

        public DocumentController(IDocumentProvider documentProvider)
        {
            _documentProvider = documentProvider;
        }

        [HttpPost("GetAllByClientId")]
        public async Task<IActionResult> GetAllByClientId([FromBody] int clientId)
        {
            var documents = await _documentProvider.GetAllByClientIdAsync(clientId);
            return Ok(documents);
        }

        [HttpPost("GetById")]
        public async Task<IActionResult> GetById([FromBody] int id)
        {
            var document = await _documentProvider.GetByIdAsync(id);
            if (document == null)
                return NotFound();

            return Ok(document);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] DocumentUploadDto dto)
        {
            try
            {
                byte[] fileBytes = null;
                if (!string.IsNullOrEmpty(dto.FileBase64))
                {
                    fileBytes = Convert.FromBase64String(dto.FileBase64);
                }

                var document = new Document
                {
                    ClientId = dto.ClientId,
                    DocumentName = dto.DocumentName,
                    FolderId = dto.FolderId,
                    FileContent = fileBytes,
                    FileSize = fileBytes?.Length,
                    ContentType = dto.ContentType
                };

                var result = await _documentProvider.AddAsync(document);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            var deleted = await _documentProvider.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return Ok(new { message = "Document deleted successfully" });
        }

        [HttpPost("Download")]
        public async Task<IActionResult> Download([FromBody] int id)
        {
            var document = await _documentProvider.GetByIdAsync(id);
            if (document == null || document.FileContent == null)
                return NotFound();

            // Set headers for download
            Response.Headers.Add("Access-Control-Allow-Origin", "*");
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");

            return File(document.FileContent,
                document.ContentType ?? "application/pdf",
                document.DocumentName);
        }
        // Add this method to your DocumentController class
        [HttpGet("View/{id}")]
        public async Task<IActionResult> View(int id)
        {
            var document = await _documentProvider.GetByIdAsync(id);
            if (document == null || document.FileContent == null)
                return NotFound();

            // Set headers for inline viewing
            Response.Headers.Add("Content-Disposition", "inline");
            Response.Headers.Add("Access-Control-Allow-Origin", "*");
            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");

            return File(document.FileContent, "application/pdf");
        }
        // Alternative: Get document content as base64 for frontend
        [HttpPost("GetContent")]
        public async Task<IActionResult> GetContent([FromBody] int id)
        {
            var document = await _documentProvider.GetByIdAsync(id);
            if (document == null || document.FileContent == null)
                return NotFound();

            var base64Content = Convert.ToBase64String(document.FileContent);

            return Ok(new
            {
                id = document.Id,
                fileName = document.DocumentName,
                contentType = document.ContentType ?? "application/pdf",
                content = base64Content
            });
        }
    }

    public class DocumentUploadDto
    {
        public int ClientId { get; set; }
        public string DocumentName { get; set; }
        public int? FolderId { get; set; }
        public string FileBase64 { get; set; }
        public string ContentType { get; set; }
    }
}