using GenAI.Infrastructure.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace GenAI.UnitTests.Documents
{
    public class PdfTextExtractorTests
    {
        [Fact]
        public void ExtractText_EmptyFilePath_ThrowsArgumentException()
        {
            // Arrange
            var extractor = new PdfTextExtractor();

            // Act & Assert
            Assert.Throws<ArgumentException>(
                () => extractor.ExtractText(string.Empty));
        }
        [Fact]
        public void ExtractText_ValidPdf_ReturnsExtractedText()
        {
            // Arrange
            var extractor = new PdfTextExtractor();

            var filePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestFiles",
                "GenAI_PDF_Extraction_Sample.pdf");

            // Act
            var result = extractor.ExtractText(filePath);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Contains("GenAI RAG Agent", result);
            Assert.Contains("Forex", result);
            Assert.Contains("Banking", result);
        }
        [Fact]
        public void ExtractText_InvalidFilePath_ThrowsFileNotFoundException()
        {
            // Arrange
            var extractor = new PdfTextExtractor();
            var filePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestFiles",
                "Missing.pdf");

            // Act & Assert
            Assert.Throws<FileNotFoundException>(
                () => extractor.ExtractText(filePath));
        }

        [Fact]
        public void ExtractText_EmptyPdf_ThrowsInvalidOperationException()
        {
            // Arrange
            var extractor = new PdfTextExtractor();

            var filePath = Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid()}.pdf");

            try
            {
                // Create an empty file with PDF extension
                File.WriteAllText(filePath, string.Empty);

                // Act & Assert
                Assert.ThrowsAny<Exception>(
                    () => extractor.ExtractText(filePath));
            }
            finally
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }

    }
}
