//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DataStructuresToolkitv2.Tests
//{
//    internal class MyQueueTestsv2
//    {
//    }
//}
using NUnit.Framework;
using DataStructuresToolkitv2_Wilkerson.StacksQueues;

namespace DataStructuresToolkitv2.Tests
{
    [TestFixture]
    public class MyQueueTestsv2
    {
        private MyQueuev2<string> _queue;

        [SetUp]
        public void Setup()
        {
            _queue = new MyQueuev2<string>();
        }

        [Test]
        public void TestEnqueue_IncreasesCount()
        {
            // Arrange & Act
            _queue.Enqueue("first");
            _queue.Enqueue("second");

            // Assert
            Assert.That(_queue.Count, Is.EqualTo(2));
        }

        [Test]
        public void TestDequeue_ReturnsFirstEnqueued_DecreasesCount()
        {
            // Arrange
            _queue.Enqueue("first");
            _queue.Enqueue("second");

            // Act
            string result = _queue.Dequeue();

            // Assert
            Assert.That(result, Is.EqualTo("first"));
            Assert.That(_queue.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestPeek_ReturnsFirstEnqueued_DoesNotRemove()
        {
            // Arrange
            _queue.Enqueue("first");
            _queue.Enqueue("second");

            // Act
            string result = _queue.Peek();

            // Assert
            Assert.That(result, Is.EqualTo("first"));
            Assert.That(_queue.Count, Is.EqualTo(2)); // Count unchanged
        }

        [Test]
        public void TestDequeue_EmptyQueue_ThrowsException()
        {
            // Arrange - empty queue

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _queue.Dequeue());
        }

        [Test]
        public void TestPeek_EmptyQueue_ThrowsException()
        {
            // Arrange - empty queue

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _queue.Peek());
        }

        [Test]
        public void TestEnqueue_Dequeue_MaintainsFIFO()
        {
            // Arrange
            _queue.Enqueue("job1");
            _queue.Enqueue("job2");
            _queue.Enqueue("job3");

            // Act & Assert - FIFO order
            Assert.That(_queue.Dequeue(), Is.EqualTo("job1"));
            Assert.That(_queue.Dequeue(), Is.EqualTo("job2"));
            Assert.That(_queue.Dequeue(), Is.EqualTo("job3"));
        }

        [Test]
        public void TestQueue_CircularBehavior_WrapsAround()
        {
            // Arrange - Fill and partially empty to force wrap-around
            for (int i = 0; i < 3; i++)
            {
                _queue.Enqueue($"item{i}");
            }

            // Remove 2 items, leaving 1
            _queue.Dequeue();
            _queue.Dequeue();

            // Add more to force wrap-around
            for (int i = 3; i < 6; i++)
            {
                _queue.Enqueue($"item{i}");
            }

            // Assert - Should maintain FIFO order despite wrap-around
            Assert.That(_queue.Dequeue(), Is.EqualTo("item2"));
            Assert.That(_queue.Dequeue(), Is.EqualTo("item3"));
            Assert.That(_queue.Dequeue(), Is.EqualTo("item4"));
            Assert.That(_queue.Dequeue(), Is.EqualTo("item5"));
        }

        [Test]
        public void TestQueue_Growth_ResizesCorrectly()
        {
            // Arrange & Act - Enqueue more than default capacity (4)
            for (int i = 0; i < 10; i++)
            {
                _queue.Enqueue($"item{i}");
            }

            // Assert
            Assert.That(_queue.Count, Is.EqualTo(10));

            // Verify we can dequeue all items in FIFO order
            for (int i = 0; i < 10; i++)
            {
                Assert.That(_queue.Dequeue(), Is.EqualTo($"item{i}"));
            }
        }
    }
}
