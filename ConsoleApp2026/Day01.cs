using Common;
using System.Linq;

namespace ConsoleApp2026
{
	internal class Day01 : IDay
	{
		public long Part1()
		{
			PuzzleContext.Answer1 = 228101132;
			PuzzleContext.UseExample = false;
			var list = Parse(PuzzleContext.Input);
			var counts = list.GroupBy(i => i).Select(g => new { Count = g.Count(), Key = g.Key }).OrderByDescending(x => x.Count).ToList();

			var top3 = counts.Take(3).Select(x => x.Key).ToList();

			return top3.Aggregate(1L, (acc, x) => acc * x);
		}

		public long Part2()
		{
			PuzzleContext.Answer2 = 82294380;
			PuzzleContext.UseExample = false;
			var list = Parse(PuzzleContext.Input);
			var counts = list.GroupBy(i => i).Select(g => new { Count = g.Count(), Key = g.Key }).OrderBy(x => x.Count).ToList();

			var top3 = counts.Take(3).Select(x => x.Key).ToList();

			return top3.Aggregate(1L, (acc, x) => acc * x);
		}


		private List<long> Parse(string[] input)
		{
			return input.Select(i => Convert.ToInt64(i)).ToList();
		}
	}
}
