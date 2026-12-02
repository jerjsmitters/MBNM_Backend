using Common.Dto.Transactions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Dto.Input
{
    public record InputTransactionDto(DateOnly Date, int Sequence, decimal Amount, string Reference, decimal Balance)
    {
        public TransactionIdentifierDto GetIdentifier() => new TransactionIdentifierDto(Date, Sequence, Amount, Reference);
    }
}
