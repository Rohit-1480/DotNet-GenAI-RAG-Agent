using GenAI.Application.Interfaces;
using GenAI.Domain.Entities;
using GenAI.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace GenAI.Infrastructure.Services
{
    public class TransactionStatusService : ITransactionStatusService
    {
        private readonly GenAIDbContext _dbContext;

        public TransactionStatusService(GenAIDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<MockTransaction?> GetTransactionByReferenceAsync(
            string transactionReference)
        {
            if (string.IsNullOrWhiteSpace(transactionReference))
                throw new ArgumentException(
                    "Transaction reference cannot be empty.",
                    nameof(transactionReference));

            return await _dbContext.MockTransactions
                .FirstOrDefaultAsync(x =>
                    x.TransactionReference == transactionReference);
        }
    
}
}
