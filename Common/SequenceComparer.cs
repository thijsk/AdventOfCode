using System.Collections.Generic;
using System.Linq;

namespace Common
{
	/// <summary>
	/// Compares arrays by their contents instead of by reference,
	/// so an array can be used as a key in a HashSet or Dictionary.
	/// </summary>
	public class SequenceComparer<T> : IEqualityComparer<T[]>
	{
		public static readonly SequenceComparer<T> Instance = new();

		public bool Equals(T[]? a, T[]? b) => ReferenceEquals(a, b) || (a != null && b != null && a.SequenceEqual(b));

		public int GetHashCode(T[] items) => items.GetHashCodeOfList();
	}
}
