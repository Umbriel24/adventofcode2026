using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

[assembly: InternalsVisibleTo("dotnetsolution.Tests")]

namespace dotnetsolution;

public class Day5 {
    private string input = "[2] [*6] [0->9] [/2] [5] [1->9] [oct] [bksp] [*7]";

    // Part 1: every distinct number reachable in at most three presses.
    public long Part1(string? buttonsText = null) {
        string[] buttons = ParseButtons(buttonsText ?? input);
        var reached = new HashSet<long> { 0 };

        for (int press = 1; press <= 3; press++) {
            // ToArray: take a snapshot, since we add to the set while looping.
            foreach (long value in reached.ToArray()) {
                foreach (string button in buttons) {
                    reached.Add(Press(button, value));
                }
            }
        }

        return reached.Sum();
    }

    public long Part2(string? buttonsText = null) {
        string[] buttons = ParseButtons(buttonsText ?? input);
        
        var numeriVisti = new HashSet<long> { 0 };
        var daControllare = new Queue<long>();
        daControllare.Enqueue(0);

        while (daControllare.Count > 0) {
            var numToCheck = daControllare.Dequeue();

            foreach (var button in buttons) {
                var tempResult = Press(button, numToCheck);
                if (tempResult > 9999) continue;
                
                if (!numeriVisti.Add(tempResult)) continue;

                daControllare.Enqueue(tempResult);

            }
        }
        return numeriVisti.Sum();
    }

    private static string[] ParseButtons(string text) =>
        Regex.Matches(text, @"\[([^\]]+)\]").Select(m => m.Groups[1].Value).ToArray();

    internal long Press(string button, long value) {
        if (button == "oct") return long.Parse(Convert.ToString(value, 8));
        if (button == "bksp") return value / 10;

        if (button.Split("->") is [var from, var to]) {
            string replaced = value.ToString().Replace(from, to);
            return replaced == "" ? 0 : long.Parse(replaced);
        }

        if (button[0] == '*') MultiplyA(ref value, int.Parse(button[1..]));
        else if (button[0] == '/') DivideA(ref value, int.Parse(button[1..]));
        else AppendA(ref value, int.Parse(button));

        return value;
    }

    internal void AppendA(ref long initialNumber, int numbertoAppend) {
        // Shift by as many digits as the appended number has, so [12] works too.
        initialNumber = long.Parse($"{initialNumber}{numbertoAppend}");
    }

    internal void MultiplyA(ref long initialNumber, int numbertoMultiply) {
        initialNumber *= numbertoMultiply;
    }

    internal void DivideA(ref long initialNumber, int numbertoDivide) {
        initialNumber /= numbertoDivide;
    }
}
