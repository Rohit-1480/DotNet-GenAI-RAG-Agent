using GenAI.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAI.Infrastructure.Documents
{
    public class DocxDocumentIngestionService : IDocxDocumentIngestionService
    {
        private readonly DocxTextExtractor _docxTextExtractor;
        private readonly IDocumentIngestionService _documentIngestionService;

        public DocxDocumentIngestionService(
            DocxTextExtractor docxTextExtractor,
            IDocumentIngestionService documentIngestionService)
        {
            _docxTextExtractor = docxTextExtractor;
            _documentIngestionService = documentIngestionService;
        }

        public async Task<int> IngestDocxAsync(string filePath, string source)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "DOCX file path cannot be empty.",
                    nameof(filePath));
            }

            if (string.IsNullOrWhiteSpace(source))
            {
                throw new ArgumentException(
                    "Document source cannot be empty.",
                    nameof(source));
            }

            var extractedText = _docxTextExtractor.ExtractText(filePath);

            return await _documentIngestionService.IngestAsync(
                extractedText,
                source);
        }
    }
}
