
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using System.Text;

namespace GenAI.Infrastructure.Documents
{
    public class PdfTextExtractor
    {
        //public string ExtractText(string filePath)
        //{
        //    if (string.IsNullOrWhiteSpace(filePath))
        //    {
        //        throw new ArgumentException(
        //            "PDF file path cannot be empty.",
        //            nameof(filePath));
        //    }

        //    if (!File.Exists(filePath))
        //    {
        //        throw new FileNotFoundException(
        //            "PDF file was not found.",
        //            filePath);
        //    }

        //    var extractedText = new StringBuilder();

        //    using (var document = PdfDocument.Open(filePath))
        //    {
        //        foreach (var page in document.GetPages())
        //        {
        //            extractedText.AppendLine(page.Text);
        //        }
        //    }

        //    return extractedText.ToString();
        //}
       
            public string ExtractText(string filePath)
            {
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    throw new ArgumentException(
                        "PDF file path cannot be empty.",
                        nameof(filePath));
                }

                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException(
                        "PDF file was not found.",
                        filePath);
                }

                var extractedText = new StringBuilder();

                using (var document = PdfDocument.Open(filePath))
                {
                    foreach (var page in document.GetPages())
                    {
                        extractedText.AppendLine(page.Text);
                    }
                }

                var result = extractedText.ToString();

                if (string.IsNullOrWhiteSpace(result))
                {
                    throw new InvalidOperationException(
                        "No extractable text found in the PDF.");
                }

                return result;
            }
    }
}
