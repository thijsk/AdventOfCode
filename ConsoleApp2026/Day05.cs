using Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ConsoleApp2026
{
	internal class Day05 : IDay
	{
		public Day05()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 23672;
			PuzzleContext.Answer2 = 40676585;
		}

		public long Part1()
		{
			var buttons = ParseInput(PuzzleContext.Input);

			var options = Enumerable.Range(0, 4)
				.SelectMany(length => buttons.GetPermutationsWithRepetition(length));

			HashSet<long> results = new();

			foreach (var set in options)
			{
				long result = set.Aggregate(0L, (value, button) => button.Press(value));
				if (results.Add(result))
				{
					ConsoleX.WriteLine($"[{string.Join("] [", set)}] => {result}");
				}
			}

			return results.Sum();
		}

		private List<Button> ParseInput(string[] input)
		{
			var btnStr = input[0].Split(' ').Select(b => b.Trim(['[', ']']));


			List<Button> buttons = new();

			foreach (var btn in btnStr)
			{
				var button = new Button(btn);
				buttons.Add(button);
			}


			return buttons;
		}

		public long Part2()
		{
			var buttons = ParseInput(PuzzleContext.Input);
			
			var reachable = Reachable(buttons, 0);

			return reachable.Sum();
		}


		public static HashSet<long> Reachable(IEnumerable<Button> buttons, long start)
		{
			var buttonList = buttons.ToList();
			var seen = new HashSet<long> { start };
			var queue = new Queue<long>();
			queue.Enqueue(start);

			while (queue.Count > 0)
			{
				long value = queue.Dequeue();
				foreach (var button in buttonList)
				{
					long next = button.Press(value);
					if (seen.Add(next))
						queue.Enqueue(next);
				}
			}

			return seen;
		}


	}

	internal class Button
	{
		private string display;
		private Func<long, long> press;

		public long Press(long input)
		{
			long result = press(input);
			return result >= 10000 ? input : result;
		}


		public override string ToString()
		{
			return display;
		}
		public override bool Equals(object obj) =>
			obj is Button other && other.display == display;

		public override int GetHashCode() => display.GetHashCode();

		public Button(string str)
		{
			display = str;
			press = str switch
			{
				_ when long.TryParse(str, NumberStyles.None, CultureInfo.InvariantCulture, out long constant) => x => (x * 10) + constant,
				['*', ..] => x => x * long.Parse(str[1..]),
				['/', ..] => x => x / long.Parse(str[1..]),
				_ when str.Split("->") is [var from, var to] && from.Length > 0 => x => long.Parse(x.ToString(CultureInfo.InvariantCulture).Replace(from, to), CultureInfo.InvariantCulture),
				"oct" => x => long.Parse(Convert.ToString(x, 8)),
				"bksp" => x => x / 10,
				_ => throw new ArgumentException($"Unknown button: '{str}'", nameof(str)),
			};


		}
	}
}
