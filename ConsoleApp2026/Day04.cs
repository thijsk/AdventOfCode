using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2026
{
	internal class Day04 : IDay
	{
		public Day04()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 8157;
			PuzzleContext.Answer2 = 0;
		}

		public long Part1()
		{
			var answer = 0L;
			foreach (var barcode in PuzzleContext.Input)
			{
				answer += FindShortestMatch(barcode);
			}

			return answer;
		}

		private long FindShortestMatch(string barcode)
		{
			bool fits = false;
			string pattern = string.Empty;
			long n = 0;
			while (!fits)
			{
				n++;
				pattern = PatternFor(n);

				ConsoleX.WriteLine($"Try: {pattern}");

				fits = PatternMatchesBarcode(pattern, barcode);

				ConsoleX.WriteLine(fits);
			}

			return pattern.Length;
		}

		// 1 -> r, 2 -> o, ... 6 -> v, 7 -> rr, 8 -> ro, ... (like spreadsheet column names)
		private static string PatternFor(long n)
		{
			const string colors = "roygbv";
			var pattern = string.Empty;
			while (n > 0)
			{
				n--;
				pattern = colors[(int)(n % colors.Length)] + pattern;
				n /= colors.Length;
			}
			return pattern;
		}

		private bool PatternMatchesBarcode(string pattern, string barcode)
		{
			// pattern migth be shorter than barcode, just keep repeating it.
			using var pe = pattern.AsCircular().GetEnumerator();

			// loop through barcode, if every position either matches pattern or it is a '?' then there is a match
			foreach (var c in barcode)
			{
				pe.MoveNext();
				if (c != '?' && c != pe.Current)
					return false;
			}

			return true;
		}

		public long Part2()
		{
			return 0;
		}
	}
}
