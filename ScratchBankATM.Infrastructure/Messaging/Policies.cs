using Polly.Registry;
using Polly;

namespace ScratchBankATM.Infrastructure.Messaging;

public static class Policies
{
    public static PolicyRegistry Registry = new()
    {
        { Retry.EXPONENTIAL_RETRYPOLICY, RetryPolicy },
        { Retry.EXPONENTIAL_RETRYPOLICYASYNC, RetryPolicyAsync }
    };

    public static class Retry
    {
        public const string EXPONENTIAL_RETRYPOLICY = "EXPONENTIAL_RETRYPOLICY";
        public const string EXPONENTIAL_RETRYPOLICYASYNC = "EXPONENTIAL_RETRYPOLICYASYNC";
    }

    private static Policy RetryPolicy => Policy
        .Handle<Exception>()
        .WaitAndRetry(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))
        );

    private static AsyncPolicy RetryPolicyAsync => Policy
        .Handle<Exception>()
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))
        );
}
