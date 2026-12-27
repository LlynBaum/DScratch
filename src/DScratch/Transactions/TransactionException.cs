namespace DScratch.Transactions;

public class TransactionException(Exception innerException, IReadOnlyList<IStep> attemptedSteps) 
    : Exception("Transaction failed. See inner exception for details.", innerException)
{
    public IReadOnlyList<IStep> AttemptedSteps => attemptedSteps;
}