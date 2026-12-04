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
			PuzzleContext.UseExample = true;
			PuzzleContext.Answer1 = 8157;
			PuzzleContext.Answer2 = 1675;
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
			for (int length = 1; ; length++)
			{
				var pattern = PatternFor(barcode, length);

				ConsoleX.WriteLine($"Try: {pattern}");

				var fits = PatternMatchesBarcode(pattern, barcode);

				ConsoleX.WriteLine(fits);

				if (fits)
					return length;
			}
		}

		// The only pattern of this length that can fit is the start of the barcode itself.
		// Where the barcode has a '?', look one pattern-length further (and further) for the real letter.
		private static string PatternFor(string barcode, int length)
		{
			const string colors = "roygbv";
			var pattern = new char[length];
			for (int p = 0; p < length; p++)
			{
				pattern[p] = colors[0]; // only '?' at this position: any color fits
				for (int i = p; i < barcode.Length; i += length)
				{
					if (barcode[i] != '?')
					{
						pattern[p] = barcode[i];
						break;
					}
				}
			}
			return new string(pattern);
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
			var barcode = string.Join("", PuzzleContext.Input);

			return FindShortestMatch(barcode);
		}
	}
}
