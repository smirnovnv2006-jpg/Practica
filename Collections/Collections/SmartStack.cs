using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Представляет структуру данных "Умный стек" на основе массива.
/// </summary>
/// <typeparam name="T">Тип элементов в стеке.</typeparam>
public class SmartStack<T> : IEnumerable<T>
{
    private T[] _items;
    private int _count;

    /// <summary> Создает стек с емкостью 4. </summary>
    public SmartStack()
    {
        _items = new T[4];
        _count = 0;
    }

    /// <summary>
    /// Инициализирует стек с заданной ёмкостью.
    /// </summary>
    /// <param name="capacity">Начальная ёмкость массива.</param>
    public SmartStack(int capacity)
    {
        if (capacity < 0) throw new ArgumentException("Capacity не может быть отрицательным");
        _items = new T[capacity];
        _count = 0;
    }

    /// <summary>
    /// Создает стек из коллекции.
    /// </summary>
    /// <param name="collection">Коллекция для копирования.</param>
    public SmartStack(IEnumerable<T> collection)
    {
        int count = 0;
        foreach (var item in collection)
            count++;

        _items = new T[count];
        int index = 0;
        foreach (var item in collection)
        {
            _items[index] = item;
            index++;
        }
        _count = count;
    }

    /// <summary>
    /// Добавляет элемент на вершину стека.
    /// </summary>
    /// <param name="value">Элемент для добавления.</param>
    public void Push(T value)
    {
        if (_count == _items.Length)
        {
            T[] newItems = new T[_items.Length * 2];
            for (int i = 0; i < _count; i++)
                newItems[i] = _items[i];
            _items = newItems;
        }
        _items[_count] = value;
        _count++;
    }

    /// <summary>
    /// Добавляет коллекцию элементов на вершину стека.
    /// </summary>
    /// <param name="items">Коллекция элементов.</param>
    public void PushRange(IEnumerable<T> items)
    {
        foreach (var item in items)
            Push(item);
    }

    /// <summary>
    /// Удаляет и возвращает элемент с вершины стека.
    /// </summary>
    /// <returns>Элемент с вершины стека.</returns>
    /// <exception cref="InvalidOperationException">Выбрасывается, если стек пуст.</exception>
    public T Pop()
    {
        if (_count == 0)
            throw new InvalidOperationException("Стек пуст");
        _count--;
        return _items[_count];
    }

    /// <summary>
    /// Возвращает элемент с вершины стека без его удаления.
    /// </summary>
    /// <returns>Элемент с вершины стека.</returns>
    /// <exception cref="InvalidOperationException">Выбрасывается, если стек пуст.</exception>
    public T Peek()
    {
        if (_count == 0)
            throw new InvalidOperationException("Стек пуст");
        return _items[_count - 1];
    }

    /// <summary>
    /// Проверяет, содержит ли стек указанный элемент.
    /// </summary>
    /// <param name="item">Элемент для поиска.</param>
    /// <returns>True, если элемент найден; иначе false.</returns>
    public bool Contains(T item)
    {
        for (int i = 0; i < _count; i++)
        {
            if (Equals(item, _items[i]))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Количество элементов в стеке.
    /// </summary>
    public int Count => _count;

    /// <summary>
    /// Текущая ёмкость внутреннего массива.
    /// </summary>
    public int Capacity => _items.Length;

    /// <summary>
    /// Возвращает перечислитель, который осуществляет итерацию от вершины к основанию.
    /// </summary>
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = _count - 1; i >= 0; i--)
            yield return _items[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Получает элемент по глубине (0 - вершина, Count-1 - основание).
    /// </summary>
    /// <param name="index">Индекс элемента по глубине.</param>
    /// <returns>Элемент стека.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Выбрасывается при выходе за границы.</exception>
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index));
            return _items[_count - 1 - index];
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var stack = new SmartStack<int>();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        Console.WriteLine($"Count: {stack.Count}, Capacity: {stack.Capacity}");
        Console.WriteLine($"Peek: {stack.Peek()}");
        Console.WriteLine($"Pop: {stack.Pop()}");
        Console.WriteLine($"stack[0] (вершина): {stack[0]}");

        Console.WriteLine("Обход:");
        foreach (var item in stack)
            Console.WriteLine(item);

        Console.WriteLine($"Contains(2): {stack.Contains(2)}");
        Console.WriteLine($"Contains(5): {stack.Contains(5)}");

        stack.PushRange(new[] { 10, 20 });
        Console.WriteLine($"После PushRange Count: {stack.Count}");

        try { new SmartStack<int>().Pop(); }
        catch (InvalidOperationException ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
    }
}