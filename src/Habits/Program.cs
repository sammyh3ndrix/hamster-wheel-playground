using System.Text.Json;
using Habits;

const string file = "habits.json";
var tracker = new Tracker(File.Exists(file)
    ? JsonSerializer.Deserialize<List<Habit>>(File.ReadAllText(file))
    : null);
var today = DateOnly.FromDateTime(DateTime.Now);

try
{
    switch (args)
    {
        case ["add", var name]:
            tracker.Add(name);
            Console.WriteLine($"Tracking '{name}'.");
            break;
        case ["done", var name]:
            tracker.MarkDone(name, today);
            Console.WriteLine($"Nice. '{name}' is done for today.");
            break;
        case ["list"]:
            foreach (var habit in tracker.Habits)
                Console.WriteLine($"{habit.Name,-30} {Tracker.Streak(habit, today)} day streak");
            break;
        default:
            Console.WriteLine("Usage: habits add <name> | done <name> | list");
            return 1;
    }
}
catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}

File.WriteAllText(file, JsonSerializer.Serialize(tracker.Habits));
return 0;
