using System;
using System.Collections.Generic;
using System.Linq;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    static class ListExercises
    {
        #region List Basics (Add, Count, Indexing & Updating)

        // Level 1: Direct Basics
        public static void ExerciseOne()
        {
            // Level 1: Direct Basics
            // Exercise 1: Create a list and print its count
            // Create a List<int> named scores, add 4 scores (80, 90, 75, 95) using Add,
            // then print the number of elements using Count.

            List<int> scores = new List<int>();

            scores.Add(80);
            scores.Add(90);
            scores.Add(75);
            scores.Add(95);

            Console.WriteLine(scores.Count);
        }

        public static void ExerciseTwo()
        {
            // Exercise 2: Read first and last element
            // Create a List<int> containing the numbers 10, 20, 30, 40, 50, then
            // print the first and last element relying on index or Count.

            List<int> ints = new List<int> { 10, 20, 30, 40, 50 };

            Console.WriteLine($"First Item : {ints[0]}, Last Item : {ints[ints.Count - 1]}");
        }

        // Level 2: Modification and Calculation

        public static void ExerciseThree()
        {
            // Exercise 3: Modify an element and sum values
            // Create a List<int> with [5, 10, 15, 20].
            // Change the value of the third element to 100, then print the sum of the first and third elements after modification.

            List<int> ints = new List<int> { 5, 10, 15, 20 };

            ints[2] = 100;
            Console.WriteLine($"{ints[0]} + {ints[2]} = {ints[0] + ints[2]}");
        }

        public static void ExerciseFour()
        {
            // Exercise 4: Add after modification and update count
            // Start with a list containing [2, 4, 6]. Modify the second element to become 14,
            // then add the number 8 at the end of the list, and then print Count and the last element.

            List<int> ints = new List<int> { 2, 4, 6 };

            ints[1] = 14;
            ints.Add(8);
            Console.WriteLine($"Count Of List: {ints.Count}, Last Item : {ints[ints.Count - 1]}");
        }

        // Level 3: Algorithmic Thinking and Loops
        public static void ExerciseFive()
        {
            // Exercise 5: Print elements using a for loop instead of manual repetition
            // In the original code, each index was printed line by line. Rewrite the printing part
            // using a for loop relying on numbers.
            // Count to print each element with its index number (e.g., Item 0: 1).

            List<int> ints = new List<int> { 2, 4, 6 };

            for (int i = 0; i < ints.Count; i++)
                Console.WriteLine($"Item {i}: {ints[i]}");
        }

        public static void ExerciseSix()
        {
            // Exercise 6: Double the value of each element inside the list
            // Create a List<int> containing [3, 6, 9, 12]. Use
            // a for loop to modify each element so it becomes double its original value (* 2),
            // then print the entire list after modification.

            List<int> ints = new List<int> { 3, 6, 9, 12 };

            for (int i = 0; i < ints.Count; i++)
                ints[i] = ints[i] * 2;

            for (int i = 0; i < ints.Count; i++)
                Console.WriteLine($"Item {i}: {ints[i]}");
        }

        // Level 4: Integrated Practical Challenge
        public static void ExerciseSeven()
        {
            // Exercise 7: Manage a small list of grades
            // Write a Console program that starts with an empty list List<int> grades = new List<int>();,
            // adds 5 grades, prints their count, changes the lowest grade or a specific grade by its index to 100,
            // then prints the average of the grades using Count.

            List<int> grades = new List<int>();

            Random random = new Random();
            for (int i = 0; i < 5; i++)
                grades.Add(random.Next(0, 100));

            int minValueInList = grades.Min();
            int indexOfMinValue = grades.IndexOf(minValueInList);

            // or for one loop only
            //minValueInList = grades[0];
            //indexOfMinValue = 0;
            //for (int i = 1; i < grades.Count; i++)
            //{
            //    if(minValueInList > grades[i])
            //    {
            //        minValueInList = grades[i];
            //        indexOfMinValue = i;
            //    }
            //}

            grades[indexOfMinValue] = 100;

            Console.WriteLine($"Grades Count : {grades.Count}, " +
                $"AVG Of Grades : {(double)grades.Sum() / grades.Count}");

            for (int i = 0; i < grades.Count; i++)
                Console.WriteLine($"Item {i}: {grades[i]}");
        }

        #endregion

        #region Inserting Elements into a List (Add, Insert & InsertRange)

            // Level 1: Direct Insertion
            public static void InsertExerciseOne()
            {
                // Exercise 1: Add at the end and insert at the beginning
                // Start with the list: List<int> numbers = new List<int> { 10, 20, 30, 40 };
                // Add 50 at the end using Add, then insert 5 at the beginning using Insert,
                // and print the list using string.Join(", ", numbers).

                List<int> numbers = new List<int> { 10, 20, 30, 40 };
                numbers.Add(50);
                numbers.Insert(0, 5);

                Console.WriteLine(string.Join(", ", numbers));
            }

            public static void InsertExerciseTwo()
            {
                // Exercise 2: Insert in the middle of the list
                // Start with the list: List<int> numbers = new List<int> { 1, 2, 4, 5 };
                // Insert the number 3 at index 2 using Insert so the list becomes sorted from 1 to 5,
                // then print the elements and their Count.

                List<int> numbers = new List<int> { 1, 2, 4, 5 };

                numbers.Insert(2, 3);

                Console.WriteLine($"List Count : {numbers.Count}");
                Console.WriteLine($"List Elements : " + string.Join(", ", numbers));
            }

            // Level 2: Inserting a Range of Elements (InsertRange)
            public static void InsertExerciseThree()
            {
                // Exercise 3: Insert a range of elements at a specific index
                // Start with the list: List<int> numbers = new List<int> { 100, 200, 300, 400 };
                // Use InsertRange to insert the list { 150, 175 } starting at index 1,
                // then print the final list.

                List<int> numbers = new List<int> { 100, 200, 300, 400 };

                numbers.InsertRange(1, new List<int> { 150, 175 });
                Console.WriteLine($"List Elements : " + string.Join(", ", numbers));
            }

            public static void InsertExerciseFour()
            {
                // Exercise 4: Insert a range of elements at the end of the list using Count
                // Start with the list: List<int> numbers = new List<int> { 2, 4, 6 };
                // Use InsertRange to insert { 8, 10 } at the end of the list relying on numbers.Count as the starting index,
                // then print the list.

                List<int> numbers = new List<int> { 2, 4, 6 };
                numbers.InsertRange(numbers.Count, new List<int> { 8, 10 });

                Console.WriteLine($"List Elements : " + string.Join(", ", numbers));
            }

            // Level 3: Order of Operations and Index Shifting
            public static void InsertExerciseFive()
            {
                // Exercise 5: Sequential insertions affected by index shifting
                // Start with the list: List<int> numbers = new List<int> { 10, 20, 30 };
                // 1. Insert 5 at index 0.
                // 2. Insert 25 at index 3.
                // 3. Add 35 at the end.
                // Print the list after each step to track how element positions and indexes change.

                List<int> numbers = new List<int> { 10, 20, 30 };
                Console.WriteLine($"List Elements (First): " + string.Join(", ", numbers));

                numbers.Insert(0, 5);
                Console.WriteLine($"List Elements (After Insert 5 At 0): " + string.Join(", ", numbers));
            
                numbers.Insert(3, 25);
                Console.WriteLine($"List Elements (After Insert 25 At 3): " + string.Join(", ", numbers));

                numbers.Add(35);
                Console.WriteLine($"List Elements (After Add 35): " + string.Join(", ", numbers));
            }

            public static void InsertExerciseSix()
            {
                // Exercise 6: Merge two lists at a specific position
                // Create two lists:
                // - mainList containing { 1, 2, 7, 8 }
                // - subList containing { 3, 4, 5, 6 }
                // Insert subList inside mainList at index 2 using InsertRange,
                // then print mainList and verify the value of the element at index 4.

                List<int> mainList = new List<int> { 1, 2, 7, 8 };
                List<int> subList = new List<int> { 3, 4, 5, 6 };
                mainList.InsertRange(2, subList);

                Console.WriteLine($"mainList Elements: " + string.Join(", ", mainList));
                Console.WriteLine($"Item 4 : {mainList[4]}");
            }

            // Level 4: Integrated Practical Challenge
            public static void InsertExerciseSeven()
            {
                // Exercise 7: Build a number list step by step
                // Write a method that starts with an empty list: List<int> numbers = new List<int>();
                // then performs the following operations in order:
                // 1. Add the numbers 10, 20, and 30 at the end.
                // 2. Insert 0 at the beginning of the list.
                // 3. Insert { 15, 18 } right after the number 10
                // (pay attention to the current index of 10 after inserting 0 at the beginning).
                // 4. Print the final Count of elements and all elements separated by ", ".

                List<int> numbers = new List<int>();
                numbers.Add(10);
                numbers.Add(20);
                numbers.Add(30);

                numbers.Insert(0, 0);
                numbers.InsertRange(2, new int[2] { 15, 18 });

                Console.WriteLine($"List Count: {numbers.Count}");
                Console.WriteLine($"List Elements: " + string.Join(", ", numbers));
            }

        #endregion

        #region Removing Items from a List (Remove, RemoveAt, RemoveAll & Clear)

        // Level 1: Direct Removal by Value and Index
        public static void RemoveExerciseOne()
        {
            // Exercise 1: Remove first occurrence by value
            // Start with the list: List<int> numbers = new List<int> { 10, 20, 30, 20, 40 };
            // Use Remove(20) to remove the first occurrence of 20,
            // then print the list and the number of elements (Count).

            List<int> numbers = new List<int> { 10, 20, 30, 20, 40 };
            
            numbers.Remove(20);
            Console.WriteLine($"List Elements: " + string.Join(", ", numbers));
        }

        public static void RemoveExerciseTwo()
        {
            // Exercise 2: Remove at a specific index
            // Start with the list: List<int> numbers = new List<int> { 5, 10, 15, 20, 25 };
            // Remove the third element (index 2) using RemoveAt,
            // then print the list and the element that is now at index 2.

            List<int> numbers = new List<int> { 5, 10, 15, 20, 25 };

            numbers.RemoveAt(2);
            Console.WriteLine($"List Elements: " + string.Join(", ", numbers));
            Console.WriteLine($"Element At Index 2 : " + numbers[2]);
        }

        // Level 2: Conditional Removal and Clearing the List
        public static void RemoveExerciseThree()
        {
            // Exercise 3: Remove elements matching a condition
            // Start with the list: List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            // Use RemoveAll to remove all numbers greater than 5 (n > 5),
            // then print the remaining list.

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            numbers.RemoveAll(n => n > 5);

            Console.WriteLine($"List Elements: " + string.Join(", ", numbers));

        }

        public static void RemoveExerciseFour()
        {
            // Exercise 4: Clear the list and verify Count
            // Start with the list: List<int> numbers = new List<int> { 100, 200, 300 };
            // Print Count before clearing, then call numbers.Clear(),
            // and print Count after clearing.

            List<int> numbers = new List<int> { 100, 200, 300 };

            Console.WriteLine($"List Count: " + numbers.Count);

            numbers.Clear();

            Console.WriteLine($"List Count (Ater Clear): " + numbers.Count);
        }

        // Level 3: Order of Operations and Index Shifting
        public static void RemoveExerciseFive()
        {
            // Exercise 5: Sequential removals and their effect on indexes
            // Start with the list: List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };
            // 1. Remove the first element using RemoveAt(0).
            // 2. Remove the value 40 using Remove(40).
            // 3. Remove the last element relying on numbers.Count - 1 with RemoveAt.
            // Print the list after each step to track how indexes shift.

            List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };

            numbers.RemoveAt(0);
            Console.WriteLine($"List (after remove 0): " + string.Join(", ", numbers));
            numbers.Remove(40);
            Console.WriteLine($"List (after remove 40): " + string.Join(", ", numbers));
            numbers.RemoveAt(numbers.Count - 1);
            Console.WriteLine($"List : (after remove last item)" + string.Join(", ", numbers));
        }

        public static void RemoveExerciseSix()
        {
            // Exercise 6: Combine RemoveAll with RemoveAt
            // Start with the list: List<int> numbers = new List<int> { 12, 7, 18, 5, 24, 9, 30 };
            // Remove all odd numbers using RemoveAll(n => n % 2 != 0),
            // then remove the element at index 1 using RemoveAt(1),
            // and print the final list.

            List<int> numbers = new List<int> { 12, 7, 18, 5, 24, 9, 30 };
            numbers.RemoveAll(n => n % 2 != 0);
            numbers.RemoveAt(1);

            Console.WriteLine($"List :" + string.Join(", ", numbers));
        }

        // Level 4: Integrated Practical Challenge
        public static void RemoveExerciseSeven()
        {
            // Exercise 7: Clean up and update a list of grades
            // Write a method that starts with: List<int> grades = new List<int> { 45, 88, 30, 92, 50, 76, 95 };
            // then performs the following steps in order:
            // 1. Remove all failing grades less than 50 (g < 50) using RemoveAll.
            // 2. Remove the first element in the list after cleanup using RemoveAt(0).
            // 3. Print the remaining grades Count and all grades separated by ", ".
            // 4. Test calling grades.Clear() at the end and verify that Count becomes 0.

            List<int> grades = new List<int> { 45, 88, 30, 92, 50, 76, 95 };

            grades.RemoveAll(g => g < 50);
            grades.RemoveAt(0);

            Console.WriteLine($"Grades Count:" + grades.Count);
            Console.WriteLine($"Grades List :" + string.Join(", ", grades));
            grades.Clear();
            Console.WriteLine($"Grades Count (after clear):" + grades.Count);
        }

        #endregion

        #region Looping Through a List (for, foreach & List.ForEach)

        // Exercise 1: Print elements with their indexes using a for loop
        // Start with the list: List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };
        // Use a for loop to print each element along with its index (e.g., Index 0: 10),
        // and also print the total count using numbers.Count.
        public static void LoopExerciseOne()
        {
            List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };

            Console.WriteLine($"List Count : {numbers.Count}");
            Console.WriteLine($"***** List Elements *****");

            for (int i = 0; i < numbers.Count; i++)
                Console.WriteLine($"Index {i}: {numbers[i]}");
        }

        // Exercise 2: Calculate sum and print elements using a foreach loop
        // Start with the list: List<int> numbers = new List<int> { 5, 15, 25, 35 };
        // Use a foreach loop to print each number and accumulate their sum,
        // then print the final sum after the loop.
        public static void LoopExerciseTwo()
        {
            List<int> numbers = new List<int> { 5, 15, 25, 35 };

            Console.WriteLine($"***** List Elements *****");
            int index = 0;
            int sum = 0;
            foreach (int num in numbers)
            {
                Console.WriteLine($"Index {index++}: {num}");
                sum += num;
            }

            Console.WriteLine($"List Sum : {sum}");
        }

        // Exercise 3: Print formatted items using List.ForEach
        // Start with the list: List<int> numbers = new List<int> { 2, 4, 6, 8 };
        // Use numbers.ForEach with a lambda expression to print each number doubled (n * 2)
        // on a single line or separate lines.
        public static void LoopExerciseThree()
        {
            List<int> numbers = new List<int> { 2, 4, 6, 8 };

            numbers.ForEach(n => Console.WriteLine($"{n} * 2 = {n * 2}"));
        }

        // Exercise 4: Compare looping approaches on a grades list
        // Start with the list: List<int> grades = new List<int> { 70, 85, 90, 60, 95 };
        // 1. Use a foreach loop to print all grades.
        // 2. Use a for loop to update any grade less than 75 by adding 5 bonus points (grades[i] += 5).
        // 3. Use grades.ForEach to print the updated grades.
        public static void LoopExerciseFour()
        {
            List<int> grades = new List<int> { 70, 85, 90, 60, 95 };

            Console.WriteLine($"***** List Elements By Foreach *****");
            int index = 0;
            foreach (int grade in grades)
                Console.WriteLine($"Index {index++}: {grade}");

            for(int i = 0;i < grades.Count;i++)
            {
                grades[i] = grades[i] < 75 ? grades[i] + 5 : grades[i];
            }

            index = 0;
            Console.WriteLine($"\n***** List Elements By ForEach Method after this " +
                $"(grades[i] = grades[i] < 75 ? grades[i] + 5 : grades[i]) *****");
            grades.ForEach(g => Console.WriteLine($"Index {index++}: {g}"));
        }

        #endregion

        #region Aggregating Data Using LINQ (Sum, Average, Min, Max & Count)

        // Problem 1: Basic Sum and Average
        // Start with: List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };
        // Print the Sum and Average using LINQ.
        public static void AggregateProblemOne()
        {
            List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };

            Console.WriteLine($"Sum : {numbers.Sum()}, Average : {numbers.Average()}");
        }

        // Problem 2: Min, Max, and Count
        // Start with: List<int> temperatures = new List<int> { 18, 25, 12, 30, 22, 15 };
        // Print the Minimum, Maximum, and Count using LINQ.
        public static void AggregateProblemTwo()
        {
            List<int> temperatures = new List<int> { 18, 25, 12, 30, 22, 15 };

            Console.WriteLine($"Min : {temperatures.Min()}, Max : {temperatures.Max()}," +
                $"Count : {temperatures.Count()}");
        }

        // Problem 3: Conditional Count and Sum
        // Start with: List<int> scores = new List<int> { 45, 80, 90, 35, 70, 85 };
        // Print the count of passing scores (>= 50) using Count(s => s >= 50)
        // and the sum of all scores using Sum().
        public static void AggregateProblemThree()
        {
            List<int> scores = new List<int> { 45, 80, 90, 35, 70, 85 };

            Console.WriteLine($"Count of scores over 50 : {scores.Count(s => s >= 50)}," +
                $"Sum of all scores : {scores.Sum()}");

        }

        // Problem 4: Summary report on a single list
        // Start with: List<int> sales = new List<int> { 120, 340, 95, 410, 220 };
        // Print Count, Min, Max, Sum, and Average in a clean summary output.
        public static void AggregateProblemFour()
        {
            List<int> sales = new List<int> { 120, 340, 95, 410, 220 };

            Console.WriteLine($"Count : {sales.Count()}, Min : {sales.Min()}," +
                $" Max : {sales.Max()}, Sum : {sales.Sum()}, Average : {sales.Average()}");

        }
        #endregion

        #region Filtering Data Using LINQ (Where with Conditions & Index)

        // Problem 1: Filter even and odd numbers
        // Start with: List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        // Filter and print even numbers and odd numbers using Where.
        public static void FilterProblemOne()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.WriteLine($"Even Numbers In List : " +
                $"{string.Join(", ", numbers.Where(n => n % 2 == 0))}");
            Console.WriteLine($"Odd Numbers In List : " +
                $"{string.Join(", ", numbers.Where(n => n % 2 != 0))}");
        }

        // Problem 2: Filter with a range (compound condition)
        // Start with: List<int> scores = new List<int> { 40, 55, 72, 88, 95, 63, 100 };
        // Filter and print scores greater than or equal to 60 and less than or equal to 90,
        // then print how many matched using Count().
        public static void FilterProblemTwo()
        {
            List<int> scores = new List<int> { 40, 55, 72, 88, 95, 63, 100 };
            List<int> passedScores 
                = scores.Where(s => s >= 60 && s <= 90).ToList();

            Console.WriteLine($"Scores List : " +
                $"{string.Join(", ", passedScores)}" +
                $"\nCount of scores greater than or equal to 60 and less than or equal to 90 : " +
                $"{passedScores.Count}");

        }

        // Problem 3: Filter based on index position
        // Start with: List<int> items = new List<int> { 10, 20, 30, 40, 50, 60 };
        // Use Where((value, index) => ...) to filter elements at even indexes (index % 2 == 0)
        // and print them separated by ", ".
        public static void FilterProblemThree()
        {
            List<int> items = new List<int> { 10, 20, 30, 40, 50, 60 };

            Console.WriteLine($"Elements at even indexes : " +
                $"{string.Join(", ", items.Where((_, i) => i % 2 == 0))}");
        }

        // Problem 4: Combined filtering and aggregation
        // Start with: List<int> prices = new List<int> { 15, 50, 120, 8, 200, 45, 90 };
        // Filter prices greater than 50, print them, and print their sum.
        public static void FilterProblemFour()
        {
            List<int> prices = new List<int> { 15, 50, 120, 8, 200, 45, 90 };

            List<int> pricesGreaterThan50 = prices.Where(p => p > 50).ToList();
            Console.WriteLine($"Prices Greater Than 50 : " +
                $"{string.Join(", ", pricesGreaterThan50)}\n" +
                $"Sum Of Prices That Greater Than 50 : {pricesGreaterThan50.Sum()}");
        }

        #endregion

        #region Sorting Data Using List<T>.Sort() and LINQ (OrderBy / OrderByDescending / ThenBy)

        // Problem 1: Ascending and Descending sorting with List<T>.Sort() and Reverse()
        // Start with: List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };
        // Sort the list ascending using Sort() and print it,
        // then reverse it using Reverse() to get descending order and print it again.
        public static void SortProblemOne()
        {
            List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };

            // Write your code here
            numbers.Sort();
            Console.WriteLine($"{string.Join(", ", numbers)}");

            numbers.Reverse();
            Console.WriteLine($"{string.Join(", ", numbers)}");
        }

        // Problem 2: Non-destructive sorting with LINQ OrderBy and OrderByDescending
        // Start with: List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };
        // Use OrderBy and OrderByDescending without mutating the original list,
        // print both sorted sequences separated by ", ", and verify the original list stayed unchanged.
        public static void SortProblemTwo()
        {
            List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };

            // Write your code here
            Console.WriteLine($"{string.Join(", ", numbers.OrderBy(n => n))}");
            Console.WriteLine($"{string.Join(", ", numbers.OrderByDescending(n => n))}");
        }

        // Problem 3: Custom sorting by absolute value
        // Start with: List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };
        // Sort elements based on their absolute value (Math.Abs) ascending,
        // print the result separated by ", ", and check how -6 and 3 appear in the order.
        public static void SortProblemThree()
        {
            List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };

            // Write your code here

            Console.WriteLine($"{string.Join(", ", numbers.OrderBy(n => Math.Abs(n)))}");
        }

        // Problem 4: Filtering before sorting (Where + OrderByDescending)
        // Start with: List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };
        // Filter positive numbers greater than 10, sort them descending,
        // print them separated by ", ", and print their count.
        public static void SortProblemFour()
        {
            List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };

            // Write your code here
            Console.WriteLine(
                $"{string.Join(", ", numbers.Where(n => n > 10).OrderByDescending(n => Math.Abs(n)))}");

        }

        // Problem 5: Secondary sorting with ThenBy
        // Start with: List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };
        // Sort numbers first by their last digit (Math.Abs(n) % 10) ascending,
        // then by the number itself (n) ascending using ThenBy, and print the result.
        public static void SortProblemFive()
        {
            List<int> numbers = new List<int> { 44, 22, 55, 666, 9, -6, 345, 11, 3, 3 };

            // Write your code here
            Console.WriteLine(
                $"{string.Join(", ", numbers.OrderBy(n => Math.Abs(n) % 10).ThenBy(n => n))}");
        }

        #endregion

        #region Searching & Checking Elements (Contains, Exists, Find, FindAll & Any)

        // Problem 1: Check presence with Contains and Any
        // Start with: List<int> numbers = new List<int> { 44, 22, -55, 666, 9, -6, 345, 11, 3, 3 };
        // Check and print whether the list contains 11 using Contains,
        // and whether any number is greater than 500 using Any.
        public static void SearchProblemOne()
        {
            List<int> numbers = new List<int> { 44, 22, -55, 666, 9, -6, 345, 11, 3, 3 };

            Console.WriteLine($"Is List Contains 11 : {numbers.Contains( 11 )}");
            Console.WriteLine($"Any Number Greater Than 500 In The List : {numbers.Any( n => n > 500 )}");
        }

        // Problem 2: Conditional check with Exists and first match with Find
        // Start with: List<int> numbers = new List<int> { 44, 22, -55, 666, 9, -6, 345, 11, 3, 3 };
        // Check if any number is negative using Exists,
        // and find the first negative number using Find, then print both results.
        public static void SearchProblemTwo()
        {
            List<int> numbers = new List<int> { 44, 22, -55, 666, 9, -6, 345, 11, 3, 3 };
            Console.WriteLine($"Any Negative Number In The List : {numbers.Exists(n => n < 0)}");
            Console.WriteLine($"First Negative Number In The List : {numbers.Find(n => n < 0)}");
        }

        // Problem 3: Retrieve all matching elements with FindAll
        // Start with: List<int> numbers = new List<int> { 44, 22, -55, 666, 9, -6, 345, 11, 3, 3 };
        // Use FindAll to get all numbers greater than or equal to 100,
        // then print them separated by ", " and print their count.
        public static void SearchProblemThree()
        {
            List<int> numbers = new List<int> { 44, 22, -55, 666, 9, -6, 345, 11, 3, 3 };
            List<int> filteredNumbers = numbers.FindAll(n => n >= 100);

            Console.WriteLine("All Numbers Greater Than Or Equals 100 In The List :" +
                $"{string.Join(", ", filteredNumbers)}");
            
            Console.WriteLine("Count of Numbers That achive the condition :" +
                $"{filteredNumbers.Count}");
        }

        // Problem 4: Combined search and fallback default behavior
        // Start with: List<int> numbers = new List<int> { 44, 22, -55, 666, 9, -6, 345, 11, 3, 3 };
        // 1. Find the first number divisible by 11 using Find(n => n % 11 == 0) and print it.
        // 2. Try Find(n => n > 1000) and print the result (default(int) when not found).
        // 3. Verify with Any(n => n > 1000) and print the boolean result.
        public static void SearchProblemFour()
        {
            List<int> numbers = new List<int> { 44, 22, -55, 666, 9, -6, 345, 11, 3, 3 };
            Console.WriteLine($"Find First number divisible by 11 : {numbers.Find(n => n % 11 == 0)}");
            Console.WriteLine($"Find Number Greater Than 1000 In The List : {numbers.Find(n => n > 1000)}");
            Console.WriteLine($"Any Number Greater Than 1000 In The List : {numbers.Any(n => n > 1000)}");

        }

        #endregion

        #region List<Person> Querying, Updating & Removing


        // Problem 1: Find a person by name
        // Given a list of Person objects (Name and Age), find the person named "Karim"
        // and print their name and age if found.
        public static void PersonProblemOne()
        {
            if(Repo.GetPeople().Find(p => p.Name == "Karim") is Repo.Person searchedPerson)
                Console.WriteLine
                    ($"Name : {searchedPerson.Name}, Age : {searchedPerson.Age}");
        }

        // Problem 2: Update a matching person's age
        // Given a list of Person objects (Name and Age), locate the person named "Omar",
        // increase their age by 1 year, and print the updated details.
        public static void PersonProblemTwo()
        {
            if (Repo.GetPeople().Find(p => p.Name == "Omar") is Repo.Person searchedPerson)
                Console.WriteLine
                    ($"Name : {searchedPerson.Name}, Age : {++searchedPerson.Age}");
        }

        // Problem 3: Retrieve a group matching an age condition and check existence
        // Given a list of Person objects (Name and Age), retrieve all people whose age
        // is strictly above 30 and print their names and ages. Also check and print
        // whether anyone in the list has an age strictly above 45.
        public static void PersonProblemThree()
        {
            Console.WriteLine("***** List Of People With Age Over 30 *****");
            foreach (var person in Repo.GetPeople().Where(p => p.Age > 30))
            {
                Console.WriteLine
                    ($"Name : {person.Name}, Age : {person.Age}");
            }

            Console.WriteLine("***** List Of People With Age Over 45 *****");
            Console.WriteLine($"if there a person over 45 : " +
                $"{(Repo.GetPeople().Any(p => p.Age > 45) ? "Yes" : "No")}");  
        }

        // Problem 4: Remove items matching a condition and display remaining people
        // Given a list of Person objects (Name and Age), remove everyone whose age
        // is below 25, then print the remaining people and their count.
        public static void PersonProblemFour()
        {
            List<Repo.Person> peopleOver25 = Repo.GetPeople().Where(p => p.Age >= 25).ToList();

            Console.WriteLine("***** List Of People With Age Over 25 *****");
            foreach (var person in peopleOver25)
            {
                Console.WriteLine
                    ($"Name : {person.Name}, Age : {person.Age}");
            }

            Console.WriteLine("********************");
            Console.WriteLine($"Number Of People : {peopleOver25.Count}");
            Console.WriteLine("********************");
        }

        #endregion

        #region Comparing Exists and Any Across Collections

        // Problem 1: Check conditions on a List<int>
        // Given a list of integers: 12, 7, 25, 4, 19, 8,
        // check and print whether there is at least one value strictly above 20,
        // and whether there is at least one even value.
        public static void ExistsVsAnyProblemOne()
        {
            List<int> numbers = new List<int> { 12, 7, 25, 4, 19, 8 };

            Console.WriteLine($"if there is a number over 20 : " +
                $"{(numbers.Any(n => n > 20) ? "Yes" : "No")}");

            Console.WriteLine($"if there is an even number : " +
                $"{(numbers.Exists(n => n % 2 == 0) ? "Yes" : "No")}");

        }

        // Problem 2: Check conditions on an array
        // Given an array of integers: -4, 0, 9, 15, -2, 6,
        // check and print whether the array contains any negative value,
        // and whether any value is strictly above 100.
        public static void ExistsVsAnyProblemTwo()
        {
            int[] numbers = new int[] { -4, 0, 9, 15, -2, 6 };

            Console.WriteLine($"if there is a negative number : " +
                $"{(numbers.Any(n => n < 0) ? "Yes" : "No")}");

            Console.WriteLine($"if there is a number above 100 : " +
                $"{(numbers.Any(n => n > 100) ? "Yes" : "No")}");

        }

        // Problem 3: Check conditions on a List<Person>
        // Using Repo.GetPeople(), check and print whether there is anyone whose age
        // is strictly below 20, and whether anyone is named "Nadia".
        public static void ExistsVsAnyProblemThree()
        {
            Console.WriteLine($"if there is anyone whose age is strictly below 20 : " +
                $"{(Repo.GetPeople().Any(p => p.Age < 20) ? "Yes" : "No")}");

            Console.WriteLine($"if there is anyone named \"Nadia\" : " +
                $"{(Repo.GetPeople().Any(p => p.Name == "Nadia") ? "Yes" : "No")}");
        }

        #endregion
    }
}
