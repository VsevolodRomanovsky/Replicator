namespace Scaffolding.Extensions;

/// <summary>
/// Provides extension methods for IReadOnlyList&lt;T&gt;.
/// </summary>
public static class IReadOnlyListExtensions
{
    /// <summary>
    /// Sorts an IReadOnlyList&lt;T&gt; in-place if it's a List&lt;T&gt;, otherwise throws a NotSupportedException.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The IReadOnlyList&lt;T&gt; to sort.</param>
    /// <param name="comparer">The IComparer&lt;T&gt; to use for sorting.</param>
    /// <exception cref="NotSupportedException">Thrown if the list is not a List&lt;T&gt;.  Consider alternative strategies if you need to modify the original collection. For example, if the underlying collection could be made a List&lt;T&gt; this would be simplified.</exception>
    public static void Sort<T>(this IList<T> list, IComparer<T> comparer)
    {
        if (list is List<T> l)
        {
            l.Sort(comparer);
        }
        else
        {
            // If not a list, create a new sorted list. Less performant, but works for any IReadOnlyList.
            var sortedList = list.OrderBy(x => x, comparer).ToList();
            // This won't work directly as you can't modify the original IReadOnlyList
            // Consider alternative strategies if you need to modify the original collection.
            // For example, if table.Columns could be made a List<DatabaseColumn> this would be simplified.
            throw new NotSupportedException("Sorting a non-List IReadOnlyList is not supported by this method.  Consider changing table.Columns to List<DatabaseColumn>.");
        }
    }
}