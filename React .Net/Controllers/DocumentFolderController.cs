using Microsoft.AspNetCore.Mvc;
using React_.Net.Models;
using React_.Net.Interface;

namespace React_.Net.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentFolderController : ControllerBase
    {
        private readonly IDocumentFolderProvider _folderProvider;

        public DocumentFolderController(IDocumentFolderProvider folderProvider)
        {
            _folderProvider = folderProvider;
        }

        [HttpPost("GetAllByClientId")]
        public async Task<IActionResult> GetAllByClientId([FromBody] int clientId)
        {
            var folders = await _folderProvider.GetAllByClientIdAsync(clientId);
            return Ok(folders);
        }

        [HttpPost("GetByParentFolderId")]
        public async Task<IActionResult> GetByParentFolderId([FromBody] FolderRequestDto request)
        {
            var folders = await _folderProvider.GetByParentFolderIdAsync(request.ClientId, request.ParentFolderId);
            return Ok(folders);
        }

        [HttpPost("GetById")]
        public async Task<IActionResult> GetById([FromBody] int id)
        {
            var folder = await _folderProvider.GetByIdAsync(id);
            if (folder == null)
                return NotFound();

            return Ok(folder);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] DocumentFolder folder)
        {
            var result = await _folderProvider.AddAsync(folder);
            return Ok(result);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] DocumentFolder folder)
        {
            var result = await _folderProvider.UpdateAsync(folder);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            var deleted = await _folderProvider.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return Ok(new { message = "Folder deleted successfully" });
        }
    }
  
    public class FolderRequestDto
    {
        public int ClientId { get; set; }
        public int? ParentFolderId { get; set; }
    }
}