using GenAI.Infrastructure.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAI.UnitTests.Documents
{
    public class DocxTextExtractorTests
    {
        private readonly DocxTextExtractor _extractor = new();

        [Fact]
        public void ExtractText_EmptyFilePath_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => _extractor.ExtractText(string.Empty));
        }

        [Fact]
        public void ExtractText_ValidDocx_ReturnsExtractedText()
        {
            var filePath = Path.Combine(
                AppContext.BaseDirectory,
                "TestFiles",
                "GenAI_DOCX_Extraction_Sample.docx");

            var result = _extractor.ExtractText(filePath);

            Assert.Contains("GenAI RAG Agent", result);
            Assert.Contains("Forex Information", result);
            Assert.Contains("Banking Information", result);
            Assert.Contains("interest rates", result);
        }

        [Fact]
        public void ExtractText_MissingFile_ThrowsFileNotFoundException()
        {
            var filePath = Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid()}.docx");

            Assert.Throws<FileNotFoundException>(
                () => _extractor.ExtractText(filePath));
        }

        [Fact]
        public void ExtractText_InvalidDocx_ThrowsException()
        {
            var filePath = Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid()}.docx");

            try
            {
                File.WriteAllText(filePath, string.Empty);

                Assert.ThrowsAny<Exception>(
                    () => _extractor.ExtractText(filePath));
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
