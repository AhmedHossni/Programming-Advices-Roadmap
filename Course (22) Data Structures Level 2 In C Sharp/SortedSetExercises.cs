using System;
using System.Collections.Generic;
using System.Linq;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class SortedSetExercises
    {
        #region SortedSet<T> Operations, LINQ, and Set Comparisons

        // Problem 1: Add, deduplicate, remove, and inspect sorted elements
        // Given incoming priority levels:
        // 3, 1, 5, 1, 2, 4, 3,
        // insert all levels into a sorted set, remove level 2,
        // print all remaining levels in their natural ascending order,
        // and print the total item count along with the smallest and largest levels.
        public static void SortedSetBasicAndRangeInspectionProblemOne()
        {
            SortedSet<int> priorityLevels = new SortedSet<int>() { 3, 1, 5, 1, 2, 4, 3 };
            int[] itemPriorityLevels = { 3, 1, 5, 1, 2, 4, 3 };

            Console.WriteLine("All Items Levels");
            itemPriorityLevels.ToList().ForEach(i => Console.Write($"{i} "));       

            Console.WriteLine("\n\nLevel 2 Removed : " + (priorityLevels.Remove(2) ? "Yes" : "No") );

            Console.WriteLine("\nPriority Levels :-");
            foreach( int level in priorityLevels)
                Console.WriteLine($"  - Level {level}");

            Console.WriteLine("\nLevels With Items Count:-");
            foreach (var levelGroup in itemPriorityLevels.Where(l => l != 2).GroupBy(l => l).OrderBy(l => l.Key))
                Console.WriteLine($"  - Level : {levelGroup.Key} , Count : {levelGroup.Count()}");

            Console.WriteLine($"\nTotal Unique Items : {priorityLevels.Count}, Min : {priorityLevels.Min}, Max : {priorityLevels.Max}");
        }

        // Problem 2: Filter and transform SortedSet items using LINQ
        // Given a sorted set of service port numbers:
        // 8080, 443, 22, 5432, 80, 6379, 3000,
        // filter ports above 1000,
        // project them into formatted labels showing the port number and its service tier,
        // and print the resulting labels.
        public static void SortedSetLinqFilterAndProjectionProblemTwo()
        {
            SortedSet<int> servicePortNumbers = new SortedSet<int>() { 8080, 443, 22, 5432, 80, 6379, 3000 };

            var portsAbove1000 = servicePortNumbers.Where(s => s > 1000)
                .Select(port => $"Port {port} - Service Tier: Non-Privileged").ToList();

            portsAbove1000.ForEach(s => Console.WriteLine(s));
        }

        // Problem 3: Perform union, intersection, and difference across two SortedSets
        // Given two sorted sets of active feature tags:
        // groupA: "auth", "billing", "search", "audit"
        // groupB: "search", "audit", "notifications", "exports"
        // compute and print the combined unique tags,
        // the tags common to both groups,
        // and the tags present in groupA but not in groupB.
        public static void SortedSetCoreSetOperationsProblemThree()
        {
            var groupA = new SortedSet<string>() { "auth", "billing", "search", "audit" };
            var groupB = new SortedSet<string>() { "search", "audit", "notifications", "exports" };

            Console.WriteLine("List Of Combined Unique Tags");
            groupA.Union(groupB).ToList().ForEach(f => Console.WriteLine(f));

            Console.WriteLine("\nList Of Tags Common To Both Groups");
            groupA.Intersect(groupB).ToList().ForEach(f => Console.WriteLine(f));

            Console.WriteLine("\nList Of Tags In groupA But Not In groupB");
            groupA.Except(groupB).ToList().ForEach(f => Console.WriteLine(f));
        }

        // Problem 4: Evaluate equality, subset, and superset relationships between SortedSets
        // Given three sorted sets of permissions:
        // basePermissions: "read", "list"
        // editorPermissions: "read", "list", "write", "update"
        // expectedEditorPermissions: "write", "read", "update", "list"
        // check whether basePermissions is contained within editorPermissions,
        // check whether editorPermissions covers basePermissions,
        // and check whether editorPermissions matches expectedEditorPermissions exactly.
        public static void SortedSetSetRelationshipsProblemFour()
        {
            var basePermissions = new SortedSet<string>() { "read", "list" };
            var editorPermissions = new SortedSet<string>() { "read", "list", "write", "update" };
            var expectedEditorPermissions = new SortedSet<string>() { "write", "read", "update", "list" };

            var result = basePermissions.IsSubsetOf(editorPermissions) ? "Yes" : "No";
            Console.WriteLine($"basePermissions is contained within editorPermissions : {result}");

            result = editorPermissions.IsSupersetOf(basePermissions) ? "Yes" : "No";
            Console.WriteLine($"\nIs editorPermissions covers basePermissions : {result}");

            result = editorPermissions.SetEquals(expectedEditorPermissions) ? "Yes" : "No";
            Console.WriteLine($"\nIs editorPermissions matches expectedEditorPermissions exactly : {result}");
            
        }

        #endregion
    }
}
