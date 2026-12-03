using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2026
{
	internal class Day03 : IDay
	{
		public long Part1()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 384;


			var squares = 0l;

			var grid = PuzzleContext.Input.GetGrid();

			var rows = grid.GetRowCount();
			var cols = grid.GetColumnCount();

			foreach (var tree in grid.Find('#'))
			{

				var maxSize = Math.Min(rows - 1 - tree.x, cols - 1 - tree.y);

				for (var size = 1; size <= maxSize; size++)
				{
					if (grid[tree.x, tree.y + size] == '#' &&
						grid[tree.x + size, tree.y] == '#' &&
						grid[tree.x + size, tree.y + size] == '#')
					{
						squares++;
					}
				}
			}


			return squares;
		}

		public long Part2()
		{
			PuzzleContext.Answer2 = 1785;

			var squares = 0l;

			var grid = PuzzleContext.Input.GetGrid();

			var trees = grid.Find('#').ToList();

			foreach (var topLeft in trees)
			{
				foreach (var topRight in trees)
				{
					var dx = topRight.x - topLeft.x;
					var dy = topRight.y - topLeft.y;

					if (dy <= 0 || dx < 0)
					{
						// only look "down"
						continue;
					}

					var bottomLeft = (x: topLeft.x + dy, y: topLeft.y - dx);
					var bottomRight = (x: topRight.x + dy, y: topRight.y - dx);

					if (grid.IsInGrid(bottomLeft) && grid[bottomLeft.x, bottomLeft.y] == '#' &&
						grid.IsInGrid(bottomRight) && grid[bottomRight.x, bottomRight.y] == '#')
					{
						squares++;
					}
				}
			}
			return squares;
		}
	}
}
