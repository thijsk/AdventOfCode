using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2026
{
	internal class Day09 : IDay
	{
		public Day09()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 8008943636;
			PuzzleContext.Answer2 = 0;
		}

		public long Part1()
		{
			var input = PuzzleContext.Input.GetGrid(c => c);

			var changed = true;
			while (changed) {
				changed = FillDeterministic(input);
			}

			input.ToConsole();

			var result = GetPrintTime(input);
			return result;
		}

		private bool FillDeterministic(char[,] input)
		{
			var changed = false;

			foreach (var index in input.GetIndexes().Where(i => input[i.x, i.y] is '.'))
			{
				var result = GetOptions(input, index);
				if (result.Count == 1)
				{
					input[index.x, index.y] = result.Single();
					changed = true;
				}
			}

			return changed;
		}

		private static List<char> GetOptions(char[,] input, (int x, int y) index)
		{
				IEnumerable<char> options = ['|', '-', 'F', '7', 'L', 'J'];

				var left = input.GetNeighborInDirection(index, Directions.Left);
				char? leftc = left.HasValue ? input[left.Value.x, left.Value.y] : null;
				if (leftc is null or '#' or '|' or '7' or 'J')
				{
					options = options.Except(['-', '7', 'J']);
				}

				var up = input.GetNeighborInDirection(index, Directions.Up);
				char? upc = up.HasValue ? input[up.Value.x, up.Value.y] : null;
				if (upc is null or '#' or '-' or 'L' or 'J')
				{
					options = options.Except(['|', 'L', 'J']);
				}

				var right = input.GetNeighborInDirection(index, Directions.Right);
				char? rightc = right.HasValue ? input[right.Value.x, right.Value.y] : null;
				if (rightc is null or '#' or '|' or 'F' or 'L')
				{
					options = options.Except(['-', 'F', 'L']);
				}

				var down = input.GetNeighborInDirection(index, Directions.Down);
				char? downc = down.HasValue ? input[down.Value.x, down.Value.y] : null;
				if (downc is null or '#' or '-' or 'F' or '7')
				{
					options = options.Except(['|', 'F', '7']);
				}

				// Every cell is part of the loop, so a neighbor pointing into us must be connected back
				if (leftc is '-' or 'F' or 'L')
				{
					options = options.Intersect(['-', '7', 'J']);
				}

				if (upc is '|' or 'F' or '7')
				{
					options = options.Intersect(['|', 'L', 'J']);
				}

				if (rightc is '-' or '7' or 'J')
				{
					options = options.Intersect(['-', 'F', 'L']);
				}

				if (downc is '|' or 'L' or 'J')
				{
					options = options.Intersect(['|', 'F', '7']);
				}

				return options.ToList();
		}

		private long GetPrintTime(char[,] input)
		{
			var result = 0L;
			foreach (var index in input.GetIndexes())
			{
				var c = input[index.x, index.y];
				var microseconds = c switch
				{
					'|' => 2,
					'-' => 3,
					'F' => 5,
					'7' => 7,
					'L' => 11,
					'J' => 13,
					_ => 0
				};

				result += microseconds * (1L + index.x + (1000 * index.y));
			}

			return result;

		}

		public long Part2()
		{
			var input = PuzzleContext.Input.GetGrid(c => c);

			var solution = Solve(input) ?? throw new InvalidOperationException("No closed loop found");

			solution.ToConsole();

			var result = GetPrintTime(solution);
			return result;
		}

		private sealed class State
		{
			public required char[,] Grid;
			public required int[] Parent;
			public int Blanks;

			public State Clone() => new() { Grid = (char[,])Grid.Clone(), Parent = (int[])Parent.Clone(), Blanks = Blanks };

			public int Id((int x, int y) cell) => cell.x * Grid.GetLength(1) + cell.y;

			public int Find(int i)
			{
				while (Parent[i] != i)
				{
					i = Parent[i] = Parent[Parent[i]];
				}
				return i;
			}

			/// <summary>
			/// Joins two connected cells. Returns false if they were already joined: then they close a loop.
			/// </summary>
			public bool Union((int x, int y) a, (int x, int y) b)
			{
				var rootA = Find(Id(a));
				var rootB = Find(Id(b));
				if (rootA == rootB) return false;

				Parent[rootA] = rootB;
				return true;
			}
		}

		private static readonly Dictionary<char, (int x, int y)[]> Connections = new()
		{
			['|'] = [Directions.Up, Directions.Down],
			['-'] = [Directions.Left, Directions.Right],
			['F'] = [Directions.Right, Directions.Down],
			['7'] = [Directions.Left, Directions.Down],
			['L'] = [Directions.Up, Directions.Right],
			['J'] = [Directions.Up, Directions.Left],
		};

		private char[,]? Solve(char[,] start)
		{
			var root = new State
			{
				Grid = start,
				Parent = Enumerable.Range(0, start.Length).ToArray(),
				Blanks = start.GetIndexes().Count(i => start[i.x, i.y] is '.'),
			};

			// Join the pipes that are already in the input; only right and down, so each pair is joined once
			foreach (var cell in start.GetIndexes().Where(i => start[i.x, i.y] is not '.' and not '#'))
			{
				var directions = Connections[start[cell.x, cell.y]].Intersect([Directions.Right, Directions.Down]).ToArray();
				foreach (var n in start.GetNeighborsInDirection(cell, directions).Where(n => start[n.x, n.y] is not '.' and not '#'))
				{
					if (!root.Union(cell, n) && root.Blanks > 0) return null;
				}
			}

			// The first time, every blank needs checking
			var queue = new Queue<(int x, int y)>(start.GetIndexes().Where(i => start[i.x, i.y] is '.'));
			if (!Propagate(root, queue)) return null;

			var stack = new Stack<State>();
			stack.Push(root);

			while (stack.Count > 0)
			{
				var state = stack.Pop();

				if (state.Blanks == 0)
				{
					if (IsClosedLoop(state.Grid))
					{
						return state.Grid;
					}
					continue;
				}

				// Branch on the blank with the fewest options (fail first).
				// After propagating, every blank has at least 2, so the first one with 2 will do.
				(int x, int y) blank = default;
				List<char>? options = null;
				foreach (var cell in state.Grid.GetIndexes().Where(i => state.Grid[i.x, i.y] is '.'))
				{
					var cellOptions = GetOptions(state.Grid, cell);
					if (options is null || cellOptions.Count < options.Count)
					{
						(blank, options) = (cell, cellOptions);
						if (options.Count <= 2) break;
					}
				}

				foreach (var option in options!)
				{
					var child = state.Clone();
					if (Place(child, blank, option)
						&& Propagate(child, new Queue<(int x, int y)>(BlankNeighbors(child.Grid, blank))))
					{
						stack.Push(child);
					}
				}
			}

			return null;
		}

		/// <summary>
		/// Fills blanks that have only one option. Only the blanks next to a changed cell are rechecked.
		/// Returns false on a dead end: a blank with no options, or a loop that closed too early.
		/// </summary>
		private bool Propagate(State state, Queue<(int x, int y)> queue)
		{
			while (queue.Count > 0)
			{
				var cell = queue.Dequeue();
				if (state.Grid[cell.x, cell.y] is not '.') continue;

				var options = GetOptions(state.Grid, cell);
				if (options.Count == 0) return false;
				if (options.Count > 1) continue;

				if (!Place(state, cell, options.Single())) return false;

				foreach (var neighbor in BlankNeighbors(state.Grid, cell))
				{
					queue.Enqueue(neighbor);
				}
			}

			return true;
		}

		/// <summary>
		/// Puts a pipe in a blank cell. Returns false if it closes a loop while there are still blanks left.
		/// </summary>
		private bool Place(State state, (int x, int y) cell, char pipe)
		{
			state.Grid[cell.x, cell.y] = pipe;
			state.Blanks--;
			return Join(state, cell);
		}

		/// <summary>
		/// Joins a pipe to the filled neighbors it connects to. Returns false if that closes a loop while there are still blanks left.
		/// </summary>
		private static bool Join(State state, (int x, int y) cell)
		{
			var neighbors = state.Grid.GetNeighborsInDirection(cell, Connections[state.Grid[cell.x, cell.y]]);
			foreach (var n in neighbors.Where(n => state.Grid[n.x, n.y] is not '.' and not '#'))
			{
				if (!state.Union(cell, n) && state.Blanks > 0)
				{
					return false;
				}
			}

			return true;
		}

		private static IEnumerable<(int x, int y)> BlankNeighbors(char[,] grid, (int x, int y) cell)
			=> grid.GetNeighbors(cell).Where(n => grid[n.x, n.y] is '.');

		private static readonly Dictionary<char, (int x, int y)> FirstExit = new()
		{
			['-'] = Directions.Right,
			['|'] = Directions.Down,
			['F'] = Directions.Right,
			['7'] = Directions.Down,
			['L'] = Directions.Right,
			['J'] = Directions.Up,
		};

		private bool IsClosedLoop(char[,] input)
		{
			var start = input.GetIndexes().First(i => input[i.x, i.y] is not '#');
			var totalCells = input.GetIndexes().Count(i => input[i.x, i.y] is not '#');

			if (!FirstExit.TryGetValue(input[start.x, start.y], out var dir))
			{
				return false;
			}

			var pos = start;
			var visited = 0;

			while (true)
			{
				var next = input.GetNeighborInDirection(pos, dir);
				if (!next.HasValue)
				{
					return false;
				}

				pos = next.Value;
				var newDir = Turn(input[pos.x, pos.y], dir);
				if (!newDir.HasValue)
				{
					return false; 
				}

				dir = newDir.Value;
				visited++;

				if (pos == start)
				{
					return visited == totalCells;
				}

				if (visited > totalCells)
				{
					return false;
				}
			}
		}

		private static (int x, int y)? Turn(char c, (int x, int y) dir) => c switch
		{
			'-' when dir == Directions.Left || dir == Directions.Right => dir,
			'|' when dir == Directions.Up || dir == Directions.Down => dir,
			'F' when dir == Directions.Left => Directions.Down,
			'F' when dir == Directions.Up => Directions.Right,
			'7' when dir == Directions.Right => Directions.Down,
			'7' when dir == Directions.Up => Directions.Left,
			'L' when dir == Directions.Down => Directions.Right,
			'L' when dir == Directions.Left => Directions.Up,
			'J' when dir == Directions.Down => Directions.Left,
			'J' when dir == Directions.Right => Directions.Up,
			_ => null
		};
	}
}
