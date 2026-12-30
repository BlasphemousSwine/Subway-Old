using System;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Input;

namespace Subway;

class Program
{
    Dictionary<string, List<Transition>> Transitions { get; set; }
    Dictionary<string, int> Visits { get; set; } = new();
    List<Result> Results { get; set; } = new();
    int TotalVisits { get; set; }
    bool slowLoop { get; set; } = true;
    Transition lastTestTransition { get; set; } = new Transition { StartStation = "H15", StartTime = DateTime.Parse("2025-08-11 04:01 AM"), EndStation = "H14", EndTime = DateTime.Parse("2025-08-11 04:03 AM"), Route = "S - Rockaway Park Shuttle" };

    void TryRoute(Transition transition, Result result)
    {
        if (!Visits.ContainsKey(transition.EndStation))
            Visits[transition.EndStation] = 0;
        if (Visits[transition.EndStation] == 0)
            ++TotalVisits;
        ++Visits[transition.EndStation];

        result.Transitions.Add(transition);

        //Console.WriteLine($"{transition.Route} to {transition.EndStation}, arriving {transition.EndTime}");
        //Console.WriteLine(TotalVisits);

        if (TotalVisits == Transitions.Count)
        {
            result.StartTime = transition.EndTime;
            Results.Add(result.Copy());
            return;
        }

        foreach (var testTransition in Transitions[transition.EndStation])
        {

            
            if (transition.EndTime > testTransition.StartTime
                 || (Visits.ContainsKey(testTransition.EndStation) && Visits[testTransition.EndStation] >= 4)
                 || (testTransition.EndStation == lastTestTransition.EndStation)
                 || (testTransition.StartTime > transition.EndTime +(new TimeSpan(0,0,21,0)))
                 )
            {
                continue;
            }

            if(Console.KeyAvailable)
            {
                ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
                if(consoleKeyInfo.Key == ConsoleKey.Spacebar)
                {
                    slowLoop = true;
                }
            }

            if(slowLoop)
            {
                ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(false);
                if(consoleKeyInfo.Key == ConsoleKey.D)
                {
                    slowLoop = false;
                }
                if (consoleKeyInfo.Key == ConsoleKey.A)
                {
                    break;
                }
            }

            if (testTransition.Route == "Transfer")
            {
                Console.WriteLine($"{testTransition.StartTime}: {testTransition.Route} to {testTransition.EndStationName} ({testTransition.EndStation})");
            }
            else if(transition.tripID == testTransition.tripID)
            {
                string pos = $"{transition.StartTime}: {testTransition.Route} to ";
                int i = pos.Length;
                Console.SetCursorPosition(i, Console.CursorTop - 1);
                Console.WriteLine($"{testTransition.EndStationName}" + new string(' ', Console.WindowWidth - $"{testTransition.StartTime}: {testTransition.Route} to {testTransition.EndStationName}".Length));
            }
            else
            {
                Console.WriteLine($"{testTransition.StartTime}: {testTransition.Route} to {testTransition.EndStationName}");
            }

            lastTestTransition = testTransition;

            TryRoute(testTransition, result);
        }

        result.Transitions.RemoveAt(result.Transitions.Count - 1);
        --Visits[transition.EndStation];
        var lastTransition = result.Transitions[result.Transitions.Count - 1];
        //string cursorPos = $"{transition.StartTime}: {lastTransition.Route} to ";
        //int index = cursorPos.Length;
        Console.SetCursorPosition(0, Console.CursorTop - 1);
        //Console.WriteLine($"{lastTransition.EndStationName}" + new string(' ', Console.WindowWidth - $"{lastTransition.StartTime}: {lastTransition.Route} to {lastTransition.EndStationName}".Length));
        Console.WriteLine($"{lastTransition.StartTime}: {lastTransition.Route} to {lastTransition.EndStationName}" + new string(' ', Console.WindowWidth - $"{lastTransition.StartTime}: {lastTransition.Route} to {lastTransition.EndStationName}".Length));
        if (Visits[transition.EndStation] == 0)
            --TotalVisits;
    }

    public static void Main()
    {
        //var sw = Stopwatch.StartNew();
        //new Extractor().Process(@"C:\dev\Subway\Subway\Routes.jsn");
        //var end = sw.ElapsedMilliseconds;
        //end = end;

        var data = File.ReadAllBytes(@"C:\dev\Subway\Subway\Routes.jsn");
        var transitions = JsonSerializer.Deserialize<List<Transition>>(data);
        var program = new Program { Transitions = transitions.GroupBy(x => x.StartStation).ToDictionary(g => g.Key, g => g.ToList().OrderBy(x => x.StartTime).ToList()) };

        var result = new Result { StartStation = "H15", StartTime = DateTime.Parse("2025-08-11 05:0 AM") };
        Console.WriteLine($"Start at {result.StartStation} at {result.StartTime}");
        Console.WriteLine($"2025-08-11 04:01 AM: S - Rockaway Park Shuttle to H14");
        Transition startTransition = new Transition{StartStation = "H15", StartTime = DateTime.Parse("2025-08-11 05:00 AM"), EndStation = "H14", EndTime = DateTime.Parse("2025-08-11 05:02 AM"), Route = "S - Rockaway Park Shuttle"};
        program.TryRoute(startTransition, result);
        Console.WriteLine($"{program.Results.Count} results");
        //Console.WriteLine(string.Join("\n", program.Results.Select(result => $"{result.Duration}: {string.Join(" => ", result.Transitions.Select(t => $"{t.EndStation}: {t.EndTime}"))}")));
        Console.WriteLine("Done");
        Console.ReadKey();
    }
}
