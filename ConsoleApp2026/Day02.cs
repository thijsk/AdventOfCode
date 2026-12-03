using Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2026
{
	internal class Day02 : IDay
	{
		private string waypoints = "roygbv";

		public long Part1()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 3568;


			var circle = waypoints.AsCircular();
			var ce = circle.GetEnumerator();

			var i = 0L;
			ce.MoveNext();
			foreach (var c in PuzzleContext.Input[0])
			{
				ConsoleX.WriteLine($"Looking for {c} currently at {i} current is {ce.Current}");
				do
				{
					i++;
					ce.MoveNext();
				}
				while (ce.Current != c);
			}

			return i;

		}

		public long Part2()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer2 = 5845;


			var circle = waypoints.AsCircular();
			var ce = circle.GetEnumerator();

			var n = waypoints.Length;
			var sorted = new string(
				PuzzleContext.Input[0]
					.OrderByDescending(c =>
					{
						var i = waypoints.IndexOf(c);
						return i == 0 ? n : i; // 'r' (index 0) goes first, the rest descend
					})
					.ToArray());

			var i = 0L;
			ce.MoveNext();
			foreach (var c in sorted)
			{
				ConsoleX.WriteLine($"Looking for {c} currently at {i} current is {ce.Current}");
				do
				{
					i++;
					ce.MoveNext();
				}
				while (ce.Current != c);
			}

			return i;

		}

		public long Part2a()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer2 = 0;


			var circle = waypoints.AsCircular();
			var ce = circle.GetEnumerator();

			var routes = PuzzleContext.Input[0].ToList();

			var i = 0L;
			ce.MoveNext();

			while (true)
			{
				char? c = FindNext(routes, ce.Current);
				if (c == null)
					break;

				Console.WriteLine($"Looking for {c} currently at {i} current is {ce.Current}");
				do
				{
					i++;
					ce.MoveNext();
				}
				while (ce.Current != c);
			}

			return i;
		}

		private char? FindNext(List<char> routes, char current)
		{
			foreach (var next in NextWaypointByDistance(current))
			{
				if (routes.Remove(next))
					return next;
			}

			return null; ;
		}

		private readonly Dictionary<char, char[]> nextWaypointCache = new();

		public char[] NextWaypointByDistance(char current)
		{
			if (!nextWaypointCache.TryGetValue(current, out var cached))
			{
				cached = ComputeNextWaypointByDistance(current);
				nextWaypointCache[current] = cached;
			}

			// Return a copy so a caller changing the array cannot corrupt the cache.
			return (char[])cached.Clone();
		}

		private char[] ComputeNextWaypointByDistance(char current)
		{
			var index = waypoints.IndexOf(current);
			if (index < 0)
				throw new ArgumentException($"'{current}' is not a waypoint.", nameof(current));

			var n = waypoints.Length;

			return Enumerable.Range(0, n)
				.OrderByDescending(i => i == index ? n : (i - index + n) % n)
				.Select(i => waypoints[i])
				.ToArray();
		}
	}
}
