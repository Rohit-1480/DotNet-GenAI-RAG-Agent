using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAI.Application.Interfaces
{
    public interface IPdfDocumentIngestionService
    {
        //Task<int> IngestPdfAsync(string filePath);
        Task<int> IngestPdfAsync(string filePath, string source);
    }
}
