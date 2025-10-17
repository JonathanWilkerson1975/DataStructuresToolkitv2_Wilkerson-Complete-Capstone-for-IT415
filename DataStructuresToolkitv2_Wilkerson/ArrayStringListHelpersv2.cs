//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DataStructuresToolkitv2_Wilkerson
//{
//    internal class ArrayStringListHelpersv2
//    {
//    }
//}
using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructuresToolkitv2_Wilkerson
{
    public class ArrayStringListHelpersv2
    {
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

        public string ConcatenateNamesNaive(string[] names)
        {
            string result = "";
            foreach (string name in names)
            {
                result += name + " ";
            }
            return result.Trim();
        }

        public string ConcatenateNamesBuilder(string[] names)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string name in names)
            {
                sb.Append(name).Append(" ");
            }
            return sb.ToString().Trim();
        }

        public void InsertIntoList(List<int> list, int index, int value)
        {
            if (index < 0 || index > list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            list.Insert(index, value);
        }
    }
}