DECLARE @AccountId nvarchar(1000)
SET @AccountId = ''

--projection: Balance
SELECT bb.AccountId, bb.Version, * FROM BankAccounts.Balance bb WHERE bb.AccountId = @AccountId
--projection: MonthlyCashFlow
SELECT bm.AccountId, bm.version, * FROM BankAccounts.MonthlyCashFlow bm where bm.AccountId = @AccountId
--EventStore auditing
SELECT e.AggregateId, e.Version, e.* FROM Events e WHERE e.AggregateId = @AccountId ORDER BY e.Version DESC
-- Snapshots
SELECT s.AggregateId, s.Version, s.* FROM Snapshots s WHERE s.AggregateId = @AccountId