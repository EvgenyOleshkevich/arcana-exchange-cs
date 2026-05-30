namespace arcana_exchange_cs.Utils;

public static class CountCardChecker
{
    private static readonly DateOnly EventStartDate =
        new(2025, 10, 1);

    public static bool CanHaveCards(int count)
    {
        return count <= GetMaxPossibleCards();
    }

    public static int GetMaxPossibleCards()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var months =
            (today.Year - EventStartDate.Year) * 12 +
            today.Month - EventStartDate.Month;

        return months + 1;
    }
}
