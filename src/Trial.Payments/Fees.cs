namespace Trial.Payments;

/// <summary>Owned code (CODEOWNERS): a PR that changes this waits for the code owner.</summary>
public static class Fees
{
    /// <summary>Fee in cents: 2.9 percent of the amount, rounded down, plus 30 cents.</summary>
    public static long CardFeeCents(long amountCents) => amountCents * 29 / 1000 + 30;
}
