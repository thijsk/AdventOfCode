using Common;
using Microsoft.Z3;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace ConsoleApp2026
{
	internal class Day07 : IDay
	{
		public Day07()
		{
			PuzzleContext.UseExample = false;
			PuzzleContext.Answer1 = 0;
			PuzzleContext.Answer2 = 0;
		}

		public long Part1()
		{
			var directions = Parse(PuzzleContext.Input);

			var shovel = directions["SHOVEL"];

			var shovelLocation = shovel.Location(directions).First();

			Console.WriteLine($"Shovel is at {shovelLocation.x},{shovelLocation.y}");
			return 0;
		}

		private Dictionary<string, Direction> Parse(string[] input)
		{
			return input.Select(line => line.Split(" is "))
				 .GroupBy(parts => parts[0], parts => parts[1])      // name -> all its rule texts
				 .ToDictionary(g => g.Key, g => new Direction(g.Key, g));
		}

		public long Part2()
		{
			// I did figure out that we can go in reverse and that this is a "solve for x" (literaly)
			// I'm not doing Z3 by hand in 2026; neither am I implementing gaussian elimination. Thanks 🤖
			var (x, y) = Survey("X", PuzzleContext.Input);   
			// or: Triangulate("X", PuzzleContext.Input) with Z3

			Console.WriteLine($"X is at {x},{y}");
			return 0;
		}

		// Part 1's approach, kept symbolic: places nobody describes stay in the formula as unknowns,
		// and every extra direction for a place is a clue that lets us eliminate one of them.
		private static (long x, long y) Survey(string target, string[] input)
		{
			var places = input.Select(line => line.Split(" is "))
				.GroupBy(parts => parts[0], parts => parts[1])
				.ToDictionary(g => g.Key, g => new Bearing(g));

			Position Locate(string name) =>
				places.TryGetValue(name, out var place) ? place.Location(Locate) : Position.Unknown(name);

			var answer = Locate(target);
			var clues = new Queue<Position>(places.Values.SelectMany(place => place.Clues(Locate)));

			while (!answer.IsKnown && clues.TryDequeue(out var clue))
			{
				if (clue.IsKnown)
				{
					if (clue.X != 0 || clue.Y != 0) throw new InvalidOperationException("The directions contradict each other");
					continue;   // nothing left to learn from this one
				}

				// clue: weight·unknown + rest = 0   →   unknown = rest / -weight
				var (unknown, weight) = clue.Unknowns.First();
				var value = (clue - Position.Unknown(unknown) * weight) / -weight;

				answer = answer.Substitute(unknown, value);
				clues = new Queue<Position>(clues.Select(c => c.Substitute(unknown, value)));
			}

			return answer.IsKnown
				? (answer.X.ToLong(), answer.Y.ToLong())
				: throw new InvalidOperationException($"{target} still depends on {string.Join(", ", answer.Unknowns.Keys)}");
		}

		// Every direction is an equation; let Z3 solve all of them at once, in any direction.
		private static (long x, long y) Triangulate(string target, string[] input)
		{
			using var z3 = new Context();
			var solver = z3.MkSolver();
			var places = new Dictionary<string, (ArithExpr x, ArithExpr y)>();

			(ArithExpr x, ArithExpr y) Place(string name) =>
				places.TryGetValue(name, out var p)
					? p
					: places[name] = (z3.MkRealConst($"{name}.x"), z3.MkRealConst($"{name}.y"));

			// Rationals keep this plain linear algebra (fast); midpoints are exact averages here.
			ArithExpr Num(string s) => z3.MkReal(long.Parse(s));
			ArithExpr Half(ArithExpr a, ArithExpr b) => (a + b) / z3.MkReal(2);

			long Whole(Expr value) => value is RatNum { Denominator.Int64: 1 } r
				? r.Numerator.Int64
				: throw new InvalidOperationException($"{target} lands between grid points: {value}");

			foreach (var line in input)
			{
				var (name, rule) = line.Split(" is ");
				var (x, y) = Place(name);

				var (rx, ry) = rule.Split(' ') switch
				{
					["at", var at] when at.Split(',') is [var ax, var ay]
						=> (Num(ax), Num(ay)),
					[var offset, "from", var other] when offset.Split(',') is [var dx, var dy]
						=> (Place(other).x + Num(dx), Place(other).y + Num(dy)),
					["between", var a, "and", var b]
						=> (Half(Place(a).x, Place(b).x), Half(Place(a).y, Place(b).y)),
					_ => throw new FormatException(line)
				};

				solver.Add(z3.MkEq(x, rx), z3.MkEq(y, ry));
			}

			if (solver.Check() != Status.SATISFIABLE)
				throw new InvalidOperationException("The directions contradict each other");

			var (tx, ty) = Place(target);
			var found = (x: Whole(solver.Model.Eval(tx, true)), y: Whole(solver.Model.Eval(ty, true)));

			// Make sure it's the only place it can be, not just a place it could be.
			solver.Add(z3.MkOr(z3.MkNot(z3.MkEq(tx, z3.MkReal(found.x))),
							   z3.MkNot(z3.MkEq(ty, z3.MkReal(found.y)))));
			if (solver.Check() != Status.UNSATISFIABLE)
				throw new InvalidOperationException($"{target} is not pinned down by the directions");

			return found;
		}
	}

	internal class Direction
	{
		public string Key { get; private set; }

		public List<Func<Dictionary<string, Direction>, IEnumerable<(long x, long y)>>> Rules { get; }

		public Direction(string key, IEnumerable<string> rules)
		{
			Key = key;
			Rules = rules.Select(ParseRule).ToList();
		}

		private static Func<Dictionary<string, Direction>, IEnumerable<(long x, long y)>> ParseRule(string direction) =>
			direction switch
			{
				_ when direction.Split(' ') is ["at", var coords]
				   && coords.Split(',') is [var xs, var ys]
				   => Constant((long.Parse(xs), long.Parse(ys))),
				_ when direction.Split(' ') is [var offset, "from", var reference]
				   && offset.Split(',') is [var dxs, var dys]
				   => Offset(reference, long.Parse(dxs), long.Parse(dys)),
				_ when direction.Split(' ') is ["between", var first, "and", var second]
				   => Between(first, second),
				_ => Constant((0L, 0L))
			};

		private HashSet<(long x, long y)>? cache;

		private static IEnumerable<(long x, long y)> Locate(Dictionary<string, Direction> places, string key) =>
			places.TryGetValue(key, out var d) ? d.Location(places) : [];

		public HashSet<(long x, long y)> Location(Dictionary<string, Direction> places) =>
			cache ??= Rules.SelectMany(rule => rule(places)).ToHashSet();

		private static Func<Dictionary<string, Direction>, IEnumerable<(long x, long y)>> Constant((long x, long y) value) =>
		  _ => [value];

		private static Func<Dictionary<string, Direction>, IEnumerable<(long x, long y)>> Offset(string reference, long dx, long dy) =>
			places => Locate(places, reference).Select(p => (p.x + dx, p.y + dy));

		private static Func<Dictionary<string, Direction>, IEnumerable<(long x, long y)>> Between(string first, string second) =>
			places => from a in Locate(places, first)
					  from b in Locate(places, second)
					  select ((a.x + b.x) / 2, (a.y + b.y) / 2);
	}

	// A place described by one or more rules, located symbolically for Survey.
	internal class Bearing
	{
		public List<Func<Func<string, Position>, Position>> Rules { get; }

		private Position? location;

		public Bearing(IEnumerable<string> rules)
		{
			Rules = rules.Select(ParseRule).ToList();
		}

		// Where this place is, according to its first rule.
		public Position Location(Func<string, Position> locate) => location ??= Rules[0](locate);

		// Every other rule has to agree with the first one, so each difference must come out as (0,0).
		public IEnumerable<Position> Clues(Func<string, Position> locate) =>
			Rules.Skip(1).Select(rule => rule(locate) - Location(locate));

		private static Func<Func<string, Position>, Position> ParseRule(string direction) =>
			direction switch
			{
				_ when direction.Split(' ') is ["at", var coords]
				   && coords.Split(',') is [var xs, var ys]
				   => Constant(long.Parse(xs), long.Parse(ys)),
				_ when direction.Split(' ') is [var offset, "from", var reference]
				   && offset.Split(',') is [var dxs, var dys]
				   => Offset(reference, long.Parse(dxs), long.Parse(dys)),
				_ when direction.Split(' ') is ["between", var first, "and", var second]
				   => Between(first, second),
				_ => throw new FormatException(direction)
			};

		private static Func<Func<string, Position>, Position> Constant(long x, long y) =>
			_ => Position.At(x, y);

		private static Func<Func<string, Position>, Position> Offset(string reference, long dx, long dy) =>
			locate => locate(reference) + Position.At(dx, dy);

		private static Func<Func<string, Position>, Position> Between(string first, string second) =>
			locate => (locate(first) + locate(second)) / 2;
	}

	// A spot on the map: a fixed (X, Y) plus some weighted places we don't know (yet).
	internal record Position(ImmutableDictionary<string, Rational> Unknowns, Rational X, Rational Y)
	{
		public static Position At(long x, long y) => new(ImmutableDictionary<string, Rational>.Empty, x, y);

		public static Position Unknown(string name) => new(ImmutableDictionary<string, Rational>.Empty.Add(name, 1), 0, 0);

		public bool IsKnown => Unknowns.IsEmpty;

		public Position Substitute(string name, Position value) =>
			Unknowns.TryGetValue(name, out var weight)
				? this with { Unknowns = Unknowns.Remove(name) } + value * weight
				: this;

		public static Position operator +(Position a, Position b)
		{
			var unknowns = a.Unknowns.ToBuilder();
			foreach (var (name, weight) in b.Unknowns)
			{
				var sum = unknowns.TryGetValue(name, out var existing) ? existing + weight : weight;
				if (sum == 0) unknowns.Remove(name);
				else unknowns[name] = sum;
			}
			return new(unknowns.ToImmutable(), a.X + b.X, a.Y + b.Y);
		}

		public static Position operator -(Position a, Position b) => a + b * -1;

		public static Position operator *(Position p, Rational factor) =>
			new(p.Unknowns.ToImmutableDictionary(u => u.Key, u => u.Value * factor), p.X * factor, p.Y * factor);

		public static Position operator /(Position p, Rational divisor) => p * (1 / divisor);
	}

	// Midpoints of midpoints need exact halves, quarters, ...
	internal readonly record struct Rational
	{
		public long Numerator { get; }
		public long Denominator { get; }

		public Rational(long numerator, long denominator = 1)
		{
			if (denominator < 0) (numerator, denominator) = (-numerator, -denominator);
			var gcd = Math.Max(1, Math.Abs(Math2.GreatestCommonDivider(numerator, denominator)));
			(Numerator, Denominator) = (numerator / gcd, denominator / gcd);
		}

		public static implicit operator Rational(long value) => new(value);

		public static Rational operator +(Rational a, Rational b) =>
			new(checked(a.Numerator * b.Denominator + b.Numerator * a.Denominator), checked(a.Denominator * b.Denominator));

		public static Rational operator -(Rational a) => new(-a.Numerator, a.Denominator);

		public static Rational operator *(Rational a, Rational b) =>
			new(checked(a.Numerator * b.Numerator), checked(a.Denominator * b.Denominator));

		public static Rational operator /(Rational a, Rational b) =>
			new(checked(a.Numerator * b.Denominator), checked(a.Denominator * b.Numerator));

		public long ToLong() =>
			Denominator == 1 ? Numerator : throw new InvalidOperationException($"{this} is not on the grid");

		public override string ToString() => Denominator == 1 ? $"{Numerator}" : $"{Numerator}/{Denominator}";
	}
}
