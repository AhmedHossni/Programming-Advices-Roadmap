using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class JaggedArrayExercises
    {
        #region Jagged Arrays and LINQ

        // Problem 1: Create, populate, traverse, and inspect a jagged array
        // Given three rows of integers with different lengths:
        // Row 0: 10, 20, 30
        // Row 1: 5, 15
        // Row 2: 100, 200, 300, 400
        // print each row index with its elements and length,
        // and print the total number of elements across all rows.
        public static void JaggedArrayBasicOperationsProblemOne()
        {
            int[][] jaggedArray = new int[3][];
            jaggedArray[0] = new int[] { 10, 20, 30 };
            jaggedArray[1] = new int[] { 5, 15 };
            jaggedArray[2] = new int[] { 100, 200, 300, 400 };

            for (int row = 0; row < jaggedArray.Length; row++)
            {
                Console.WriteLine("**************************************************");
                Console.WriteLine($"Row {row} : {jaggedArray[row].Length} Item(s)");
                for (int col = 0; col < (jaggedArray[row]?.Length ?? 0); col++)
                {
                    Console.Write($"{jaggedArray[row][col]} ");
                }
                Console.WriteLine("\n**************************************************");
                Console.Write("\n\n");
            }

            Console.WriteLine("**************************************************");
            Console.WriteLine($"Total Items Count {jaggedArray.Sum(r => r.Length)}");

        }

        // Problem 2: Update rows, handle null or empty rows safely, and inspect lengths
        // Given a jagged array of 4 string rows:
        // Row 0: "alpha", "beta"
        // Row 1: null
        // Row 2: "gamma"
        // Row 3: empty array
        // assign new values to Row 1 ("delta", "epsilon"),
        // safely handle any null row without throwing an exception,
        // and print each row index, its length, and its items.
        public static void JaggedArrayNullAndRowUpdatesProblemTwo()
        {
            string[][] jaggedArray = new string[4][];
            jaggedArray[0] = new string[] { "alpha", "beta" };
            jaggedArray[1] = null;
            jaggedArray[2] = new string[] { "gamma" };
            jaggedArray[3] = new string[] { };

            jaggedArray[1] = new string[] { "delta", "epsilon" };

            for (int row = 0;row < jaggedArray.Length; row++)
            {
                Console.WriteLine("**************************************************");
                Console.WriteLine($"Row {row + 1} : {jaggedArray[row]?.Length ?? 0} Item(s)");
                for (int col = 0; col < jaggedArray[row]?.Length; col++)
                {
                    Console.Write($"{jaggedArray[row][col]} ");
                }
                Console.WriteLine("\n**************************************************");
                Console.Write("\n\n");
            }    
        }

        // Problem 3: Flatten and filter jagged array values using LINQ
        // Given a jagged array of daily response times in milliseconds across 3 services:
        // Service 0: 120, 450, 80
        // Service 1: 310, 95, 520, 150
        // Service 2: 200, 60
        // use LINQ to flatten all values, select values above 150,
        // order them from highest to lowest,
        // and print the resulting values and their count.
        public static void JaggedArrayLinqFlattenAndFilterProblemThree()
        {
            int[][] jaggedArray = new int[3][];
            jaggedArray[0] = new int[] { 120, 450, 80 };
            jaggedArray[1] = new int[] { 310, 95, 520, 150 };
            jaggedArray[2] = new int[] { 200, 60 };

            var flatteCollection = jaggedArray.SelectMany(x => x).Where(v => v > 150)
                .OrderByDescending(v => v).ToArray();

            Console.WriteLine("***** Collection Items *****");
            foreach (var value in flatteCollection)
                Console.WriteLine($"  {value}");

            Console.WriteLine("****************************");
            Console.WriteLine($"Count : {flatteCollection.Length}");

        }

        // Problem 4: Compute per-row and overall aggregates using LINQ
        // Given a jagged array of monthly sales figures across 3 branches:
        // Branch 0: 1200, 1500, 1800
        // Branch 1: 900, 1100
        // Branch 2: 2000, 1750, 2250, 1600
        // compute and print the total and average sales for each branch,
        // and print the overall total sales across all branches.
        public static void JaggedArrayLinqAggregatesProblemFour()
        {
            int[][] jaggedArray = new int[3][];
            jaggedArray[0] = new int[] { 1200, 1500, 1800 };
            jaggedArray[1] = new int[] { 900, 1100 };
            jaggedArray[2] = new int[] { 2000, 1750, 2250, 1600 };

            var branchDetails = jaggedArray.Select(r => new { Total = r.Sum(), Average = r.Average() });

            int branchNumber = 0;
            foreach (var row in branchDetails)
                Console.WriteLine($"Branch {branchNumber++} => Total : {row.Total}, Average : {row.Average}");

            Console.WriteLine("****************************************************");
            Console.WriteLine($"Overall Total Sales : {branchDetails.Sum(b => b.Total)}");
        }

        #endregion
    }
}
