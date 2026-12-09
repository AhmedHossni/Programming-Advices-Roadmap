using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class BitArrayExercises
    {
            #region BitArray and Bitwise Operations

            // Problem 1: Create, inspect, set, and toggle bits in a BitArray
            // Given an initial boolean array: true, false, true, true, false,
            // construct a BitArray from it,
            // toggle index 1 to true and index 2 to false,
            // print the bit at each index from 0 to Length - 1,
            // and print the total bit count.
            public static void BitArrayBasicOperationsProblemOne()
            {
                bool[] initialBits = { true, false, true, true, false };
                BitArray bitArray = new BitArray(initialBits);

                bitArray[1] = true;
                bitArray[2] = false;

                for (int i = 0; i < bitArray.Length; i++)
                    Console.WriteLine($"Index {i} : {bitArray[i]}");

                Console.WriteLine($"Total Bit Count : {bitArray.Length}");
            }

            // Problem 2: Set all bits, query active flags with LINQ, and count true bits
            // Given a BitArray of length 8 initialized to false,
            // set indices 0, 2, 4, and 6 to true,
            // use LINQ to find all indices whose bit value is true,
            // and print those active indices along with the total count of true bits.
            public static void BitArraySetAndLinqQueryProblemTwo()
            {
                BitArray bitArray = new BitArray(8);
                bitArray[0] = true;
                bitArray[2] = true;
                bitArray[4] = true;
                bitArray[6] = true;

                var allTrueBitsIndices = bitArray.Cast<bool>()
                    .Select((bit, index) => new { value = bit, Index = index})
                    .Where(obj => obj.value is true)
                    .Select(obj => obj.Index)
                    .ToArray();

                // OR More Optimized (But It Not Use LINQ Like Exercises)
                List<int> indices = new List<int>();
                for (int i = 0; i < bitArray.Length; i++)
                    if (bitArray[i] is true )
                        indices.Add(i);

                Console.WriteLine("********** All Indices With Values Equals True **********");
                foreach (var index in allTrueBitsIndices)
                    Console.WriteLine("  " + index);

                Console.WriteLine("*********************************************************");
                Console.WriteLine($"Count : {allTrueBitsIndices.Length}");
            }

            // Problem 3: Apply bitwise And, Or, and Xor between two equal-length BitArrays
            // Given two 4-bit arrays:
            // maskA: true, true, false, false
            // maskB: true, false, true, false
            // compute and print the resulting bits for bitwise conjunction, disjunction, and exclusive disjunction
            // without losing the original maskA and maskB values across operations.
            public static void BitArrayAndOrXorProblemThree()
            {
                BitArray maskA = new BitArray(4);
                maskA[0] = true;
                maskA[1] = true;
                maskA[2] = false;
                maskA[3] = false;

                BitArray maskB = new BitArray(4);
                maskB[0] = true;
                maskB[1] = false;
                maskB[2] = true;
                maskB[3] = false;

                Action<BitArray, string> PrintResult = (bitArray, operationName) =>
                {
                    StringBuilder printedResult = new StringBuilder();

                    foreach (bool bit in bitArray)
                        printedResult.Append(bit ? "1" : "0");

                    Console.WriteLine($"{operationName} Operation : " +
                    $"{printedResult}");
                };

                var result = ((BitArray)maskA.Clone()).And(maskB);
                PrintResult(result, "AND");

                result = ((BitArray)maskA.Clone()).Or(maskB);
                PrintResult(result, "OR");

                result = ((BitArray)maskA.Clone()).Xor(maskB);
                PrintResult(result, "XOR");
            }

            // Problem 4: Apply bitwise Not and SetAll across a BitArray
            // Given a BitArray of 5 bits: true, false, true, false, false,
            // invert all bits and print the result,
            // then set all bits to true and print the updated bits.
            public static void BitArrayNotAndSetAllProblemFour()
            {
                BitArray bitArray = new BitArray(5);
                bitArray[0] = true;
                bitArray[1] = false;
                bitArray[2] = true;
                bitArray[3] = false;
                bitArray[4] = false;

                bitArray.Not();

                StringBuilder printedResult = new StringBuilder();

                foreach (bool bit in bitArray)
                    printedResult.Append(bit ? "1" : "0");

                Console.WriteLine($"Result : " +
                $"{printedResult}");

                bitArray.SetAll(true);

                printedResult.Clear();

                foreach (bool bit in bitArray)
                    printedResult.Append(bit ? "1" : "0");

                Console.WriteLine($"Result : " +
                $"{printedResult}");

            }

            #endregion
    }
}
