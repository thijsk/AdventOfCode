using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2026
{
	internal class Day11 : IDay
	{
		public Day11()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 11308179;
			PuzzleContext.Answer2 = 195379483428990;
		}

		public long Part1()
		{
			var instructions = PuzzleContext.Input.Select(line => new Instruction(line));

			long n = 2026;
			foreach (var instruction in instructions)
			{
				n = instruction.Execute(n);
			}

			return n;
		}

		public long Part2()
		{
			var instructions = PuzzleContext.Input.Select(line => new RangeInstruction(line));

			// every location ID once; ±2^60 is far enough out that nothing beyond it can drift to 2026
			List<(long From, long To, long Count)> ranges = [(-(1L << 60), 1L << 60, 1)];
			foreach (var instruction in instructions)
			{
				ranges = Merge(ranges.SelectMany(instruction.Forward));
			}

			return ranges.Single(r => r.From == 2026 && 2026 == r.To).Count;
		}

		// where ranges overlap, their counts add up
		private static List<(long From, long To, long Count)> Merge(IEnumerable<(long From, long To, long Count)> ranges)
		{
			// walking along the number line, the count goes up where a range starts and down right after it ends
			var countChanges = new SortedDictionary<long, long>();
			foreach (var (from, to, count) in ranges)
			{
				countChanges[from] = countChanges.GetValueOrDefault(from) + count;
				countChanges[to + 1] = countChanges.GetValueOrDefault(to + 1) - count;
			}

			var result = new List<(long From, long To, long Count)>();
			long currentCount = 0;
			long start = 0;
			foreach (var (position, change) in countChanges)
			{
				// the count changes here, so the stretch since the previous change ends just before this position
				if (currentCount != 0)
				{
					result.Add((start, position - 1, currentCount));
				}

				currentCount += change;
				start = position;
			}

			return result;
		}
	}

	internal class RangeInstruction
	{
		// inputs for which the instruction applies / does not apply
		private readonly (long From, long To)? applies;
		private readonly (long From, long To)? skips;

		// maps an input range to its output range (when applied)
		private readonly Func<(long From, long To), (long From, long To)> apply;

		public RangeInstruction(string line)
		{
			string[] tokens = line.Replace("acc = ", "").Split(' ');

			(apply, applies, skips) = tokens switch
			{
				[.. var op, "if", "acc", "<", var t] when long.Parse(t) is var v => (ParseOp(op), (long.MinValue, v - 1), (v, long.MaxValue)),
				[.. var op, "if", "acc", ">", var t] when long.Parse(t) is var v => (ParseOp(op), (v + 1, long.MaxValue), (long.MinValue, v)),
				var op => (ParseOp(op), ((long, long)?)(long.MinValue, long.MaxValue), ((long, long)?)null),
			};

			Func<(long From, long To), (long From, long To)> ParseOp(string[] op) => op switch
			{
				["acc", "+", var n] when long.Parse(n) is var v => r => (r.From + v, r.To + v),
				// mirroring flips the range, so the old end becomes the new start
				[var n, "-", "acc"] when long.Parse(n) is var v => r => (v - r.To, v - r.From),
				_ => throw new FormatException(line),
			};
		}

		public IEnumerable<(long From, long To, long Count)> Forward((long From, long To, long Count) input)
		{
			var range = (input.From, input.To);

			// untouched part stays where it is
			if (Intersect(range, skips) is { } untouched)
			{
				yield return (untouched.From, untouched.To, input.Count);
			}

			// changed part moves (and maybe flips)
			if (Intersect(range, applies) is { } changed)
			{
				var (from, to) = apply(changed);
				yield return (from, to, input.Count);
			}
		}

		private static (long From, long To)? Intersect((long From, long To) a, (long From, long To)? b)
		{
			if (b is not { } other) return null;

			var from = Math.Max(a.From, other.From);
			var to = Math.Min(a.To, other.To);
			return from <= to ? (from, to) : null;
		}
	}

	internal class Instruction
	{
		public Func<long, long> Apply { get; }
		public Func<long, bool> Condition { get; }

		public Instruction(string line)
		{
			// acc = 160663089953198 - acc if acc > 80739620978108
			// acc = acc + 3328557010888 if acc > -27582340634089
			// acc = 50729570574116 - acc

			string[] tokens = line.Replace("acc = ", "").Split(' ');

			(Apply, Condition) = tokens switch
			{
				[.. var op, "if", "acc", var cmp, var t] => (ParseOp(op), ParseCondition(cmp, long.Parse(t))),
				var op => (ParseOp(op), _ => true),
			};

			Func<long, long> ParseOp(string[] op) => op switch
			{
				["acc", "+", var n] when long.Parse(n) is var v => acc => acc + v,
				[var n, "-", "acc"] when long.Parse(n) is var v => acc => v - acc,
				_ => throw new FormatException(line),
			};

			Func<long, bool> ParseCondition(string cmp, long t) => cmp switch
			{
				"<" => acc => acc < t,
				">" => acc => acc > t,
				_ => throw new FormatException(line),
			};
		}

		public long Execute(long acc) => Condition(acc) ? Apply(acc) : acc;
	}
}
