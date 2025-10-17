using NUnit.Framework;
using System.Collections.Generic;

namespace DataStructuresToolkitv2.Tests
{
    [TestFixture]
    public class ArrayStringListHelpers_Testsv2
    {
        [Test]
        public void Test1_CreateObject()
        {
            var helpers = new DataStructuresToolkitv2_Wilkerson.ArrayStringListHelpersv2();
            Assert.IsNotNull(helpers);
        }

        [Test]
        public void Test2_InsertIntoArray()
        {
            var helpers = new DataStructuresToolkitv2_Wilkerson.ArrayStringListHelpersv2();
            int[] original = { 1, 2, 3 };
            var result = helpers.InsertIntoArray(original, 1, 99);
            Assert.IsNotNull(result);
        }

        [Test]
        public void Test3_DeleteFromArray()
        {
            var helpers = new DataStructuresToolkitv2_Wilkerson.ArrayStringListHelpersv2();
            int[] original = { 1, 2, 3 };
            var result = helpers.DeleteFromArray(original, 1);
            Assert.IsNotNull(result);
        }

        [Test]
        public void Test4_ConcatenateNames()
        {
            var helpers = new DataStructuresToolkitv2_Wilkerson.ArrayStringListHelpersv2();
            string[] names = { "John", "Jane" };
            var result = helpers.ConcatenateNamesBuilder(names);
            Assert.IsNotNull(result);
        }
    }
}