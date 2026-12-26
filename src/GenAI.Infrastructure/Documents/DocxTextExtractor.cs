using DocumentFormat.OpenXml.Packaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAI.Infrastructure.Documents
{
    public class DocxTextExtractor
    {
        public string ExtractText(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "DOCX file path cannot be empty.",
                    nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "DOCX file was not found.",
                    filePath);
            }

            var extractedText = new StringBuilder();

            using (var document = WordprocessingDocument.Open(filePath, false))
            {
                var body = document.MainDocumentPart?.Document?.Body;

                if (body == null)
                {
                    throw new InvalidOperationException(
                        "No document content found in the DOCX file.");
                }

                foreach (var paragraph in body.Descendants<
                    DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
                {
                    var paragraphText = paragraph.InnerText;

                    if (!string.IsNullOrWhiteSpace(paragraphText))
                    {
                        extractedText.AppendLine(paragraphText);
                    }
                }
            }

            var result = extractedText.ToString();

            if (string.IsNullOrWhiteSpace(result))
            {
                throw new InvalidOperationException(
                    "No extractable text found in the DOCX file.");
            }

            return result;
        }
    }
}
