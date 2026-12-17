using Habits;
using Xunit;

namespace Habits.Tests;

public class TrackerTests
{
    private static readonly DateOnly Today = new(2026, 12, 17);

    [Fact]
    public void Names_are_trimmed_and_must_be_unique()
    {
        var tracker = new Tracker();
        tracker.Add("  Read  ");
        Assert.Equal("Read", tracker.Habits[0].Name);
        Assert.Throws<InvalidOperationException>(() => tracker.Add("read"));
        Assert.Throws<ArgumentException>(() => tracker.Add(" "));
    }

    [Fact]
    public void Marking_done_twice_counts_once()
    {
        var tracker = new Tracker();
        tracker.Add("Run");
        tracker.MarkDone("Run", Today);
        tracker.MarkDone("run", Today);
        Assert.Single(tracker.Habits[0].Done);
    }

    [Fact]
    public void Unknown_habits_cannot_be_marked() =>
        Assert.Throws<InvalidOperationException>(() => new Tracker().MarkDone("Fly", Today));

    [Theory]
    [InlineData(new[] { 0, -1, -2 }, 3)]
    [InlineData(new[] { -1, -2 }, 2)]   // today not done yet: the streak isn't broken
    [InlineData(new[] { 0, -2 }, 1)]
    [InlineData(new int[0], 0)]
    public void Streak_counts_days_in_a_row(int[] daysAgo, int streak) =>
        Assert.Equal(streak, Tracker.Streak(new Habit("x", [.. daysAgo.Select(d => Today.AddDays(d))]), Today));
}
