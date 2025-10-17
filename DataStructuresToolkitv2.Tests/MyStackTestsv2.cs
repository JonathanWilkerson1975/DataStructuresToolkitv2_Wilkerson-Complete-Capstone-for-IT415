//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DataStructuresToolkitv2.Tests
//{
//    internal class MyStackTestsv2
//    {
//    }
//}
using NUnit.Framework;
using DataStructuresToolkitv2_Wilkerson.StacksQueues;

namespace DataStructuresToolkitv2.Tests
{
    [TestFixture]
    public class MyStackTestsv2
    {
        private MyStackv2<string> _stack;

        [SetUp]
        public void Setup()
        {
            _stack = new MyStackv2<string>();
        }

        [Test]
        public void TestPush_IncreasesCount()
        {
            // Arrange & Act
            _stack.Push("first");
            _stack.Push("second");

            // Assert
            Assert.That(_stack.Count, Is.EqualTo(2));
        }

        [Test]
        public void TestPop_ReturnsLastPushed_DecreasesCount()
        {
            // Arrange
            _stack.Push("first");
            _stack.Push("second");

            // Act
            string result = _stack.Pop();

            // Assert
            Assert.That(result, Is.EqualTo("second"));
            Assert.That(_stack.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestPeek_ReturnsLastPushed_DoesNotRemove()
        {
            // Arrange
            _stack.Push("first");
            _stack.Push("second");

            // Act
            string result = _stack.Peek();

            // Assert
            Assert.That(result, Is.EqualTo("second"));
            Assert.That(_stack.Count, Is.EqualTo(2)); // Count unchanged
        }

        [Test]
        public void TestPop_EmptyStack_ThrowsException()
        {
            // Arrange - empty stack

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _stack.Pop());
        }

        [Test]
        public void TestPeek_EmptyStack_ThrowsException()
        {
            // Arrange - empty stack

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _stack.Peek());
        }

        [Test]
        public void TestPush_Pop_MaintainsLIFO()
        {
            // Arrange
            _stack.Push("task1");
            _stack.Push("task2");
            _stack.Push("task3");

            // Act & Assert - LIFO order
            Assert.That(_stack.Pop(), Is.EqualTo("task3"));
            Assert.That(_stack.Pop(), Is.EqualTo("task2"));
            Assert.That(_stack.Pop(), Is.EqualTo("task1"));
        }

        [Test]
        public void TestStack_Growth_ResizesCorrectly()
        {
            // Arrange & Act - Push more than default capacity (4)
            for (int i = 0; i < 10; i++)
            {
                _stack.Push($"item{i}");
            }

            // Assert
            Assert.That(_stack.Count, Is.EqualTo(10));

            // Verify we can pop all items in LIFO order
            for (int i = 9; i >= 0; i--)
            {
                Assert.That(_stack.Pop(), Is.EqualTo($"item{i}"));
            }
        }
    }
}