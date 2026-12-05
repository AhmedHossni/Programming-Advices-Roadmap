using System;
using System.Collections.Generic;
using System.Linq;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class HashSetExercises
    {
        #region Working with HashSet<T>

        // Problem 1: Deduplicate incoming items and report duplicate attempts
        // Given a list of incoming tag names:
        // "csharp", "dotnet", "csharp", "linq", "collections", "dotnet", "csharp",
        // store unique tags while tracking how many times a duplicate entry was rejected,
        // then print all unique tags and the total number of rejected duplicates.
        public static void HashSetProblemOne()
        {
            string[] strings = { "csharp", "dotnet", "csharp", "linq", "collections", "dotnet", "csharp" };
            HashSet<string> uniqueItems = new HashSet<string>();

            foreach (string s in strings)
                uniqueItems.Add(s);

            Console.WriteLine("Unique items : (" + string.Join(", ", uniqueItems) + ")");
            Console.WriteLine($"Total items count : {strings.Length}");
            Console.WriteLine($"Unique items count : {uniqueItems.Count}");
            Console.WriteLine($"Doublicated items count in strings array : {strings.Length - uniqueItems.Count}");

        }

        // Problem 2: Filter allowed items and verify membership
        // Given a set of active role names:
        // "Admin", "Editor", "Viewer", "Auditor",
        // and a list of requested roles:
        // "Editor", "Guest", "Admin", "Support", "Auditor",
        // check each requested role against the active roles without exceptions,
        // print whether each role is allowed or denied, and print the count of allowed roles.
        public static void HashSetProblemTwo()
        {
            HashSet<string> requestedRoles = new HashSet<string> { "Editor", "Guest", "Admin", "Support", "Auditor" };
            HashSet<string> activeRoles = new HashSet<string> { "Admin", "Editor", "Viewer", "Auditor" };

            var requestedRolesWithActiveStatus = requestedRoles.Select(rr =>
            new 
            { 
                Value = rr,
                IsActiveRoles = activeRoles.Contains(rr)
            });

            foreach (var role in requestedRolesWithActiveStatus)
                Console.WriteLine($"{role.Value} : {(role.IsActiveRoles ? "Allowed" : "Denied")}");

            Console.WriteLine($"Allowed Requested Roles Count : " +
                $"{requestedRolesWithActiveStatus.Count(r => r.IsActiveRoles)}");
        }

        // Problem 3: Track first-seen order while skipping repeated entries
        // Given a sequence of visitor IDs:
        // 101, 105, 101, 108, 105, 110, 108, 112,
        // record each visitor only on their first appearance,
        // print the unique visitors in their order of first appearance,
        // and print the total number of unique visitors.
        public static void HashSetProblemThree()
        {
            int[] IDs = { 101, 105, 101, 108, 105, 110, 108, 112 };
            HashSet<int> UniqueOrderedIDs = new HashSet<int>();

            foreach (int id in IDs)
                UniqueOrderedIDs.Add(id);

            Console.WriteLine("Unique Visitors IDs : " + string.Join(", ", UniqueOrderedIDs));
            Console.WriteLine("Unique Visitors Count : " + UniqueOrderedIDs.Count );

        }

        // Problem 4: Compare two sets to find shared, unique, and missing items
        // Given two sets of skill names for two candidates:
        // candidateA: "C#", "SQL", "Git", "Docker", "LINQ"
        // candidateB: "SQL", "Git", "Redis", "Docker", "Kubernetes"
        // find and print skills present in both candidates,
        // skills present in candidateA but not in candidateB,
        // and skills present in candidateB but not in candidateA.
        public static void HashSetProblemFour()
        {
            HashSet<string> CandidateASkills = new HashSet<string>() { "C#", "SQL", "Git", "Docker", "LINQ" };
            HashSet<string> CandidateBSkills = new HashSet<string>() { "SQL", "Git", "Redis", "Docker", "Kubernetes" };

            Console.WriteLine($"Intersected Skills  : " +
                $"({string.Join(", ", CandidateASkills.Where(s => CandidateBSkills.Contains(s)))})");

            Console.WriteLine($"Unique Skills In Candidate A : " +
                $"({string.Join(", ", CandidateASkills.Where(s => !CandidateBSkills.Contains(s)))})");

            Console.WriteLine($"Unique Skills In Candidate B : " +
                $"({string.Join(", ", CandidateBSkills.Where(s => !CandidateASkills.Contains(s)))})");

            Console.WriteLine("\n******************** Another Method To Solve ********************\n");

            var sharedSkills = new HashSet<string>(CandidateASkills);
            sharedSkills.IntersectWith(CandidateBSkills);

            var onlyInCandidateA = new HashSet<string>(CandidateASkills);
            onlyInCandidateA.ExceptWith(CandidateBSkills);

            var onlyInCandidateB = new HashSet<string>(CandidateBSkills);
            onlyInCandidateB.ExceptWith(CandidateASkills);

            Console.WriteLine("Intersected Skills  : (" + string.Join(", ", sharedSkills) + ")");
            Console.WriteLine("Unique Skills In Candidate A : (" + string.Join(", ", onlyInCandidateA) + ")");
            Console.WriteLine("Unique Skills In Candidate B : (" + string.Join(", ", onlyInCandidateB) + ")");
        }

        #endregion

        #region HashSet<T> Removal, Filtering, and Set Comparison with LINQ

        // Problem 1: Remove items matching a condition and report remaining items
        // Given a set of usernames:
        // "admin_1", "guest_01", "dev_ahmed", "guest_02", "lead_sara", "guest_03",
        // remove all entries starting with "guest_",
        // print how many entries were removed,
        // and print the remaining usernames sorted alphabetically.
        public static void HashSetLinqProblemOne()
        {
            HashSet<string> usernames = new HashSet<string>() 
            { 
                "admin_1", "guest_01", "dev_ahmed", "guest_02", "lead_sara", "guest_03"
            };

            int removedItemsCount = usernames.RemoveWhere(u => u.StartsWith("guest_"));

            Console.WriteLine($"Removed Items Count : {removedItemsCount}");

            Console.WriteLine("Not Remvoed Ordered Items : " + string.Join(" , ", usernames.OrderBy(u => u)));
        }

        // Problem 2: Filter items using a set then clear working state
        // Given a set of error codes:
        // 400, 401, 403, 404, 500, 502, 503,
        // and a set of critical server codes:
        // 500, 502, 503, 504,
        // find the critical codes present in the error set, print them in descending order,
        // then clear the error set and print its item count after clearing.
        public static void HashSetLinqProblemTwo()
        {
            HashSet<int> errorCodes = new HashSet<int> { 400, 401, 403, 404, 500, 502, 503 };

            HashSet<int> criticalServerCodes = new HashSet<int> { 500, 502, 503, 504 };

            errorCodes.IntersectWith(criticalServerCodes);

            Console.WriteLine("Critical Error Codes : (" 
                + string.Join(", ", 
                errorCodes.OrderByDescending(c => c)) + ")");

            errorCodes.Clear();

            Console.WriteLine("Error Codes Count After Clear Collection : ("
                + string.Join(", ",
                errorCodes.Count) + ")");
        }

        // Problem 3: Reconcile two sets with conditional removal and summary
        // Given a set of currently assigned permissions:
        // "Read", "Write", "Delete", "Export", "Audit",
        // and a set of revoked permission names:
        // "Delete", "Export", "Billing",
        // remove the revoked permissions that actually existed in the assigned set,
        // print the count of removed permissions,
        // and print the remaining permissions formatted as uppercase labels.
        public static void HashSetLinqProblemThree()
        {
            HashSet<string> assignedPermissions = new HashSet<string> { "Read", "Write", "Delete", "Export", "Audit" };
            HashSet<string> revokedPermissions = new HashSet<string> { "Delete", "Export", "Billing" };

            Console.WriteLine("Removed Permissions Count : " 
                + revokedPermissions.RemoveWhere(p => assignedPermissions.Contains(p)));

            Console.WriteLine("Not Added Revoked Permissions : ("
                + string.Join(", ",
                revokedPermissions.Select(p => p.ToUpper())) + ")");
        }

        // Problem 4: Filter, deduplicate, and compare against a reference set
        // Given a list of raw event names:
        // "login", "logout", "login", "timeout", "export", "logout", "login", "retry",
        // and a set of expected baseline events:
        // "login", "logout", "export",
        // extract unique events ordered alphabetically,
        // identify which unique events are unexpected (not in the baseline set),
        // and identify which baseline events never occurred in the unique events.
        public static void HashSetLinqProblemFour()
        {
            HashSet<string> rawEventNames = new HashSet<string> 
            { 
                "login", "logout", "login", "timeout", "export", "logout", "login", "retry"
            };

            HashSet<string> expectedBaselineEventsNames = new HashSet<string>() 
            { 
                "login", "logout", "export" 
            };

            var orderedRowEvents = new HashSet<string>(rawEventNames).OrderBy(e => e);

            rawEventNames.ExceptWith(expectedBaselineEventsNames);

            Console.WriteLine("Ordered Row Events Names : ("
                + string.Join(", ",
                orderedRowEvents) + ")");

            Console.WriteLine("Row Unexpected Events Names : ("
                + string.Join(", ",
                rawEventNames) + ")");
        }

        #endregion

        #region Set Operations in HashSet<T>

        // Problem 1: Combine two sets into a single deduplicated collection
        // Given two sets of backend frameworks:
        // backendA: "ASP.NET Core", "Express", "Django", "Spring"
        // backendB: "Django", "FastAPI", "ASP.NET Core", "Laravel"
        // produce the combined set of unique frameworks across both sets,
        // print the items sorted alphabetically, and print the total count.
        public static void HashSetUnionProblemOne()
        {
            var backendA = new HashSet<string>() { "ASP.NET Core", "Express", "Django", "Spring" };
            var backendB = new HashSet<string>() { "Django", "FastAPI", "ASP.NET Core", "Laravel" };

            backendA.UnionWith(backendB);

            Console.WriteLine("combined ordered set of unique frameworks : ("
                + string.Join(", ",
                backendA.OrderBy(f => f)) + ")" + $" , Total Count : {backendA.Count}");
        }

        // Problem 2: Extract common items between two collections
        // Given two sets of required permissions for two modules:
        // moduleA: "Read", "Write", "Approve", "Export", "Audit"
        // moduleB: "Write", "Delete", "Approve", "Archive"
        // find the permissions shared by both modules,
        // print them in ascending alphabetical order, and print how many match.
        public static void HashSetIntersectionProblemTwo()
        {
            var moduleA = new HashSet<string>() { "Read", "Write", "Approve", "Export", "Audit" };
            var moduleB = new HashSet<string>() { "Write", "Delete", "Approve", "Archive" };

            moduleA.IntersectWith(moduleB);

            Console.WriteLine("Permissions Shared By Both Modules : ("
                + string.Join(", ",
                moduleA.OrderBy(f => f)) + ")" + $" , Total Count Of Matchs : {moduleA.Count}");
        }

        // Problem 3: Find directional differences between two sets
        // Given two sets of deployed services:
        // production: "auth-api", "billing-api", "search-api", "worker-svc"
        // staging: "auth-api", "search-api", "worker-svc", "analytics-svc"
        // find services present in production but missing in staging,
        // find services present in staging but missing in production,
        // and print both results clearly.
        public static void HashSetDifferenceProblemThree()
        {
            var productionServices = new HashSet<string>() { "auth-api", "billing-api", "search-api", "worker-svc" };
            var stagingServices = new HashSet<string>() { "auth-api", "search-api", "worker-svc", "analytics-svc" };

            var productionNotStaging = new HashSet<string>(productionServices);
            productionNotStaging.ExceptWith(stagingServices);

            var stagingNotProduction = new HashSet<string>(stagingServices);
            stagingNotProduction.ExceptWith(productionServices);

            Console.WriteLine("In Production Not Staging : ("
                + string.Join(", ",
                productionNotStaging) + ")");

            Console.WriteLine("In Staging Not Production : ("
                + string.Join(", ",
                stagingNotProduction) + ")");
        }

        // Problem 4: Isolate exclusive items across two sets
        // Given two sets of tags assigned to two articles:
        // articleA: "csharp", "linq", "performance", "collections"
        // articleB: "linq", "async", "collections", "dotnet"
        // find tags that belong to only one of the two articles (not both),
        // print them sorted alphabetically, and print their count.
        public static void HashSetSymmetricDifferenceProblemFour()
        {
            var articleA = new HashSet<string>() { "csharp", "linq", "performance", "collections" };
            var articleB = new HashSet<string>() { "linq", "async", "collections", "dotnet" };

            articleA.SymmetricExceptWith(articleB);

            Console.WriteLine("Ordered Tags That Belong To Only One Of The Two Articles : ("
                + string.Join(", ",
                articleA.OrderBy(t => t)) + $") , Total Count : {articleA.Count}");
        }

        #endregion

        #region Comparing Sets with HashSet<T>

        // Problem 1: Verify exact content equivalence across two sets
        // Given two sets of enabled feature flags:
        // currentFlags: "DarkMode", "BetaSearch", "ExportCsv"
        // expectedFlags: "ExportCsv", "DarkMode", "BetaSearch"
        // check whether both sets contain the exact same features,
        // print a clear match or mismatch message,
        // and print both sets sorted alphabetically.
        public static void HashSetSetEqualsProblemOne()
        {
            var currentFlags = new HashSet<string>() { "DarkMode", "BetaSearch", "ExportCsv" };
            var expectedFlags = new HashSet<string>() { "DarkMode", "BetaSearch", "ExportCsv" };

            Console.WriteLine($"Is both sets contain the exact same features : " +
                $"{(currentFlags.SetEquals(expectedFlags) ? "Match" : "Mismatch") }");

            Console.WriteLine($"Current Flags Set : " +
                $"({string.Join(", ", currentFlags.OrderBy(f => f))})");

            Console.WriteLine($"Expected Flags Set : " +
                $"({string.Join(", ", expectedFlags.OrderBy(f => f))})");
        }

        // Problem 2: Check containment and coverage between two sets
        // Given a set of required course modules:
        // requiredModules: "OOP", "DataStructures", "SQL"
        // and a student's completed modules:
        // completedModules: "OOP", "DataStructures", "SQL", "LINQ", "Git"
        // check if all required modules are covered by the completed set,
        // check if the completed set covers all required modules,
        // and print clear status messages for both checks.
        public static void HashSetSubsetSupersetProblemTwo()
        {
            var requiredModules = new HashSet<string>() { "OOP", "DataStructures", "SQL" };
            var completedModules = new HashSet<string>() { "OOP", "DataStructures", "SQL", "LINQ", "Git" };

            Console.WriteLine($"Is all required modules are covered by the completed set : " +
                $"{(requiredModules.IsSubsetOf(completedModules) ? "Yes" : "No")}");

            Console.WriteLine($"Is the completed set covers all required modules : " +
                $"{(completedModules.IsSupersetOf(requiredModules) ? "Yes" : "No")}");
        }

        // Problem 3: Detect any shared element before running heavy processing
        // Given two sets of blocked IP addresses:
        // blockedIps: "10.0.0.1", "192.168.1.50", "172.16.0.9"
        // and incoming request IPs:
        // incomingIps: "192.168.1.10", "10.0.0.5", "192.168.1.50"
        // check if there is any overlap between the incoming IPs and blocked IPs,
        // print whether a conflict exists,
        // and if a conflict exists, print the conflicting IPs sorted ascending.
        public static void HashSetOverlapsProblemThree()
        {
            var blockedIps = new HashSet<string>() { "10.0.0.1", "192.168.1.50", "172.16.0.9" };
            var incomingIps = new HashSet<string>() { "192.168.1.10", "10.0.0.5", "192.168.1.50" };

            var isThereOverlap = blockedIps.Overlaps(incomingIps);

            Console.WriteLine($"Is there any overlap between the incoming IPs and blocked IPs : " +
                $"{(isThereOverlap ? "Yes" : "No")}");

            if (isThereOverlap )
                Console.WriteLine($"conflicting IPs sorted ascending : " +
                $"({string.Join(", ", blockedIps.Intersect(incomingIps).OrderBy(ip => ip))})");

        }

        // Problem 4: Evaluate access level and missing prerequisites together
        // Given a user's active scopes:
        // userScopes: "profile.read", "orders.read", "orders.write"
        // and an endpoint's required scopes:
        // endpointScopes: "orders.read", "orders.write", "audit.read"
        // check if the user has full coverage, any overlap, or exact match with the endpoint scopes,
        // find which required scopes are missing from the user's scopes,
        // and print a complete authorization summary.
        public static void HashSetSetComparisonSummaryProblemFour()
        {
            var userScopes = new HashSet<string>() { "profile.read", "orders.read", "orders.write" };

            var endpointScopes = new HashSet<string>() { "orders.read", "orders.write", "audit.read" };

            Console.WriteLine($"Is User Have Full Coverage : " +
                $"{(userScopes.IsSupersetOf(endpointScopes) ? "Yes" : "No")}");

            Console.WriteLine($"Is There Any Overlap : " +
                $"{(userScopes.Overlaps(endpointScopes) ? "Yes" : "No")}");

            Console.WriteLine($"Is Both Match : " +
                $"{(userScopes.SetEquals(endpointScopes) ? "Yes" : "No")}");

            Console.WriteLine($"Required Scopes Are Missing From The User's Scopes : " +
                $"({string.Join(", ", endpointScopes.Except(userScopes))})");
        }

        #endregion
    }
}
