//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DataStructuresToolkitv2_Wilkerson.StacksQueues
//{
//    internal class MyStackv2
//    {
//    }
//}
using System;

namespace DataStructuresToolkitv2_Wilkerson.StacksQueues
{
    /// <summary>
    /// Custom stack implementation using array backing with doubling strategy
    /// </summary>
    /// <typeparam name="T">Type of elements in the stack</typeparam>
    public class MyStackv2<T>
    {
        private T[] _items;
        private int _count;
        private const int DefaultCapacity = 4;

        /// <summary>
        /// Initializes a new instance of the stack
        /// </summary>
        public MyStackv2()
        {
            _items = new T[DefaultCapacity];
            _count = 0;
        }

        /// <summary>
        /// Gets the number of elements in the stack
        /// </summary>
        public int Count => _count;

        /// <summary>
        /// Adds an item to the top of the stack
        /// </summary>
        /// <param name="item">The item to push onto the stack</param>
        /// <remarks>Time Complexity: Amortized O(1) - Double capacity when full</remarks>
        public void Push(T item)
        {
            if (_count == _items.Length)
            {
                // Double the capacity when full
                Array.Resize(ref _items, _items.Length * 2);
            }

            _items[_count] = item;
            _count++;
        }

        /// <summary>
        /// Removes and returns the item at the top of the stack
        /// </summary>
        /// <returns>The item removed from the top of the stack</returns>
        /// <exception cref="InvalidOperationException">Thrown when stack is empty</exception>
        /// <remarks>Time Complexity: O(1)</remarks>
        public T Pop()
        {
            if (_count == 0)
                throw new InvalidOperationException("Stack is empty");

            _count--;
            T item = _items[_count];
            _items[_count] = default(T); // Clear reference for garbage collection
            return item;
        }

        /// <summary>
        /// Returns the item at the top of the stack without removing it
        /// </summary>
        /// <returns>The item at the top of the stack</returns>
        /// <exception cref="InvalidOperationException">Thrown when stack is empty</exception>
        /// <remarks>Time Complexity: O(1)</remarks>
        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Stack is empty");

            return _items[_count - 1];
        }

        /// <summary>
        /// Removes all items from the stack
        /// </summary>
        public void Clear()
        {
            Array.Clear(_items, 0, _count);
            _count = 0;
        }
    }
}