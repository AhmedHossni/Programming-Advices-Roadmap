using System;
using System.Collections;
using System.Linq;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class ArrayListExercises
    {
        #region ArrayList and LINQ

        // Problem 1: Add, access, remove, and inspect elements in an ArrayList
        // Given items to add: 10, "C#", 25, "SQL", 10, true,
        // remove the first occurrence of 10,
        // print all remaining items with their index,
        // and print the total item count.
        public static void ArrayListBasicOperationsProblemOne()
        {
            ArrayList elements = new ArrayList() { 10, "C#", 25, "SQL", 10, true };
            elements.Remove(10);

            for (int i = 0; i < elements.Count; i++)
                Console.WriteLine($"Index {i} ,Item Value : {elements[i]}");


            Console.WriteLine("\n****************************************************");
            Console.WriteLine($"Total Item Count : {elements.Count}");
        }

        // Problem 2: Filter mixed-type ArrayList elements by type and condition using LINQ
        // Given an ArrayList containing: 15, "LINQ", 42, 8, "Collections", 99, 3.5, "Generics",
        // extract only integer values greater than 20,
        // print them in order,
        // and print their count.
        public static void ArrayListLinqFilteringProblemTwo()
        {
            ArrayList elements = new ArrayList() { 15, "LINQ", 42, 8, "Collections", 99, 3.5, "Generics" };

            var intValuesInCollection= elements.OfType<int>().Where(n => n > 20);

            Console.WriteLine("******************** All Values ********************");
            intValuesInCollection.ToList().ForEach(i => Console.WriteLine(i));

            Console.WriteLine("\n****************************************************");
            Console.WriteLine("Collection Count : " + intValuesInCollection.Count());
        }

        // Problem 3: Apply aggregate functions over numeric elements in an ArrayList using LINQ
        // Given an ArrayList containing: 12, "skip", 28, 19, "note", 35, 6,
        // compute across the integer values:
        // sum, average, minimum, and maximum,
        // and print each aggregated value clearly.
        public static void ArrayListLinqAggregatesProblemThree()
        {
            ArrayList elements = new ArrayList() { 12, "skip", 28, 19, "note", 35, 6 };

            var sumOfIntValue = elements.OfType<int>().Sum();
            var avgOfIntValue = elements.OfType<int>().Average();
            var minIntValue = elements.OfType<int>().Min();
            var maxIntValue = elements.OfType<int>().Max();

            Console.WriteLine("******************** Int Collection Aggregated Value ********************");
            Console.WriteLine($"Sum : {sumOfIntValue}\nAverage : {avgOfIntValue}" +
                $"\nMin : {minIntValue}\nMax : {maxIntValue}");
        }

        // Problem 4: Count occurrences of a specific element in an ArrayList
        // Given an ArrayList containing: "read", "write", "read", "execute", "read", "write", "delete",
        // count how many times "read" appears,
        // count how many times "write" appears,
        // and print both counts clearly.
        public static void ArrayListCountOccurrencesProblemFour()
        {
            ArrayList elements = new ArrayList() { "read", "write", "read", "execute", "read", "write", "delete" };

            var countOfReadWord = elements.Cast<string>().Count(w => w == "read");
            var countOfWriteWord = elements.Cast<string>().Count(w => w == "write");

            Console.WriteLine($"Count Of Read Word : {countOfReadWord}\nCount Of Write Word : {countOfWriteWord}");
        }

        #endregion
    }
}
