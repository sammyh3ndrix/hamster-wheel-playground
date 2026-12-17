namespace Habits;

public sealed record Habit(string Name, List<DateOnly> Done);

/// <summary>Habits and the days each was done.</summary>
public sealed class Tracker
{
    private readonly List<Habit> _habits;

    public Tracker(IEnumerable<Habit>? habits = null) => _habits = habits?.ToList() ?? [];

    public IReadOnlyList<Habit> Habits => _habits;

    public void Add(string name)
    {
        name = name.Trim();
        if (name.Length == 0) throw new ArgumentException("A habit needs a name.", nameof(name));
        if (Find(name) is not null) throw new InvalidOperationException($"'{name}' is already tracked.");
        _habits.Add(new Habit(name, []));
    }

    public void MarkDone(string name, DateOnly day)
    {
        var habit = Find(name) ?? throw new InvalidOperationException($"No habit called '{name}'.");
        if (!habit.Done.Contains(day)) habit.Done.Add(day);
    }

    /// <summary>Days in a row up to today, or up to yesterday if today isn't done yet.</summary>
    public static int Streak(Habit habit, DateOnly today)
    {
        var day = habit.Done.Contains(today) ? today : today.AddDays(-1);
        var streak = 0;
        while (habit.Done.Contains(day))
        {
            streak++;
            day = day.AddDays(-1);
        }
        return streak;
    }

    private Habit? Find(string name) =>
        _habits.FirstOrDefault(h => string.Equals(h.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));
}
