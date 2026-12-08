using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2026
{
	internal class Day08 : IDay
	{
		public Day08()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 0;
			PuzzleContext.Answer2 = 0;
		}

		public long Part1()
		{
			var (seed, start, length) = Parse(PuzzleContext.Input);

			var extendedSeed = seed.ToList();

			var n = 1;
			while (extendedSeed.Count() < start + length)
			{
				var extension = extendedSeed[(n - 1)..(n-1+n)];
				extension.Reverse();
				extendedSeed.AddRange(extension);
				Console.WriteLine($"{n}: {new string(extendedSeed.ToArray())}");
				n++;
			}
			var password = new string(extendedSeed[((int)start - 1)..((int)start -1 + (int)length)].ToArray());
			Console.WriteLine(password);
			return 0;
		}

		private (string seed, long start, long length) Parse(string[] input)
		{
			var seed = input[0].Split(": ").Last();
			var start = long.Parse(input[1].Split(": ").Last());
			var length = long.Parse(input[2].Split(": ").Last());

			return (seed, start, length);
		}

		public long Part2()
		{
			var (seed, start, length) = Parse(PuzzleContext.Input);

			start += 100000000000000;

			// // 0-based positions of the first and last letter of the password
			// long first = start - 1;
			// long last = first + length - 1;

			// // Only build the real string up to this size; past that, just count its length.
			// const int buildLimit = 30_000_000;

			// var extendedSeed = seed.ToList();
			// long totalLength = extendedSeed.Count; // length the full string would have

			// long n = 1;
			// // Keep going while step n's block ends before the password starts.
			// // Step n's block covers positions totalLength .. totalLength + n - 1.
			// while (totalLength + n <= first)
			// {
			// 	if (extendedSeed.Count < buildLimit)
			// 	{
			// 		var extension = extendedSeed.GetRange((int)(n - 1), (int)n);
			// 		extension.Reverse();
			// 		extendedSeed.AddRange(extension);
			// 	}
			// 	totalLength += n;
			// 	n++;
			// }

			// // Step n's block contains the start of the password.
			// if (last >= totalLength + n)
			// 	throw new Exception("Password spans two blocks; this shortcut doesn't handle that.");

			// // Step n copies positions n-1 .. 2n-2, so those must be in the part we built.
			// if (2 * n - 2 >= extendedSeed.Count)
			// 	throw new Exception("Built string too short; raise buildLimit.");

			// // Rebuild step n's block: copy positions n-1 .. 2n-2 and reverse.
			// var block = extendedSeed.GetRange((int)(n - 1), (int)n);
			// block.Reverse();

			// // The password starts this far into the block.
			// int offset = (int)(first - totalLength);
			// var password = new string(block.GetRange(offset, (int)length).ToArray());
			// Console.WriteLine(password);

			StringBuilder password = new();
			

			for (var p = start - 1; p < start + length - 1; p++)
			{
				long pos = p;

				// keep reducing until pos is inside the seed
				while (pos >= seed.Length)
				{
					// find out which step wrote pos:
					// q = position counted from the end of the seed,
					// step n covers q in [T(n-1), T(n)) where T(n) = n(n+1)/2
					long q = pos - seed.Length;
					long n = (Math2.IntegerSqrt(8 * q + 1) - 1) / 2 + 1;

					// how far into step n's block is pos?
					long k = q - (n - 1) * n / 2;

					// step n copied positions n-1 .. 2n-2, reversed
					long lastCopied = (n - 1) + n - 1;
					pos = lastCopied - k;
				}

				password.Append(seed[(int)pos]);
			}

			Console.WriteLine(password);
			return 0;
		}
	}
}
