using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2026
{
	internal class Day10 : IDay
	{
		public Day10()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 31585075200;
			PuzzleContext.Answer2 = 670680000;
		}

		public long Part1()
		{
			var maps = PuzzleContext.Input.SplitByEmptyLines();

			var results = new List<long>();


			foreach (var map in maps.Select(m => m.GetGrid()))
			{
				var robots = map.Find('@');
				var mapresults = 0L;

				foreach (var robot in robots)
				{
					var (path, weight) = map.Dijkstra(robot, (m, s) => m.GetNeighbors(s).Where(n => map[n.x, n.y] is '.' or 'S').Select(n => (n, 1L)), g => map[g.x, g.y] == 'S');

					if (path != null)
					{
						mapresults += weight;
					}
				}

				results.Add(mapresults);
			}

			return results.Aggregate((a, b) => a * b);
		}

		public long Part2()
		{
			var maps = PuzzleContext.Input.SplitByEmptyLines();
			var results = new List<long>();

			foreach (var map in maps.Select(m => m.GetGrid()))
			{
				var steps = SolveJoint(map);
				Console.WriteLine($"map: {steps}");
				results.Add(steps);
			}

			return results.Aggregate((a, b) => a * b);
		}

		/// <summary>
		/// Fewest remote-control commands that bring every robot onto its S at the same moment.
		/// Every command moves all robots in the same direction; a robot facing a wall stays put.
		/// </summary>
		private static long SolveJoint(char[,] map)
		{
			var robots = map.Find('@').ToArray();

			// For every robot: how many steps each cell in its compartment is away from its own S.
			// (This is the part-1 distance; a robot can never reach S faster than this.)
			var distanceTables = map.Find('S').Select(goal => StepsFrom(map, goal)).ToList();
			var stepsToGoal = robots.Select(robot => distanceTables.Single(table => table.ContainsKey(robot))).ToArray();

			// Lower bound on the remaining commands: the robot that is furthest from its S.
			int MinimumCommandsLeft((int x, int y)[] positions) =>
				positions.Select((position, robot) => stepsToGoal[robot][position]).Max();

			// A* search where one "state" is the positions of all robots together.
			var queue = new PriorityQueue<((int x, int y)[] positions, int commands), int>();
			var visited = new HashSet<(int x, int y)[]>(SequenceComparer<(int x, int y)>.Instance);
			queue.Enqueue((robots, 0), MinimumCommandsLeft(robots));

			while (queue.TryDequeue(out var current, out _))
			{
				if (MinimumCommandsLeft(current.positions) == 0)
					return current.commands; // every robot is on its S

				if (!visited.Add(current.positions))
					continue;

				foreach (var direction in Directions.AllCardinal)
				{
					var next = current.positions.Select(position => Move(map, position, direction)).ToArray();
					if (visited.Contains(next))
						continue;

					var commands = current.commands + 1;
					queue.Enqueue((next, commands), commands + MinimumCommandsLeft(next));
				}
			}

			return -1; // no command sequence works
		}

		/// <summary>Where a robot ends up after one command: one step, unless there is a wall.</summary>
		private static (int x, int y) Move(char[,] map, (int x, int y) position, (int x, int y) direction)
		{
			var target = (x: position.x + direction.x, y: position.y + direction.y);
			return map[target.x, target.y] == '#' ? position : target;
		}

		/// <summary>Breadth-first search from start: steps needed to reach every open cell.</summary>
		private static Dictionary<(int x, int y), int> StepsFrom(char[,] map, (int x, int y) start)
		{
			var steps = new Dictionary<(int x, int y), int> { [start] = 0 };
			var queue = new Queue<(int x, int y)>([start]);

			while (queue.TryDequeue(out var cell))
			{
				foreach (var direction in Directions.AllCardinal)
				{
					var neighbor = Move(map, cell, direction);
					if (steps.TryAdd(neighbor, steps[cell] + 1))
						queue.Enqueue(neighbor);
				}
			}

			return steps;
		}
	}
}
