using System.Transactions;

public class LedgerRepository
{
    private readonly BankingDbContext db;

    public LedgerRepository(BankingDbContext db)
    {
        this.db = db;
    }

    public async Task Save(Transaction tx)
    {

        db.LedgerEntries.AddRange(tx.Entries);

        await db.SaveChangesAsync();

    }
}