using System;
using System.Collections.Generic;
using System.Linq;


namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class SortedDictionaryExercises
    {
        #region SortedDictionary<TKey, TValue> and LINQ

        // Problem 1: Insert, update, remove, and traverse sorted key-value entries
        // Given application configuration keys and values to insert:
        // "CacheTtlSeconds" -> 300, "MaxRetries" -> 3, "ApiVersion" -> 2, "TimeoutSeconds" -> 15,
        // update "MaxRetries" to 5, remove "ApiVersion",
        // print all remaining entries in their sorted key order,
        // and print the total number of entries.
        public static void SortedDictionaryBasicOperationsProblemOne()
        {
            SortedDictionary<string, int> ConfigrationNameAndValue = new SortedDictionary<string, int>()
            {
                {"CacheTtlSeconds" , 300  },
                {"MaxRetries" , 3  },
                {"ApiVersion" , 2  },
                {"TimeoutSeconds" , 15  }
            };

            ConfigrationNameAndValue["MaxRetries"] = 5;
            ConfigrationNameAndValue.Remove("ApiVersion");

            foreach (var kvp in ConfigrationNameAndValue)
                Console.WriteLine($"Key : {kvp.Key}, Value : {kvp.Value}");

            Console.WriteLine("***************************************");
            Console.WriteLine($"Items Total Count : {ConfigrationNameAndValue.Count}");

        }

        // Problem 2: Safe lookup, conditional insertion, and key/value inspection
        // Given a sorted dictionary of room numbers mapped to capacity:
        // 102 -> 30, 101 -> 50, 105 -> 20, 103 -> 40,
        // safely look up room 103 and room 199 without throwing on missing keys,
        // add room 104 with capacity 35 only if it does not already exist,
        // and print all sorted keys and values clearly.
        public static void SortedDictionarySafeLookupAndAddProblemTwo()
        {
            SortedDictionary<int, int> roomAndCapacity = new SortedDictionary<int, int>()
            {
                { 102 , 30  },
                { 101 , 50  },
                { 105 , 20  },
                { 103 , 40  }
            };

            int roomNumberToSearchFor = 103;

            if (roomAndCapacity.TryGetValue(roomNumberToSearchFor, out int capacity))
                Console.WriteLine($"Room Number {roomNumberToSearchFor} , Capacity : {capacity}");
            else
                Console.WriteLine($"Room {roomNumberToSearchFor} Not Exists");

            Console.WriteLine("*********************************************************************************");

            roomNumberToSearchFor = 199;
            if(roomAndCapacity.TryGetValue(roomNumberToSearchFor, out capacity))
                Console.WriteLine($"Room Number {roomNumberToSearchFor} , Capacity : {roomAndCapacity[roomNumberToSearchFor]}");
            else
                Console.WriteLine($"Room {roomNumberToSearchFor} Not Exists");

            Console.WriteLine("*********************************************************************************");

            if (!roomAndCapacity.ContainsKey(104))
                roomAndCapacity.Add(104, 35);

            foreach (var kvp in roomAndCapacity)
                Console.WriteLine($"Room Number : {kvp.Key}, Capacity : {kvp.Value}");
        }

        // Problem 3: Filter, order, and project entries using LINQ
        // Given server node IDs mapped to active connection counts:
        // "node-04" -> 120, "node-01" -> 340, "node-03" -> 85, "node-02" -> 210, "node-05" -> 410,
        // select nodes whose active connection count is at least 200,
        // order those selected nodes by connection count from highest to lowest,
        // and print each node ID with its connection count.
        public static void SortedDictionaryLinqFilterAndSortProblemThree()
        {
            SortedDictionary<string, int> nodeIDAndConnectionCount = new SortedDictionary<string, int>()
            {
                { "node-04" , 120  },
                { "node-01" , 340  },
                { "node-03" , 85  },
                { "node-02" , 210  },
                { "node-05" , 410  }
            };

            var nodesWithConnectionCountAtLeast200 = nodeIDAndConnectionCount
                .Where(n => n.Value >= 200)
                .OrderByDescending(n => n.Value);

            foreach (var node in nodesWithConnectionCountAtLeast200)
                Console.WriteLine($"Node Name : {node.Key}, Connection Count : {node.Value}");
        }

        // Problem 4: Group and aggregate SortedDictionary entries with LINQ
        // Given ticket IDs mapped to (Priority, Assignee) tuples:
        // 501 -> ("High", "Ahmed"),
        // 502 -> ("Low", "Sara"),
        // 503 -> ("High", "Sara"),
        // 504 -> ("Medium", "Ahmed"),
        // 505 -> ("High", "Omar"),
        // 506 -> ("Medium", "Sara"),
        // group tickets by priority level,
        // print each priority with its ticket count and ticket IDs,
        // and print the total number of tickets assigned to each person across all priorities.
        public static void SortedDictionaryLinqGroupingAndSummaryProblemFour()
        {
            SortedDictionary<int, (string Priority, string Assignee)> nodeIDAndConnectionCount 
                = new SortedDictionary<int, (string Priority, string Assignee)>()
            {
                {501 , ("High", "Ahmed")},
                {502 , ("Low", "Sara")},
                {503 , ("High", "Sara")},
                {504 , ("Medium", "Ahmed")},
                {505 , ("High", "Omar")},
                {506 , ("Medium", "Sara")},
            };

            var ticketsGroupsByPriorityLevel = nodeIDAndConnectionCount.GroupBy(n => n.Value.Priority);

            foreach (var ticketGroup in ticketsGroupsByPriorityLevel)
            {
                Console.WriteLine($"Tickets Priority : {ticketGroup.Key}, Count : {ticketGroup.Count()}");
                foreach (var ticket in ticketGroup)
                {
                    Console.WriteLine($"  - ID :{ticket.Key}");
                }
            }

            var personWithTicketsCount = nodeIDAndConnectionCount
                .GroupBy(t => t.Value.Assignee)
                .Select(tgroup => 
                new 
                { 
                    PersonName = tgroup.Key,
                    TicketsCount = tgroup.Count()
                });

            Console.WriteLine("****************************************");
            foreach (var person in personWithTicketsCount)
                Console.WriteLine($"Person Name : {person.PersonName}, Tickets Count : {person.TicketsCount}");

        }

        #endregion

    }
}
