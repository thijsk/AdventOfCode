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

		// start at 2026 and undo the instructions, last one first, to find every location ID that ends up there
		public long Part2()
		{
			var instructions = PuzzleContext.Input.Select(line => new RangeInstruction(line)).Reverse();

			List<(long From, long To)> ranges = [(2026, 2026)];
			foreach (var instruction in instructions)
			{
				ranges = JoinTouching(ranges.SelectMany(instruction.Backward));
			}

			// every location ID leads to exactly one output, so the ranges never overlap: just add up their sizes
			return ranges.Sum(r => r.To - r.From + 1);
		}

		// ranges that touch (or overlap) become one range; without this the list explodes
		private static List<(long From, long To)> JoinTouching(IEnumerable<(long From, long To)> ranges)
		{
			var result = new List<(long From, long To)>();
			foreach (var range in ranges.OrderBy(r => r.From))
			{
				var previous = result.LastOrDefault();
				if (result.Count > 0 && range.From <= previous.To + 1)
				{
					result[^1] = (previous.From, Math.Max(previous.To, range.To));
				}
				else
				{
					result.Add(range);
				}
			}

			return result;
		}
	}

	internal class RangeInstruction
	{
		// inputs for which the instruction applies / does not apply
		private readonly (long From, long To)? applies;
		private readonly (long From, long To)? skips;

		// maps an output range back to the input range that produced it (when applied)
		private readonly Func<(long From, long To), (long From, long To)> undo;

		public RangeInstruction(string line)
		{
			string[] tokens = line.Replace("acc = ", "").Split(' ');

			(undo, applies, skips) = tokens switch
			{
				[.. var op, "if", "acc", "<", var t] when long.Parse(t) is var v => (ParseOp(op), (long.MinValue, v - 1), (v, long.MaxValue)),
				[.. var op, "if", "acc", ">", var t] when long.Parse(t) is var v => (ParseOp(op), (v + 1, long.MaxValue), (long.MinValue, v)),
				var op => (ParseOp(op), ((long, long)?)(long.MinValue, long.MaxValue), ((long, long)?)null),
			};

			Func<(long From, long To), (long From, long To)> ParseOp(string[] op) => op switch
			{
				// undo a shift by shifting back
				["acc", "+", var n] when long.Parse(n) is var v => r => (r.From - v, r.To - v),

				// mirroring again undoes a mirror; it flips the range, so the old end becomes the new start
				[var n, "-", "acc"] when long.Parse(n) is var v => r => (v - r.To, v - r.From),

				_ => throw new FormatException(line),
			};
		}

		// which inputs could have produced this output range?
		public IEnumerable<(long From, long To)> Backward((long From, long To) output)
		{
			// the instruction was skipped: the input already was the output
			if (Intersect(output, skips) is { } untouched)
			{
				yield return untouched;
			}

			// the instruction was applied: undo it, but only keep inputs for which it really applies
			if (Intersect(undo(output), applies) is { } changed)
			{
				yield return changed;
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
