using System;
using System.Collections.Generic;

namespace Task12
{
    public class MyVector<T>
    {
        private T[] elementData;
        private int elementCount;
        private int capacityIncrement;
        public MyVector(int initialCapacity, int capacityIncrement)
        {
            this.elementData = new T[initialCapacity];
            this.elementCount = 0;
            this.capacityIncrement = capacityIncrement;
        }
        public MyVector(int initialCapacity) : this(initialCapacity, 0) { }
        public MyVector() : this(10, 0) { }
        public MyVector(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            this.elementData = new T[a.Length];
            Array.Copy(a, elementData, a.Length);
            this.elementCount = a.Length;
            this.capacityIncrement = 0;
        }
        public void Add(T e)
        {
            EnsureCapacity(elementCount + 1);
            elementData[elementCount++] = e;
        }

        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            EnsureCapacity(elementCount + a.Length);
            foreach (var item in a)
            {
                elementData[elementCount++] = item;
            }
        }

        public void Clear()
        {
            for (int i = 0; i < elementCount; i++)
            {
                elementData[i] = default(T);
            }
            elementCount = 0;
        }
        public bool Contains(object o)
        {
            if (o is T item)
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (EqualityComparer<T>.Default.Equals(elementData[i], item))
                        return true;
                }
            }
            return false;
        }
        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                if (!Contains(item))
                    return false;
            }
            return true;
        }
        public bool IsEmpty() => elementCount == 0;
        public bool Remove(object o)
        {
            if (o is T item)
            {
                int index = IndexOf(item);
                if (index >= 0)
                {
                    Remove(index);
                    return true;
                }
            }
            return false;
        }

        public void RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            foreach (var item in a)
            {
                Remove(item);
            }
        }
        public void RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            var retained = new List<T>();
            for (int i = 0; i < elementCount; i++)
            {
                if (Array.IndexOf(a, elementData[i]) >= 0)
                {
                    retained.Add(elementData[i]);
                }
            }
            Clear();
            foreach (var item in retained)
            {
                Add(item);
            }
        }
        public int Size() => elementCount;
        public T[] ToArray()
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        public T[] ToArray(T[] a)
        {
            if (a == null)
                return ToArray();

            if (a.Length < elementCount)
            {
                a = new T[elementCount];
            }

            Array.Copy(elementData, a, elementCount);
            if (a.Length > elementCount)
            {
                a[elementCount] = default(T);
            }
            return a;
        }
        public void Add(int index, T e)
        {
            if (index < 0 || index > elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            EnsureCapacity(elementCount + 1);
            Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
            elementData[index] = e;
            elementCount++;
        }
        public void AddAll(int index, T[] a)
        {
            if (index < 0 || index > elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (a == null)
                throw new ArgumentNullException(nameof(a));

            EnsureCapacity(elementCount + a.Length);
            Array.Copy(elementData, index, elementData, index + a.Length, elementCount - index);
            Array.Copy(a, 0, elementData, index, a.Length);
            elementCount += a.Length;
        }
        public T Get(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            return elementData[index];
        }

        public int IndexOf(object o)
        {
            if (o is T item)
            {
                for (int i = 0; i < elementCount; i++)
                {
                    if (EqualityComparer<T>.Default.Equals(elementData[i], item))
                        return i;
                }
            }
            return -1;
        }
        public int LastIndexOf(object o)
        {
            if (o is T item)
            {
                for (int i = elementCount - 1; i >= 0; i--)
                {
                    if (EqualityComparer<T>.Default.Equals(elementData[i], item))
                        return i;
                }
            }
            return -1;
        }
        public T Remove(int index)
        {
            if (index < 0 || index >= elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            T oldValue = elementData[index];
            int numMoved = elementCount - index - 1;
            if (numMoved > 0)
            {
                Array.Copy(elementData, index + 1, elementData, index, numMoved);
            }
            elementData[--elementCount] = default(T);
            return oldValue;
        }
        public T Set(int index, T e)
        {
            if (index < 0 || index >= elementCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            T oldValue = elementData[index];
            elementData[index] = e;
            return oldValue;
        }
        public MyVector<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > elementCount || fromIndex > toIndex)
                throw new ArgumentOutOfRangeException("Некорректный диапазон индексов");

            int length = toIndex - fromIndex;
            T[] subArray = new T[length];
            Array.Copy(elementData, fromIndex, subArray, 0, length);
            return new MyVector<T>(subArray);
        }

        public T FirstElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");

            return elementData[0];
        }
        public T LastElement()
        {
            if (elementCount == 0)
                throw new InvalidOperationException("Вектор пуст");

            return elementData[elementCount - 1];
        }
        public void RemoveElementAt(int pos)
        {
            Remove(pos);
        }
        public void RemoveRange(int begin, int end)
        {
            if (begin < 0 || end > elementCount || begin > end)
                throw new ArgumentOutOfRangeException("Некорректный диапазон");

            int rangeLength = end - begin;
            if (rangeLength > 0)
            {
                Array.Copy(elementData, end, elementData, begin, elementCount - end);
                int newElementCount = elementCount - rangeLength;
                Array.Clear(elementData, newElementCount, rangeLength);
                elementCount = newElementCount;
            }
        }
        private void EnsureCapacity(int minCapacity)
        {
            if (minCapacity > elementData.Length)
            {
                int newCapacity;
                if (capacityIncrement > 0)
                {
                    newCapacity = elementData.Length + capacityIncrement;
                }
                else
                {
                    newCapacity = elementData.Length * 2;
                }

                if (newCapacity < minCapacity)
                {
                    newCapacity = minCapacity;
                }

                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, elementCount);
                elementData = newArray;
            }
        }
        public int Capacity => elementData.Length;
        public override string ToString()
        {
            if (elementCount == 0)
                return "[]";

            string result = "[";
            for (int i = 0; i < elementCount; i++)
            {
                result += elementData[i];
                if (i < elementCount - 1)
                    result += ", ";
            }
            result += "]";
            return result;
        }
    }
    public class MyStack<T> : MyVector<T>
    {
        public MyStack() : base() { }

        public MyStack(int initialCapacity) : base(initialCapacity) { }

        public MyStack(int initialCapacity, int capacityIncrement)
            : base(initialCapacity, capacityIncrement) { }

        public MyStack(T[] a) : base(a) { }

        public void Push(T item)
        {
            Add(item);
        }
        public T Pop()
        {
            if (Empty())
                throw new InvalidOperationException("Стек пуст.");
            return Remove(Size() - 1);
        }
        public T Peek()
        {
            if (Empty())
                throw new InvalidOperationException("Стек пуст.");
            return Get(Size() - 1);
        }
        public bool Empty()
        {
            return IsEmpty();
        }
        public int Search(T item)
        {
            int depth = 1;
            for (int i = Size() - 1; i >= 0; i--)
            {
                T currentItem = Get(i);

                if (EqualityComparer<T>.Default.Equals(currentItem, item))
                    return depth;

                depth++;
            }

            return -1;
        }
        public override string ToString()
        {
            if (Empty())
                return "Стек [пуст]";

            string result = "Стек [";
            for (int i = 0; i < Size(); i++)
            {
                result += Get(i);
                if (i < Size() - 1)
                    result += ", ";
            }
            result += "]";
            return result;
        }
    }
     
    class Program
    {
        static void Main(string[] args)
        {         
            MyStack<int> stack1 = new MyStack<int>();
            stack1.Push(1);
            stack1.Push(2);
            stack1.Push(3);
            Console.WriteLine(stack1);
            stack1.Pop();
            Console.WriteLine(stack1);
            stack1.Push(6);
            stack1.Push(7);
            stack1.Peek();
            Console.WriteLine(stack1);
           
            MyStack<int> stack2 = new MyStack<int>();
            stack2.Push(1);
            stack2.Push(2);
            stack2.Push(3);
            stack2.Push(4);
            Console.WriteLine(stack2);
            Console.WriteLine($"Search(4): {stack2.Search(4)}");
        }
    }
}