using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructuresToolkitv2_Wilkerson
{
    public class ArrayStringListHelpersv2
    {
        /// <summary>
        /// Inserts a value into an array at specified index
        /// </summary>
        public int[] InsertIntoArray(int[] arr, int index, int value)
        {
            if (index < 0 || index > arr.Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            int[] newArray = new int[arr.Length + 1];

            for (int i = 0; i < index; i++)
                newArray[i] = arr[i];

            newArray[index] = value;

            for (int i = index; i < arr.Length; i++)
                newArray[i + 1] = arr[i];

            return newArray;
        }

        /// <summary>
        /// Deletes an element from array at specified index
        /// </summary>
        public int[] DeleteFromArray(int[] arr, int index)
        {
            if (index < 0 || index >= arr.Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            int[] newArray = new int[arr.Length - 1];

            for (int i = 0; i < index; i++)
                newArray[i] = arr[i];

            for (int i = index + 1; i < arr.Length; i++)
                newArray[i - 1] = arr[i];

            return newArray;
        }

        /// <summary>
        /// Concatenates names using naive string concatenation
        /// </summary>
        public string ConcatenateNamesNaive(string[] names)
        {
            string result = "";
            foreach (string name in names)
            {
                result += name + " ";
            }
            return result.Trim();
        }

        /// <summary>
        /// Concatenates names using StringBuilder
        /// </summary>
        public string ConcatenateNamesBuilder(string[] names)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string name in names)
            {
                sb.Append(name).Append(" ");
            }
            return sb.ToString().Trim();
        }

        /// <summary>
        /// Inserts a value into a list at specified index
        /// </summary>
        public void InsertIntoList(List<int> list, int index, int value)
        {
            if (index < 0 || index > list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            list.Insert(index, value);
        }
    }
}