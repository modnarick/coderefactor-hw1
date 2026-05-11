using PersonalFinanceCli.Application.Repositories;
using PersonalFinanceCli.Domain.Entities;

namespace PersonalFinanceCli.Infrastructure.Persistence;

public sealed class JsonTransactionRepository : ITransactionRepository
{
    private readonly JsonDataStore _store;

    public JsonTransactionRepository(JsonDataStore store)
    {
        _store = store;
    }

    public IReadOnlyList<Transaction> GetAll()
    {
        return _store.Load().Transactions.OrderBy(t => t.Id).ToList();
    }

    public Transaction Add(Transaction transaction)
    {
        _store.Update(data =>
        {
            transaction.Id = data.Transactions.GetNextId(t => t.Id);
            data.Transactions.Add(transaction);
        });

        return transaction;
    }
}
