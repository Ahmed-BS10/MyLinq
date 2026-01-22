using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public static class MyEnumerable
{
    public static T First<T>(this IEnumerable<T> source)
    {
        if (source == null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        foreach (T item in source)
        {
            return item;
        }
        throw new InvalidOperationException("Sequence contains no elements");
    }
    public static T? FirstOrDefault<T>(this IEnumerable<T> source)
    {
        foreach (T item in source)
        {
            return item;
        }
        return default(T);
    }
    public static T Single<T>(this IEnumerable<T> source)
    {
        var enumerrator = source.GetEnumerator();

        if (!enumerrator.MoveNext())
            throw new InvalidOperationException("the source squence is empty");

        var item = enumerrator.Current;

        if (enumerrator.MoveNext())
            throw new InvalidOperationException("the source squence contains more than one itmes");

        return item;
    }
    public static T? SingleOrDefault<T>(this IEnumerable<T> source)
    {
        var enumerrator = source.GetEnumerator();

        var item = enumerrator.Current;

        if (enumerrator.MoveNext())
            throw new InvalidOperationException("the source squence contains more than one itmes");

        return default(T);
    }
    public static T ElementAt<T>(this IEnumerable<T> source, int index)
    {
        int currentIndex = 0;
        foreach (T item in source)
        {
            if (currentIndex == index)
            {
                return item;
            }

            currentIndex++;
        }

        throw new ArgumentOutOfRangeException(nameof(index), "the index was out of range of the source sequence");
    }
    public static T? ElementAtOrDefault<T>(this IEnumerable<T> source, int index)
    {
        int currentIndex = 0;
        foreach (T item in source)
        {
            if (currentIndex == index)
            {
                return item;
            }

            currentIndex++;
        }
        return default(T);

    }
    public static IEnumerable<T> Where<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        foreach (T item in source)
        {
            if (predicate(item))
                yield return item;
        }

    }
    public static IEnumerable<T> Take<T>(this IEnumerable<T> source, int count)
    {
        int taken = 0;
        foreach (T item in source)
        {
            if (taken >= count)
            {
                yield break;

            }

            yield return item;
            taken++;
        }
    }
    public static IEnumerable<T> TakeWhile<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        foreach (T item in source)
        {
            if (!predicate(item))
            {
                yield break;
            }
            yield return item;
        }

    }
    public static IEnumerable<T> Skip<T>(this IEnumerable<T> source, int count)
    {
        int skippen = 0;
        foreach (T item in source)
        {
            if (skippen < count)
            {
                skippen++;
                continue;

            }
            yield return item;
        }
    }
    public static IEnumerable<T> SkipWhile<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        bool skipen = true;
        foreach (T item in source)
        {
            if (skipen && predicate(item))
            {
                continue;
            }
            skipen = false;
            yield return item;
        }
    }
    public static IEnumerable<TResult> Select<T, TResult>(this IEnumerable<T> source , Func<T,TResult> selector)
    {
        foreach(var item in source)
        {
            yield return selector(item);
        }
    }
   
}