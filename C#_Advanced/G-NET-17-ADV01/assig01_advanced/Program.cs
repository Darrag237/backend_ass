namespace assig01_advanced
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             
             Q1:

// Generic class: a class that works with any data type.
// Benefits: Reusability, Type Safety, Performance.
            -------------------------------------------------------------
            Q2:

public class Container<T>
{
    private T item;

    public void Add(T value)
    {
        item = value;
    }

    public T Get()
    {
        return item;
    }
}
                        -------------------------------------------------------------
            Q3:

public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}
            -------------------------------------------------------------

Q4:

public static void Swap<T>(ref T a, ref T b)
{
    T temp = a;
    a = b;
    b = temp;
}
            -------------------------------------------------------------

Q5:

public static T FindMax<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b) > 0 ? a : b;
}
            -------------------------------------------------------------

Q6:

public interface IRepository<T>
{
    void Add(T item);
    void Remove(T item);
    T Get(int id);
}
            -------------------------------------------------------------

Q7:

public class ValueContainer<T> where T : struct
{
    public T Value { get; set; }
}
            -------------------------------------------------------------

Q8:

public class ReferenceContainer<T> where T : class
{
    public T Value { get; set; }
}
            -------------------------------------------------------------

Q9:

public class Factory<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}
            -------------------------------------------------------------

Q10:

public interface ILogger
{
    void Log(string message);
}

public class Service<T> where T : ILogger
{
}
            -------------------------------------------------------------

Q11:

public class Person
{
}

public class Repository<T> where T : Person
{
}
            -------------------------------------------------------------

Q12:

public interface ILogger
{
}

public class BaseEntity
{
}

public class Manager<T>
    where T : BaseEntity, ILogger, new()
{
}
            -------------------------------------------------------------

Q13:

// default returns the default value of a type.
// int => 0
// bool => false
// string => null
            -------------------------------------------------------------

Q14:

public class SafeList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        if (index >= 0 && index < items.Count)
            return items[index];

        return default(T);
    }
}
            -------------------------------------------------------------

Q15:

// Covariance allows using a more derived type.
// 'out' enables covariance.

public interface IProducer<out T>
{
    T Get();
}
            -------------------------------------------------------------

Q16:

// Contravariance allows using a less derived type.
// 'in' enables contravariance.

public interface IConsumer<in T>
{
    void Consume(T item);
}
            -------------------------------------------------------------

Q17:

// Covariance (out):
// Derived -> Base

// Contravariance (in):
// Base -> Derived
            -------------------------------------------------------------

Q18:

public class Counter<T>
{
    public static int Count;

    public Counter()
    {
        Count++;
    }
}

// Counter<int>.Count and Counter<string>.Count
// are separate static values.
            -------------------------------------------------------------

Q19:

public class BaseClass<T>
{
    public T Data { get; set; }
}

public class DerivedClass<T> : BaseClass<T>
{
}
            -------------------------------------------------------------

Q20:

using System;
using System.Collections.Generic;

public class CacheItem<TValue>
{
    public TValue Value { get; set; }
    public DateTime ExpirationTime { get; set; }
}

public class Cache<TKey, TValue>
{
    private readonly Dictionary<TKey, CacheItem<TValue>> cache =
        new Dictionary<TKey, CacheItem<TValue>>();

    public void Add(TKey key, TValue value, TimeSpan expiration)
    {
        cache[key] = new CacheItem<TValue>
        {
            Value = value,
            ExpirationTime = DateTime.Now.Add(expiration)
        };
    }

    public TValue Get(TKey key)
    {
        if (cache.ContainsKey(key))
        {
            var item = cache[key];

            if (DateTime.Now <= item.ExpirationTime)
                return item.Value;

            cache.Remove(key);
        }

        return default(TValue);
    }

    public bool Remove(TKey key)
    {
        return cache.Remove(key);
    }

    public bool Contains(TKey key)
    {
        return cache.ContainsKey(key) &&
               DateTime.Now <= cache[key].ExpirationTime;
    }
}
             
             */
        }
    }
}
