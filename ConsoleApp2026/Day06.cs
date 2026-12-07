using Common;

namespace ConsoleApp2026
{
	internal class Day06 : IDay
	{
		public Day06()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 1360;
			PuzzleContext.Answer2 = 2026;
		}

		public long Part1()
		{
			var lights = Parse(PuzzleContext.Input);

			var corners = lights.Where(l => l.Value.Count() == 2);

			var size = (long)Math.Sqrt(lights.Count());

			var grid = new long[size, size];

			grid[0, 0] = corners.First().Key;

			FillGrid(lights, grid);

			var middle = size / 2;

			return grid[middle, middle];
		}

		private void FillGrid(Dictionary<long, List<long>> lights, long[,] grid)
		{
			var prev = grid[0, 0];
			var seen = new HashSet<long>();
			seen.Add(prev);

			for (var c = 1; c < grid.GetLength(0); c++)
			{
				var next = lights.First(l => !seen.Contains(l.Key) && l.Value.Count <= 3 && l.Value.Contains(prev)).Key;
				grid[0, c] = next;
				prev = next;
				seen.Add(prev);
			}

			for (var r = 1; r < grid.GetLength(1); r++)
			{
				for (var c = 0; c < grid.GetLength(0); c++)
				{
					prev = grid[r - 1, c];
					var next = lights.First(l => !seen.Contains(l.Key) && l.Value.Contains(prev)).Key;
					grid[r, c] = next;
					seen.Add(next);
				}
			}

		}

		private Dictionary<long,List<long>> Parse(string[] input)
		{
			var result = new Dictionary<long,List<long>>();
			foreach (var item in input)
			{
				var (firstStr, otherStr) = item.Split('-');

				var first = long.Parse(firstStr);

				var others = otherStr.Split(',').Select(long.Parse).ToList();

				if (result.ContainsKey(first))
				{
					result[first] = [.. result[first].Union(others).Distinct()];
				}
				else
				{
					result.Add(first, others);
				}

				foreach (var other in others)
				{
					if (result.ContainsKey(other))
					{
						result[other] = [.. result[other].Union([first]).Distinct()];
					}
					else
					{
						result.Add(other, [first]);
					}
				}
			}

			return result;
		}

		public long Part2()
		{
			var lights = Parse(PuzzleContext.Input);

			var corners = lights.Where(l => l.Value.Count() == 2);

			var size = (long)Math.Sqrt(lights.Count());

			var grid = new long[size, size];

			grid[0, 0] = corners.First().Key;

			FillGrid(lights, grid);

			grid = Orient(grid);

			var l1 = grid.Find(1).First();
			// var l2 = grid.Find(2).First();
			// var l3 = grid.Find(3).First();

			var xoffset = 47 - l1.x;
			var yoffset = 30 - l1.y;

			// l1.x += xoffset;
			// l1.y += yoffset;

			// l2.x += xoffset;
			// l2.y += yoffset;

			// l3.x += xoffset;
			// l3.y += yoffset;

			// Console.WriteLine($"{l1} {l2} {l3}");

			var l2026 = grid.Find(2026).First();

			var x = l2026.x + xoffset;
			var y = l2026.y + yoffset;

			Console.WriteLine($"{x},{y}");
			return 2026;
		}

		/// <summary>
		/// Try all 8 orientations (4 rotations, with and without flip) until
		/// lights 1, 2 and 3 are in the right place:
		/// from left to right 2, 1, 3; from top to bottom 1, 3, 2.
		/// </summary>
		private static long[,] Orient(long[,] grid)
		{
			for (var flip = 0; flip < 2; flip++)
			{
				for (var rot = 0; rot < 4; rot++)
				{
					var l1 = grid.Find(1).First();
					var l2 = grid.Find(2).First();
					var l3 = grid.Find(3).First();

					if (l2.x < l1.x && l1.x < l3.x &&
						l1.y < l3.y && l3.y < l2.y)
					{
						return grid;
					}

					grid = grid.RotateRight();
				}
				grid = grid.FlipHorizontal();
			}

			throw new InvalidOperationException("No orientation matches");
		}
	}
}
