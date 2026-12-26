using GenAI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.IO;
namespace GenAI.Api.Controllers
{
    [ApiController]
   [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentIngestionService _ingestionService;
        private readonly IDocumentManagementService _documentManagementService;
        private readonly IPdfDocumentIngestionService _pdfDocumentIngestionService;
        private readonly IDocxDocumentIngestionService _docxDocumentIngestionService;
        public DocumentController(IDocumentIngestionService ingestionService, IDocumentManagementService documentManagementService, IPdfDocumentIngestionService pdfDocumentIngestionService, IDocxDocumentIngestionService docxDocumentIngestionService)
        {
            _ingestionService = ingestionService;
            _documentManagementService = documentManagementService;
            _pdfDocumentIngestionService = pdfDocumentIngestionService;
            _docxDocumentIngestionService = docxDocumentIngestionService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllDocuments()
        {
            var documents = await _documentManagementService
                .GetAllDocumentsAsync();

            return Ok(documents);
        }
        [HttpPost("ingest")]
        public async Task<IActionResult> Ingest(
        [FromBody] IngestDocumentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
            {
                return BadRequest("Document text cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(request.Source))
            {
                return BadRequest("Document source cannot be empty.");
            }
            var chunkCount = await _ingestionService
                .IngestAsync(request.Text, request.Source);

            return Ok(new
            {
                Message = "Document ingested successfully.",
                Source = request.Source,
                ChunksCreated = chunkCount
            });
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetDocumentById(Guid id)
        {
            var document = await _documentManagementService
                .GetDocumentByIdAsync(id);

            if (document == null)
            {
                return NotFound(new
                {
                    Message = $"Document with ID {id} was not found."
                });
            }

            return Ok(document);
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteDocumentById(Guid id)
        {
            var isDeleted = await _documentManagementService
                .DeleteDocumentByIdAsync(id);
            if (!isDeleted)
            {
                return NotFound(new
                {
                    Message = $"Document with ID {id} was not found."
                });
            }
            return Ok(new
            {
                Message = $"Document with ID {id} has been deleted successfully."
            });
        }


        [HttpPost("upload-pdf")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPdf(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Please upload a valid PDF file.");
            }

            if (!Path.GetExtension(file.FileName)
                .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only PDF files are allowed.");
            }
            await using (var stream = file.OpenReadStream())
            {
                var header = new byte[5];
                var bytesRead = await stream.ReadAsync(header, 0, header.Length);

                if (bytesRead != 5 ||
                    System.Text.Encoding.ASCII.GetString(header) != "%PDF-")
                {
                    return BadRequest("Invalid PDF file. Please upload a valid PDF.");
                }
            }
            const long maxFileSize = 10 * 1024 * 1024; // 10 MB

            if (file.Length > maxFileSize)
            {
                return BadRequest("PDF file size cannot exceed 10 MB.");
            }
            var tempFilePath = Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid()}.pdf");

            try
            {
                await using (var stream = new FileStream(
                    tempFilePath,
                    FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var chunkCount = await _pdfDocumentIngestionService
                    .IngestPdfAsync(tempFilePath,file.FileName);

                return Ok(new
                {
                    Message = "PDF document ingested successfully.",
                    FileName = Path.GetFileName(file.FileName),
                    ChunksCreated = chunkCount
                });
            }
            finally
            {
                if (System.IO.File.Exists(tempFilePath))
                {
                    System.IO.File.Delete(tempFilePath);
                }
            }
        }
        [HttpPost("upload-docx")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadDocx(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Please upload a valid DOCX file.");
            }

            if (!Path.GetExtension(file.FileName)
                .Equals(".docx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only DOCX files are allowed.");
            }

            const long maxFileSize = 10 * 1024 * 1024; // 10 MB

            if (file.Length > maxFileSize)
            {
                return BadRequest("DOCX file size cannot exceed 10 MB.");
            }

            // DOCX files are ZIP-based packages.
            await using (var stream = file.OpenReadStream())
            {
                var header = new byte[4];
                var bytesRead = await stream.ReadAsync(header, 0, header.Length);

                if (bytesRead != 4 ||
                    header[0] != 0x50 ||
                    header[1] != 0x4B ||
                    header[2] != 0x03 ||
                    header[3] != 0x04)
                {
                    return BadRequest("Invalid DOCX file. Please upload a valid Word document.");
                }
            }

            var tempFilePath = Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid()}.docx");

            try
            {
                await using (var stream = new FileStream(
                    tempFilePath,
                    FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var chunkCount = await _docxDocumentIngestionService
                    .IngestDocxAsync(tempFilePath, file.FileName);

                return Ok(new
                {
                    Message = "DOCX document ingested successfully.",
                    FileName = Path.GetFileName(file.FileName),
                    ChunksCreated = chunkCount
                });
            }
            finally
            {
                if (System.IO.File.Exists(tempFilePath))
                {
                    System.IO.File.Delete(tempFilePath);
                }
            }
        }
    }
    public record IngestDocumentRequest(string Text, string Source);
}
