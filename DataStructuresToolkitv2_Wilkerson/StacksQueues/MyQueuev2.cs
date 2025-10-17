//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DataStructuresToolkitv2_Wilkerson.StacksQueues
//{
//    internal class MyQueuev2
//    {
//    }
//}
using System;

namespace DataStructuresToolkitv2_Wilkerson.StacksQueues
{
    /// <summary>
    /// Custom queue implementation using circular array with doubling strategy
    /// </summary>
    /// <typeparam name="T">Type of elements in the queue</typeparam>
    public class MyQueuev2<T>
    {
        private T[] _items;
        private int _head;
        private int _tail;
        private int _count;
        private const int DefaultCapacity = 4;

        /// <summary>
        /// Initializes a new instance of the queue
        /// </summary>
        public MyQueuev2()
        {
            _items = new T[DefaultCapacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        /// <summary>
        /// Gets the number of elements in the queue
        /// </summary>
        public int Count => _count;

        /// <summary>
        /// Adds an item to the end of the queue
        /// </summary>
        /// <param name="item">The item to add to the queue</param>
        /// <remarks>Time Complexity: Amortized O(1) - Double capacity when full</remarks>
        public void Enqueue(T item)
        {
            if (_count == _items.Length)
            {
                Resize(_items.Length * 2);
            }

            _items[_tail] = item;
            _tail = (_tail + 1) % _items.Length;
            _count++;
        }

        /// <summary>
        /// Removes and returns the item at the beginning of the queue
        /// </summary>
        /// <returns>The item removed from the beginning of the queue</returns>
        /// <exception cref="InvalidOperationException">Thrown when queue is empty</exception>
        /// <remarks>Time Complexity: Amortized O(1)</remarks>
        public T Dequeue()
        {
            if (_count == 0)
                throw new InvalidOperationException("Queue is empty");

            T item = _items[_head];
            _items[_head] = default(T); // Clear reference for garbage collection
            _head = (_head + 1) % _items.Length;
            _count--;
            return item;
        }

        /// <summary>
        /// Returns the item at the beginning of the queue without removing it
        /// </summary>
        /// <returns>The item at the beginning of the queue</returns>
        /// <exception cref="InvalidOperationException">Thrown when queue is empty</exception>
        /// <remarks>Time Complexity: O(1)</remarks>
        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Queue is empty");

            return _items[_head];
        }

        /// <summary>
        /// Removes all items from the queue
        /// </summary>
        public void Clear()
        {
            if (_head < _tail)
            {
                Array.Clear(_items, _head, _count);
            }
            else
            {
                Array.Clear(_items, _head, _items.Length - _head);
                Array.Clear(_items, 0, _tail);
            }

            _head = 0;
            _tail = 0;
            _count = 0;
        }

        /// <summary>
        /// Resizes the internal array to the specified capacity
        /// </summary>
        /// <param name="newCapacity">The new capacity for the internal array</param>
        private void Resize(int newCapacity)
        {
            T[] newArray = new T[newCapacity];

            if (_count > 0)
            {
                if (_head < _tail)
                {
                    Array.Copy(_items, _head, newArray, 0, _count);
                }
                else
                {
                    Array.Copy(_items, _head, newArray, 0, _items.Length - _head);
                    Array.Copy(_items, 0, newArray, _items.Length - _head, _tail);
                }
            }

            _items = newArray;
            _head = 0;
            _tail = _count;
        }
    }
}