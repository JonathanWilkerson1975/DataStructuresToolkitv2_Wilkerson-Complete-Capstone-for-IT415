using System;
using System.Text;

namespace DataStructuresToolkitv2_Wilkerson
{
    /// <summary>
    /// Provides methods to demonstrate different time complexities
    /// </summary>
    public class ComplexityTesterv2
    {
        /// <summary>
        /// Demonstrates constant time complexity O(1)
        /// </summary>
        /// <param name="n">Input size parameter</param>
        /// <returns>Fixed result string regardless of input size</returns>
        /// <remarks>Time Complexity: O(1) - Single operation regardless of input size</remarks>
        public string RunConstantScenario(int n)
        {
            return "Constant result - complexity O(1)";
        }

        /// <summary>
        /// Demonstrates linear time complexity O(n)
        /// </summary>
        /// <param name="n">Input size parameter</param>
        /// <returns>String with numbers from 0 to n-1</returns>
        /// <remarks>Time Complexity: O(n) - Loop executes n times</remarks>
        public string RunLinearScenario(int n)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < n; i++)
            {
                result.Append(i).Append(" ");
            }
            return result.ToString();
        }

        /// <summary>
        /// Demonstrates quadratic time complexity O(n²)
        /// </summary>
        /// <param name="n">Input size parameter</param>
        /// <returns>String with matrix indices</returns>
        /// <remarks>Time Complexity: O(n²) - Nested loops both dependent on n</remarks>
        public string RunQuadraticScenario(int n)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    result.Append($"[{i},{j}] ");
                }
            }
            return result.ToString();
        }
    }
}