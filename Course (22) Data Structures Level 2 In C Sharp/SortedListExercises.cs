using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class SortedListExercises
    {
        #region SortedList<TKey, TValue> and LINQ

        // Problem 1: Add, update, remove, and inspect sorted key-value entries
        // Given HTTP status codes and descriptions to insert:
        // 404 -> "Not Found", 200 -> "OK", 500 -> "Server Error", 201 -> "Created",
        // update code 404 to "Resource Not Found", remove code 500,
        // print all entries in their stored key order,
        // and print the item count along with the key and value at index 1.
        public static void SortedListBasicOperationsProblemOne()
        {
            SortedList<int, string> statusCodes = new SortedList<int, string>()
            {
                { 404, "Not Found"},
                { 200, "OK"},
                { 500, "Server Error"},
                { 201, "Created"}
            };

            statusCodes[404] = "Resource Not Found";
            statusCodes.Remove(500);

            Console.WriteLine("All Keys With Value :-");
            foreach (var kvp in statusCodes)
                Console.WriteLine($"Code : {kvp.Key}, Status : {kvp.Value}");

            Console.WriteLine($"Total Collection Items Count : {statusCodes.Count}");

            int index = 1;
            Console.WriteLine($"Key at index {index}: {statusCodes.Keys[index]}," +
                $" Value at index {index}: {statusCodes.Values[index]}");
        }

        // Problem 2: Filter and project sorted entries using LINQ
        // Given product IDs mapped to unit prices:
        // 105 -> 45.0, 101 -> 120.0, 109 -> 15.0, 103 -> 80.0, 107 -> 250.0,
        // filter entries whose price is at least 50.0,
        // project them into readable lines showing ID and price,
        // and print the resulting items in ascending key order.
        public static void SortedListLinqFilterProjectProblemTwo()
        {
            SortedList<int, decimal> products = new SortedList<int, decimal>()
            {
                { 105, 45.0m},
                { 101, 120.0m},
                { 109, 15.0m},
                { 103, 80.0m},
                { 107, 250.0m},
            };

            var projectedLines = products
                .Where(p => p.Value >= 50.0m)
                .Select(p => $"ID : {p.Key}, Price : {p.Value}");

            Console.WriteLine($"*************** Products Over Or Equals 50 ***************");
            foreach (var line in projectedLines)
                Console.WriteLine(line);
        }

        // Problem 3: Group SortedList entries by a derived attribute using LINQ
        // Given employee IDs mapped to department names:
        // 204 -> "Engineering", 201 -> "HR", 208 -> "Engineering",
        // 202 -> "Finance", 206 -> "HR", 209 -> "Engineering",
        // group the entries by department name,
        // print each department with its member count,
        // and print the employee IDs belonging to that department.
        public static void SortedListLinqGroupingProblemThree()
        {
            SortedList<int, string> emplyees = new SortedList<int, string>()
            {
                { 204, "Engineering"},
                { 201, "HR"},
                { 208, "Engineering"},
                { 202, "Finance"},
                { 206, "HR"},
                { 209, "Engineering"}
            };

            var empsGBDepts = emplyees.GroupBy(e => e.Value);

            foreach (var kvp in empsGBDepts)
            {
                Console.WriteLine($"Department Name : {kvp.Key}, Count : {kvp.Count()}");
                foreach (var emp in kvp)
                    Console.WriteLine($"  - ({emp.Key}, {emp.Value})");
            }
        }

        // Problem 4: Perform complex object queries and aggregation over SortedList
        // Given order IDs mapped to order records containing CustomerName, Category, and TotalAmount:
        // 3003 -> ("Ali", "Electronics", 450.0),
        // 3001 -> ("Sara", "Books", 90.0),
        // 3005 -> ("Ali", "Books", 120.0),
        // 3002 -> ("Omar", "Electronics", 800.0),
        // 3004 -> ("Sara", "Electronics", 300.0),
        // find all "Electronics" orders with total amount above 300.0 ordered by order ID descending,
        // compute total spending per customer across all orders,
        // and print both results clearly.
        public static void SortedListComplexObjectLinqProblemFour()
        {
            SortedList<int, (string Name, string Category, decimal TotalAmount)> ordersKVP 
                = new SortedList<int, (string Name, string Category, decimal TotalAmount)>()
            {
                { 3003, ("Ali", "Electronics", 450.0m) },
                { 3001, ("Sara", "Books", 90.0m) },
                { 3005, ("Ali", "Books", 120.0m) },
                { 3002, ("Omar", "Electronics", 800.0m) },
                { 3004, ("Sara", "Electronics", 300.0m) }
            };

            var filteredOrders = ordersKVP
                .Where(o => o.Value.TotalAmount > 300.0m && o.Value.Category == "Electronics")
                .OrderByDescending(o => o.Key);

            var totalOrdersAmountPerName = ordersKVP.GroupBy(o => o.Value.Name).Select(e => 
                new { Name = e.Key, TotalOrdersAmount = e.Sum(ed => ed.Value.TotalAmount) });

            Console.WriteLine("Electronics Orders Above 300.0 (Order ID Desc):");
            foreach (var order in filteredOrders)
                Console.WriteLine($"Order #{order.Key} - {order.Value.Name} - {order.Value.TotalAmount}");

            Console.WriteLine("\nCustomer With Total Orders Amount:");
            foreach (var customer in totalOrdersAmountPerName)
                Console.WriteLine($"{customer.Name} - {customer.TotalOrdersAmount}");
        }
        #endregion
    }
}
