using GenAI.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAI.Infrastructure.Documents
{
    public class PdfDocumentIngestionService: GenAI.Application.Interfaces.IPdfDocumentIngestionService
    {
        private readonly PdfTextExtractor _pdfTextExtractor;
        private readonly IDocumentIngestionService _documentIngestionService;

        public PdfDocumentIngestionService(
            PdfTextExtractor pdfTextExtractor,
            IDocumentIngestionService documentIngestionService)
        {
            _pdfTextExtractor = pdfTextExtractor;
            _documentIngestionService = documentIngestionService;
        }
        public async Task<int> IngestPdfAsync(string filePath, string source)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "PDF file path cannot be empty.",
                    nameof(filePath));
            }

            if (string.IsNullOrWhiteSpace(source))
            {
                throw new ArgumentException(
                    "Document source cannot be empty.",
                    nameof(source));
            }

            var extractedText = _pdfTextExtractor.ExtractText(filePath);

            return await _documentIngestionService.IngestAsync(
                extractedText,
                source);
        }
        //public async Task<int> IngestPdfAsync(string filePath)
        //{
        //    if (string.IsNullOrWhiteSpace(filePath))
        //    {
        //        throw new ArgumentException(
        //            "PDF file path cannot be empty.",
        //            nameof(filePath));
        //    }

        //    var extractedText = _pdfTextExtractor.ExtractText(filePath);

        //    var source = Path.GetFileName(filePath);

        //    return await _documentIngestionService.IngestAsync(
        //        extractedText,
        //        source);
        //}

    }
}
