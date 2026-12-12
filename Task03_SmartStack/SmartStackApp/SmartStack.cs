using System.Collections;

namespace SmartStackApp;

/// <summary>
/// Стек с дополнительными возможностями, реализованный на обычном массиве.
/// Обход выполняется от вершины к основанию.
/// </summary>
/// <typeparam name="T">Тип элементов стека.</typeparam>
public sealed class SmartStack<T> : IEnumerable<T>
{
    private const int DefaultCapacity = 4;

    private T[] _items;
    private int _count;

    /// <summary>
    /// Создаёт пустой стек ёмкостью 4 элемента.
    /// </summary>
    public SmartStack()
        : this(DefaultCapacity)
    {
    }

    /// <summary>
    /// Создаёт пустой стек с заданной начальной ёмкостью.
    /// </summary>
    /// <param name="capacity">Начальная ёмкость; не может быть отрицательной.</param>
    /// <exception cref="ArgumentOutOfRangeException">Ёмкость отрицательна.</exception>
    public SmartStack(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(capacity),
                capacity,
                "Ёмкость стека не может быть отрицательной.");
        }

        _items = new T[capacity];
    }

    /// <summary>
    /// Создаёт стек из коллекции. Последний элемент коллекции становится вершиной стека.
    /// </summary>
    /// <param name="collection">Исходная коллекция.</param>
    /// <exception cref="ArgumentNullException">Коллекция равна <see langword="null"/>.</exception>
    public SmartStack(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        if (collection is ICollection<T> sizedCollection)
        {
            _items = new T[sizedCollection.Count];
            sizedCollection.CopyTo(_items, 0);
            _count = sizedCollection.Count;
            return;
        }

        _items = new T[DefaultCapacity];
        foreach (T item in collection)
        {
            EnsureCapacity(_count + 1);
            _items[_count++] = item;
        }
    }

    /// <summary>Количество элементов в стеке.</summary>
    public int Count => _count;

    /// <summary>Ёмкость стека — длина внутреннего массива.</summary>
    public int Capacity => _items.Length;

    /// <summary>
    /// Возвращает элемент по глубине: 0 — вершина, <see cref="Count"/> - 1 — основание.
    /// </summary>
    /// <param name="depth">Глубина элемента.</param>
    /// <returns>Элемент стека.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Глубина вне диапазона стека.</exception>
    public T this[int depth]
    {
        get
        {
            if (depth < 0 || depth >= _count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(depth),
                    depth,
                    _count == 0
                        ? "Стек пуст."
                        : $"Глубина должна быть в диапазоне от 0 до {_count - 1}.");
            }

            return _items[_count - 1 - depth];
        }
    }

    /// <summary>
    /// Добавляет элемент на вершину стека. При нехватке места ёмкость удваивается.
    /// </summary>
    /// <param name="item">Добавляемый элемент.</param>
    public void Push(T item)
    {
        EnsureCapacity(_count + 1);
        _items[_count++] = item;
    }

    /// <summary>
    /// Добавляет элементы коллекции на вершину стека.
    /// Последний элемент коллекции становится вершиной.
    /// </summary>
    /// <param name="collection">Добавляемые элементы.</param>
    /// <exception cref="ArgumentNullException">Коллекция равна <see langword="null"/>.</exception>
    public void PushRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        if (ReferenceEquals(collection, this))
        {
            collection = this.ToArray();
        }

        if (collection is ICollection<T> sizedCollection)
        {
            EnsureCapacity(_count + sizedCollection.Count);
            sizedCollection.CopyTo(_items, _count);
            _count += sizedCollection.Count;
            return;
        }

        foreach (T item in collection)
        {
            Push(item);
        }
    }

    /// <summary>
    /// Удаляет и возвращает элемент с вершины стека.
    /// Ёмкость массива при этом не уменьшается.
    /// </summary>
    /// <returns>Элемент с вершины стека.</returns>
    /// <exception cref="InvalidOperationException">Стек пуст.</exception>
    public T Pop()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        T item = _items[--_count];
        _items[_count] = default!;
        return item;
    }

    /// <summary>
    /// Возвращает элемент с вершины стека без удаления.
    /// </summary>
    /// <returns>Элемент с вершины стека.</returns>
    /// <exception cref="InvalidOperationException">Стек пуст.</exception>
    public T Peek()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        return _items[_count - 1];
    }

    /// <summary>
    /// Проверяет наличие элемента в стеке.
    /// </summary>
    /// <param name="item">Искомый элемент.</param>
    /// <returns><see langword="true"/>, если элемент найден.</returns>
    public bool Contains(T item)
    {
        for (int index = _count - 1; index >= 0; index--)
        {
            if (EqualityComparer<T>.Default.Equals(_items[index], item))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Возвращает перечислитель, обходящий стек от вершины к основанию.
    /// </summary>
    /// <returns>Перечислитель элементов стека.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        for (int index = _count - 1; index >= 0; index--)
        {
            yield return _items[index];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void EnsureCapacity(int requiredCapacity)
    {
        if (requiredCapacity <= _items.Length)
        {
            return;
        }

        int newCapacity = _items.Length == 0 ? DefaultCapacity : _items.Length * 2;
        if (newCapacity < requiredCapacity)
        {
            newCapacity = requiredCapacity;
        }

        Array.Resize(ref _items, newCapacity);
    }
}
