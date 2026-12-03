using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class DictionaryExercises
    {
        #region Dictionary<TKey, TValue> Logic & Problem Solving

        // Problem 1: Detect the first repeated element
        // Given a list of integers: 7, 3, 9, 3, 5, 7, 2,
        // find and print the first integer that appears more than once as you scan from left to right.
        // If no integer repeats, print a clear message indicating that.
        public static void DictLogicProblemOne()
        {
            List<int> ints = new List<int> { 7, 3, 9, 3, 5, 7, 2 };
            Dictionary<int, int> numberAndFrequency = new Dictionary<int, int>();

            foreach (int i in ints)
            {
                if(!numberAndFrequency.ContainsKey(i))
                    numberAndFrequency.Add(i, 1);
                else
                {
                    Console.WriteLine($"This number is repeated in list : {i}");
                    return;
                }

            }

            Console.WriteLine("There is no repeated numbers");
        }

        // Problem 2: Find the key with the highest value
        // Given a dictionary of student names and exam scores:
        // "Ali" = 84, "Sara" = 96, "Omar" = 91, "Mona" = 96, "Heba" = 79,
        // determine and print the highest score, along with the name(s) of the student(s)
        // who achieved that score.
        public static void DictLogicProblemTwo()
        {
            Dictionary<string, int> studentAndHisScore = new Dictionary<string, int> 
            { 
                {"Ali", 84 },
                {"Sara", 96 },
                {"Omar", 91 },
                {"Mona", 96 },
                {"Heba", 79 },
            };

            int highestScore = studentAndHisScore.Max(s => s.Value);

            Console.WriteLine("***** Student(s) with highest score *****");

            Console.WriteLine($"highest score : {highestScore}, " +
                $"Student(s) : " +
                $"{string.Join(" , ", studentAndHisScore.Where(s => s.Value == highestScore).Select(s => s.Key))}");


        }

        // Problem 3: Group items by a derived property
        // Using GetPeople(), organize people into age groups based on their current age:
        // "Youth" for ages strictly below 25,
        // "Adult" for ages from 25 up to 35 inclusive,
        // "Senior" for ages strictly above 35.
        // Print each group name followed by the names and ages of the people inside it.
        public static void DictLogicProblemThree()
        {
            Dictionary<string, List<Repo.Person>> ageGroupAndListOfPeople 
                = new Dictionary<string, List<Repo.Person>> 
            {
                {"Youth", Repo.GetPeople().Where(p => p.Age < 25).ToList()},
                {"Adult", Repo.GetPeople().Where(p => p.Age >= 25 && p.Age <= 35).ToList()},
                {"Senior", Repo.GetPeople().Where(p => p.Age > 35).ToList()}
            };

            foreach (var ageGroup in ageGroupAndListOfPeople)
            {
                Console.WriteLine($"Group Name : \"{ageGroup.Key}\" , People : " +
                    $"{string.Join(" , ", ageGroup.Value.Select(g => $"[{g.Name}, {g.Age}]"))}");
            }

        }

        // Problem 4: Invert a one-to-one mapping and detect conflicts
        // Given a dictionary mapping employee IDs to usernames:
        // 101 -> "ahmed", 102 -> "sara", 103 -> "ahmed", 104 -> "omar",
        // attempt to build a reverse dictionary mapping each username back to its employee ID.
        // Handle duplicate usernames gracefully without crashing, print the resulting reverse pairs,
        // and print which usernames had a conflict.
        public static void DictLogicProblemFour()
        {
            Dictionary<int, string> idsAndEmployees = new Dictionary<int, string>()
            {
                { 101, "ahmed"},
                { 102, "sara"},
                { 103, "ahmed"},
                { 104, "omar"}        
            };

            Dictionary<string, int> reverseDictionary = new Dictionary<string, int>();
            List<(string Username, int Id)> conflicts = new List<(string Username, int Id)>();

            foreach (var idAndEmp in idsAndEmployees)
            {
                if (reverseDictionary.ContainsKey(idAndEmp.Value))
                    conflicts.Add((idAndEmp.Value, idAndEmp.Key));
                else
                    reverseDictionary.Add(idAndEmp.Value, idAndEmp.Key);
            }

            Console.WriteLine("***** No Conflict Items *****");
            foreach (var empAndID in reverseDictionary)
            {
                Console.WriteLine($"Name : {empAndID.Key}, ID : {empAndID.Value}");
            }

            Console.WriteLine("***** Conflict Items *****");
            conflicts.
                ForEach(e => 
                Console.WriteLine($"Name : {e.Username}, ID : {e.Id}"));
        }

        #endregion

        #region Dictionary<TKey, TValue> Safe Lookup & Logic with TryGetValue

        // Problem 1: Apply discount if coupon exists and meets minimum order value
        // Given a dictionary of coupon codes and discount percentages:
        // "SAVE10" = 10, "VIP25" = 25, "WELCOME15" = 15,
        // and a list of order totals: 120, 80, 250,
        // for a coupon code and an order total, check if the coupon exists,
        // apply it only when the order total is at least 100, and print the final payable amount
        // or an appropriate status message if invalid or not eligible.
        public static void TryGetValueProblemOne()
        {
            Dictionary<string, int> coupons = new Dictionary<string, int>
            {
                { "SAVE10", 10 },
                { "VIP25", 25 },
                { "WELCOME15", 15 }
            };

            List<(decimal TotalPrice, string Coupon)> orders 
                = new List<(decimal TotalPrice, string Coupon)>
            {
                { (120, "SAVE10") },
                { (80, "VIP25") },  
                { (250, "WELCOME15") },
                { (150, "INVALID50") }
            };

            foreach (var order in orders)
            {
                if(coupons.TryGetValue(order.Coupon, out int discount))
                {
                    if (order.TotalPrice > 100)
                        Console.WriteLine($"Valid Coupon of : {discount}% ," +
                            $" Price Before Discount : {order.TotalPrice} ," +
                            $"Final Price : {order.TotalPrice - (order.TotalPrice * ((decimal)discount/100))}");
                    else
                        Console.WriteLine("Order not eligible for discount");
                }
                else
                {
                    Console.WriteLine("Invalid Coupon");
                }    
            }
        }

        // Problem 2: Process a sequence of lookup keys with fallback and missing-key tracking
        // Given a dictionary mapping country codes to currency names:
        // "EG" = "EGP", "US" = "USD", "AE" = "AED", "GB" = "GBP",
        // and a lookup sequence: "US", "JP", "EG", "CA", "AE",
        // resolve each code safely without throwing exceptions, print the matched currency
        // or a fallback label when absent, and print the total count of missing codes at the end.
        public static void TryGetValueProblemTwo()
        {
            Dictionary<string, string> currencies = new Dictionary<string, string>
            {
                { "EG", "EGP" },
                { "US", "USD" },
                { "AE", "AED" },
                { "GB", "GBP" }
            };

            List<string> lookupCodes = new List<string>
            {
                "US", "JP", "EG", "CA", "AE"
            };

            foreach (var code in lookupCodes)
            {
                if (currencies.TryGetValue(code, out string currency))
                    Console.WriteLine($"Code : {code}, Currency : {currency}");
                else
                    Console.WriteLine($"This code ({code}) is not exists");
            }
        }

        // Problem 3: Accumulate scores safely for existing and new players
        // Given a dictionary of current player points:
        // "omar" = 50, "salma" = 80, "karim" = 40,
        // process an incoming round of bonus points: ("karim", 25), ("nadia", 30), ("omar", 15),
        // add points safely to existing players or start from a base of 100 before adding bonus points
        // for new players, then print all final player scores.
        public static void TryGetValueProblemThree()
        {
            Dictionary<string, int> playerScores = new Dictionary<string, int>
            {
                { "omar", 50 },
                { "salma", 80 },
                { "karim", 40 }
            };

            Dictionary<string, int> bonusRound = new Dictionary<string, int>
            {
                { "karim", 25 },
                { "nadia", 30 },
                { "omar", 15 }
            };

            foreach (var playerBouns in bonusRound)
            {
                if (playerScores.TryGetValue(playerBouns.Key, out int oldScore))
                    playerScores[playerBouns.Key] = oldScore + playerBouns.Value;
                else
                    playerScores.Add(playerBouns.Key,100 + playerBouns.Value);
            }

            foreach (var playerScore in playerScores)
            {
                Console.WriteLine($"Player : {playerScore.Key}, Final Score : {playerScore.Value}");
            }
        }

        // Problem 4: Resolve nested lookup chains across two dictionaries
        // Given a dictionary mapping user IDs to department codes:
        // 1 = "ENG", 2 = "HR", 3 = "FIN", 4 = "MKT",
        // and a second dictionary mapping department codes to budget caps:
        // "ENG" = 50000, "FIN" = 35000,
        // for a given list of user IDs (1, 2, 3, 9), resolve each user's department and budget cap safely,
        // printing clear messages when a user is unknown or when a department has no budget cap assigned.
        public static void TryGetValueProblemFour()
        {
            Dictionary<int, string> userDepartments = new Dictionary<int, string>
            {
                { 1, "ENG" },
                { 2, "HR" },
                { 3, "FIN" },
                { 4, "MKT" }
            };

            Dictionary<string, int> departmentBudgets = new Dictionary<string, int>
            {
                { "ENG", 50000 },
                { "FIN", 35000 }
            };

            List<int> userIdsToCheck = new List<int> { 1, 2, 3, 9 };

            foreach (var userID in userIdsToCheck)
            {
                Console.WriteLine("********************");
                if(userDepartments.TryGetValue(userID, out string dept))
                    Console.WriteLine($"User Id : {userID}, Dept Name, {dept}, " +
                        $"Dept Budget : " +
                        $"{(departmentBudgets.TryGetValue(dept, out int budget) ? budget.ToString() : "No budget")}");
                else
                    Console.WriteLine("This user is not exists");
            }
        }

        #endregion

        #region Utilizing LINQ with Dictionary<TKey, TValue>

        // Problem 1: Filter, sort by multiple criteria, and project formatted items
        // Given a dictionary of product names and prices:
        // "Keyboard" = 45, "Mouse" = 25, "Monitor" = 180, "USB Hub" = 25, "Webcam" = 60, "Cable" = 12,
        // select products whose price is at least 25, sort them by price ascending
        // and then by product name alphabetically, and print each item with its price.
        public static void LinqDictProblemOne()
        {
            Dictionary<string, int> products = new Dictionary<string, int>
            {
                { "Keyboard", 45 },
                { "Mouse", 25 },
                { "Monitor", 180 },
                { "USB Hub", 25 },
                { "Webcam", 60 },
                { "Cable", 12 }
            };

            var result = products
                .Where(p => p.Value >= 25)
                .OrderBy(p => p.Value)
                .ThenBy(p => p.Key);

            Console.WriteLine("***** Items Active Condition And Ordered *****");
            
            int indexer = 1;
            foreach (var product in result)
                Console.WriteLine($"{indexer++}) Product : " +
                    $"{product.Key}, Price : {product.Value}");

        }

        // Problem 2: Compare subsets using aggregation and averages
        // Given a dictionary of department names and monthly expenses:
        // "Engineering" = 12000, "Marketing" = 4500, "Sales" = 8000, "HR" = 3000, "Operations" = 9500,
        // compute the average monthly expense across all departments, then print the total expense
        // and count of departments whose expense is strictly above that average.
        public static void LinqDictProblemTwo()
        {
            Dictionary<string, decimal> expenses = new Dictionary<string, decimal>
            {
                { "Engineering", 12000m },
                { "Marketing", 4500m },
                { "Sales", 8000m },
                { "HR", 3000m },
                { "Operations", 9500m }
            };

            decimal average = expenses.Average(d => d.Value);

            var filteredDepartments = expenses.Where(d => d.Value > average);

            Console.WriteLine($"Total = {expenses.Sum(d => d.Value)}");
            Console.WriteLine($"Total of departements above average = {filteredDepartments.Sum(d => d.Value)}");
            Console.WriteLine($"Count of all = {expenses.Count()}");
            Console.WriteLine($"Count of departements above average = {filteredDepartments.Count()}");
        }

        // Problem 3: Transform dictionary entries into custom summary objects
        // Given a dictionary of student names and exam scores:
        // "Youssef" = 92, "Mona" = 68, "Tariq" = 85, "Dina" = 49, "Rami" = 74,
        // transform each entry into a summary containing the student name, score,
        // and status ("Pass" for scores of 50 or above, otherwise "Fail"),
        // then print all summaries ordered by score descending.
        public static void LinqDictProblemThree()
        {
            Dictionary<string, int> scores = new Dictionary<string, int>
            {
                { "Youssef", 92 },
                { "Mona", 68 },
                { "Tariq", 85 },
                { "Dina", 49 },
                { "Rami", 74 }
            };

            var summaries = scores.Select(s => new
            {
                Name = s.Key,
                Score = s.Value,
                Status = (s.Value >= 50) ? "Pass" : "Fail"
            }).OrderByDescending(s => s.Score);

            foreach (var item in summaries)
            {
                Console.WriteLine($"{item.Name,-10} | {item.Score,1} | {item.Status,-6}");
            }
        }

        // Problem 4: Extract top keys by value using ordering and slicing
        // Given a dictionary of city names and recorded rainfall in millimeters:
        // "Alexandria" = 140, "Cairo" = 25, "Aswan" = 5, "Mansoura" = 60, "Port Said" = 95,
        // retrieve the top 3 cities with the highest rainfall ordered from highest to lowest,
        // print their names and rainfall values, and print the combined rainfall of those top 3 cities.
        public static void LinqDictProblemFour()
        {
            Dictionary<string, int> rainfall = new Dictionary<string, int>
            {
                { "Alexandria", 140 },
                { "Cairo", 25 },
                { "Aswan", 5 },
                { "Mansoura", 60 },
                { "Port Said", 95 }
            };

            var topCities = rainfall
                .OrderByDescending(c => c.Value)
                .Take(3);

            foreach (var city in topCities)
            {
                Console.WriteLine($"{city.Key, -10} | {city.Value,-4}");
            }
            Console.WriteLine("-----------------");
            int totalRainfall = topCities.Sum(c => c.Value);
            Console.WriteLine($"Total = {totalRainfall}");
        }

        #endregion

        #region Warm-Up LINQ with Dictionary<TKey, TValue> (Level 1)

        // Problem 1: Filter dictionary entries by value
        // Given a dictionary of city names and temperatures in Celsius:
        // "Cairo" = 28, "Alexandria" = 22, "Aswan" = 36, "Mansoura" = 25,
        // select and print the cities whose temperature is strictly above 25.
        public static void WarmUpLinqDictProblemOne()
        {
            Dictionary<string, int> citiesAndTemp = new Dictionary<string, int>
            {
                { "Cairo", 28 },
                { "Alexandria", 22 },
                { "Aswan", 36 },
                { "Mansoura", 25 }
            };

            var citiesAbove25 = citiesAndTemp.Where(c => c.Value > 25);

            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("***** Cities above 25°C *****");
            foreach (var city in citiesAbove25)
                Console.WriteLine($"{city.Key} → {city.Value}°C");
        }

        // Problem 2: Sort dictionary entries by value ascending
        // Given a dictionary of book titles and page counts:
        // "Clean Code" = 464, "C# in a Nutshell" = 1090, "Intro to Algorithms" = 1312, "Refactoring" = 448,
        // order the entries from smallest to largest page count and print each title with its page count.
        public static void WarmUpLinqDictProblemTwo()
        {
            Dictionary<string, int> books = new Dictionary<string, int>
            {
                { "Clean Code", 464 },
                { "C# in a Nutshell", 1090 },
                { "Intro to Algorithms", 1312 },
                { "Refactoring", 448 }
            };

            var orderedBooksByPageCount = books.OrderBy(b => b.Value);

            Console.WriteLine("***** Book title - number of pages *****");
            foreach (var book in orderedBooksByPageCount)
            {
                Console.WriteLine($"{book.Key} - {book.Value} Page");
            }
        }

        // Problem 3: Compute a simple aggregate over dictionary values
        // Given a dictionary of item names and quantities:
        // "Pen" = 15, "Notebook" = 8, "Eraser" = 20, "Marker" = 6,
        // calculate and print the total quantity across all items, as well as the highest single quantity.
        public static void WarmUpLinqDictProblemThree()
        {
            Dictionary<string, int> itemAndQuantity = new Dictionary<string, int>
            {
                { "Pen", 15 },
                { "Notebook", 8 },
                { "Eraser", 20 },
                { "Marker", 6 }
            };

            Console.WriteLine($"Total Quantity : " +
                $"{itemAndQuantity.Sum(i => i.Value)}");
            Console.WriteLine($"Highest Single Quantity : " +
                $"{itemAndQuantity.First(i => i.Value == itemAndQuantity.Max(iq => iq.Value)).Value}");
        }

        // Problem 4: Transform dictionary entries into a simple formatted output
        // Given a dictionary of usernames and login counts:
        // "ali" = 12, "sara" = 27, "omar" = 5,
        // transform each entry into a readable line showing the username and login count, then print all lines.
        public static void WarmUpLinqDictProblemFour()
        {
            Dictionary<string, int> nameAndLoginCount = new Dictionary<string, int>
            {
                { "ali", 12 },
                { "sara", 27 },
                { "omar", 5 }
            };

            List<string> nameWithLoginCounts 
                = nameAndLoginCount.Select(x => $"{x.Key} : {x.Value}").ToList();

            nameWithLoginCounts.ForEach(x => Console.WriteLine($"{x} Time"));
        }

        #endregion

        #region Warm-Up LINQ with Dictionary<TKey, TValue> (Level 2)

        // Problem 1: Filter then sort dictionary entries
        // Given a dictionary of product names and prices:
        // "Mouse" = 25, "Laptop" = 1200, "Cable" = 10, "Keyboard" = 75, "Headset" = 110,
        // select items whose price is at least 75, sort them from highest to lowest price,
        // and print each product name with its price.
        public static void LevelTwoLinqDictProblemOne()
        {
            Dictionary<string, int> productPriceDic = new Dictionary<string, int>
            {
                { "Mouse", 25 },
                { "Laptop", 1200 },
                { "Cable", 10 },
                { "Keyboard", 75 },
                { "Headset", 110 }
            };

            var orderedProducts 
                = productPriceDic.Where(pp => pp.Value >= 75).OrderByDescending(pp => pp.Value).ToList();

            Console.WriteLine("***** Ordered List (product price >= 75) *****");
            orderedProducts.ForEach(pp => Console.WriteLine($"{pp.Key} - {pp.Value}"));
        }

        // Problem 2: Filter then sum dictionary values
        // Given a dictionary of task names and estimated hours:
        // "Auth" = 6, "UI" = 3, "Database" = 10, "Tests" = 4, "Deploy" = 2,
        // select tasks taking more than 4 hours, print each matching task with its hours,
        // and print the total hours of those selected tasks.
        public static void LevelTwoLinqDictProblemTwo()
        {
            Dictionary<string, int> taskHourDic = new Dictionary<string, int>
            {
                { "Auth", 6 },
                { "UI", 3 },
                { "Database", 10 },
                { "Tests", 4 },
                { "Deploy", 2 }
            };

            var tasksOver4Hours = taskHourDic.Where(t => t.Value > 4).ToList();

            Console.WriteLine("***** Tasks Over 4 Hours Time *****");
            tasksOver4Hours.ForEach(t => Console.WriteLine($"{t.Key} - {t.Value}"));
            Console.WriteLine("Sum of filtered tasks" + tasksOver4Hours.Sum(t => t.Value));

        }

        // Problem 3: Transform then sort projected items
        // Given a dictionary of student names and grades:
        // "Laila" = 88, "Karim" = 95, "Nadia" = 72, "Tarek" = 95,
        // project each entry into a summary with name and grade, sort by grade descending
        // and then by name alphabetically, and print all items.
        public static void LevelTwoLinqDictProblemThree()
        {
            Dictionary<string, int> nameGradeDic = new Dictionary<string, int>
            {
                { "Laila", 88 },
                { "Karim", 95 },
                { "Nadia", 72 },
                { "Tarek", 95 }
            };

            var orderedStudentList = nameGradeDic
                .OrderByDescending(s => s.Value)
                .ThenBy(s => s.Key)
                .Select(s => $"{s.Key} - {s.Value}").ToList();

            orderedStudentList.ForEach(t => Console.WriteLine(t));
        }

        // Problem 4: Count matching entries and compute average of a subset
        // Given a dictionary of city names and wind speeds:
        // "Alexandria" = 24, "Cairo" = 11, "Hurghada" = 30, "Luxor" = 8, "Suez" = 22,
        // select cities with wind speed above 15, print how many cities match,
        // and print their average wind speed.
        public static void LevelTwoLinqDictProblemFour()
        {
            Dictionary<string, int> cityWindSpeedDic = new Dictionary<string, int>
            {
                { "Alexandria", 24 },
                { "Cairo", 11 },
                { "Hurghada", 30 },
                { "Luxor", 8 },
                { "Suez", 22 }
            };

            Console.WriteLine($"Count Of Cities With Wind Speed Over 15 : " +
                $"{cityWindSpeedDic.Count(c => c.Value > 15)}");

            Console.WriteLine($"Average Wind Speed : " +
                $"{cityWindSpeedDic.Where(c => c.Value > 15).Average(c => c.Value).ToString("0.00")}");
        }

        #endregion

        #region Warm-Up LINQ with Dictionary<TKey, TValue> (Level 3)

        // Problem 1: Group dictionary entries by a simple key property
        // Given a dictionary mapping employee names to their departments:
        // "Omar" = "IT", "Mona" = "HR", "Hassan" = "IT", "Nour" = "Finance", "Yara" = "HR",
        // group the entries by department name, and print each department along with the names of employees in it.
        public static void LevelThreeLinqDictProblemOne()
        {
            Dictionary<string, string> empNameDeptDic = new Dictionary<string, string>
            {
                { "Omar", "IT" },
                { "Mona", "HR" },
                { "Hassan", "IT" },
                { "Nour", "Finance" },
                { "Yara", "HR" }
            };

            var deptWithEmployees = empNameDeptDic.GroupBy(e => e.Value);

            foreach (var deptEmplyees in deptWithEmployees)
            {
                Console.WriteLine($"{deptEmplyees.Key}");

                foreach (var empData in deptEmplyees)
                    Console.WriteLine($"  - {empData.Key}");
            }
        }

        // Problem 2: Group dictionary entries and count items per group
        // Given a dictionary mapping order codes to order status labels:
        // "ORD-1" = "Shipped", "ORD-2" = "Pending", "ORD-3" = "Shipped",
        // "ORD-4" = "Cancelled", "ORD-5" = "Shipped", "ORD-6" = "Pending",
        // group orders by status and print each status with how many orders belong to it.
        public static void LevelThreeLinqDictProblemTwo()
        {
            Dictionary<string, string> orderStatusDic = new Dictionary<string, string>
            {
                { "ORD-1", "Shipped" },
                { "ORD-2", "Pending" },
                { "ORD-3", "Shipped" },
                { "ORD-4", "Cancelled" },
                { "ORD-5", "Shipped" },
                { "ORD-6", "Pending" },
            };

            var statusAndHisOrdersGroup = orderStatusDic.GroupBy(o => o.Value);

            foreach (var keyValues in statusAndHisOrdersGroup)
            {
                Console.WriteLine($"Status : {keyValues.Key} , " +
                    $"Count : {keyValues.Count()}");
            }
        }

        // Problem 3: Filter entries then group by a computed category
        // Given a dictionary mapping product names to stock counts:
        // "Keyboard" = 18, "Mouse" = 0, "Monitor" = 4, "Webcam" = 25, "Cable" = 0, "Dock" = 7,
        // ignore items that are out of stock (zero quantity), group the remaining items
        // into "Low Stock" (quantity up to 10 inclusive) and "Healthy Stock" (quantity above 10),
        // and print each group label with its items and quantities.
        public static void LevelThreeLinqDictProblemThree()
        {
            Dictionary<string, int> productNameStockCountDic = new Dictionary<string, int>
            {
                { "Keyboard", 18 },
                { "Mouse", 0 },
                { "Monitor", 4 },
                { "Webcam", 25 },
                { "Cable", 0 },
                { "Dock", 7 },
            };

            var groupWithFilter = productNameStockCountDic
                .Where(p => p.Value != 0)
                .Select(p =>
                new 
                { Status = p.Value <= 10 ? "Low Stock" : "Healthy Stock",
                    Key = p.Key,
                    Value = p.Value 
                })
                .GroupBy(p => p.Status)
                .Select(p => new { Status = p.Key, Values = p.Select(pd => new { Key = pd.Key, Value = pd.Value}) });

            foreach (var g in groupWithFilter)
            {
                Console.WriteLine($"***** {g.Status} *****");
                foreach (var products in g.Values)
                    Console.WriteLine($"  - {products.Key} {products.Value}");

                Console.Write("\n");
            }
        }

        // Problem 4: Combine filtering, ordering, and taking a subset with a derived label
        // Given a dictionary mapping course names to enrollment counts:
        // "C# Basics" = 120, "SQL Server" = 95, "Git" = 40, "OOP" = 120, "LINQ" = 80,
        // select courses with at least 80 enrollments, order them from highest to lowest enrollment
        // and then alphabetically by course name, take the top 3, and print each course
        // with its enrollment count and a popularity label ("Popular" for 100 or more, otherwise "Active").
        public static void LevelThreeLinqDictProblemFour()
        {
            Dictionary<string, int> courseNameEnrollmentCountsDic = new Dictionary<string, int>
            {
                { "C# Basics", 120 },
                { "SQL Server", 95 },
                { "Git", 40 },
                { "OOP", 120 },
                { "LINQ", 80 }
            };

            var coursesWithAtLeast80Enrollments = courseNameEnrollmentCountsDic.Where(c => c.Value >= 80);

            var top3OrderedFilteredCourses = coursesWithAtLeast80Enrollments
                .OrderByDescending(c => c.Value)
                .ThenBy(c => c.Key)
                .Take(3);

            foreach (var course in top3OrderedFilteredCourses)
            {
                Console.WriteLine(
                    $"{course.Key} - {course.Value} - {(course.Value >= 100 ? "Popular" : "Active")}");
            }
        }

        #endregion

        #region Advanced LINQ Queries with Dictionary<TKey, TValue>

        // Problem 1: Group dictionary entries and summarize each group
        // Given a dictionary mapping file names to file sizes in megabytes:
        // "report.pdf" = 12, "photo1.jpg" = 4, "archive.zip" = 85, "photo2.jpg" = 6,
        // "slides.pptx" = 18, "backup.zip" = 120, "notes.txt" = 1,
        // group the files by their extension (for example ".pdf", ".jpg", ".zip"),
        // then for each extension print its name, the count of files in it,
        // their combined size in megabytes, and the list of file names inside that group.
        public static void AdvancedLinqDictProblemOne()
        {
            Dictionary<string, int> files = new Dictionary<string, int>
            {
                { "report.pdf", 12 },
                { "photo1.jpg", 4 },
                { "archive.zip", 85 },
                { "photo2.jpg", 6 },
                { "slides.pptx", 18 },
                { "backup.zip", 120 },
                { "notes.txt", 1 }
            };

            var groupedByExtension = files.GroupBy(f => Path.GetExtension(f.Key));

            var summaries = groupedByExtension
                .Select(g => (
                    Extension: g.Key,
                    Count: g.Count(),
                    TotalSize: g.Sum(f => f.Value),
                    FileNames: g.Select(f => f.Key).ToList()
                ))
                .ToList();

            foreach (var summary in summaries)
            {
                Console.WriteLine($"Extension: {summary.Extension}");
                Console.WriteLine($"Count: {summary.Count}");
                Console.WriteLine($"Total Size: {summary.TotalSize} MB");
                Console.WriteLine($"Files: {string.Join(", ", summary.FileNames)}");
                Console.WriteLine();
            }

        }

        // Problem 2: Filter before grouping and order groups by aggregated metric
        // Given a dictionary mapping order IDs to order amounts:
        // 1001 = 450, 1002 = 80, 1003 = 1200, 1004 = 95, 1005 = 650,
        // 1006 = 1500, 1007 = 60, 1008 = 1100,
        // consider only orders whose amount is at least 100,
        // group them into tier labels ("Medium" for amounts from 100 up to 500 inclusive,
        // "High" for amounts strictly above 500),
        // order the groups from highest to lowest total amount,
        // and print each tier label, its order count, and its total amount.
        public static void AdvancedLinqDictProblemTwo()
        {
            Dictionary<int, int> idAmountDic = new Dictionary<int, int>
            {
                { 1001, 450 },
                { 1002, 80 },
                { 1003, 1200 },
                { 1004, 95 },
                { 1005, 650 },
                { 1006, 1500 },
                { 1007, 60 },
                { 1008, 1100 },
            };

            var filteredProducts = idAmountDic.Where(p => p.Value >= 100);

            var groupedProducts = filteredProducts
                .Select(p => new 
                {
                    Status = p.Value >= 100 && p.Value <= 500 ? "Medium" : "High",
                    Key = p.Key ,
                    Value = p.Value
                })
                .GroupBy(p => p.Status)
                .Select(g => new {Title = g.Key , TotalAmount = g.Sum(i => i.Value), Values = g})
                .OrderByDescending(g => g.TotalAmount);

            foreach (var gb in groupedProducts)
            {
                Console.WriteLine($"**** Title : {gb.Title} | Amount : {gb.TotalAmount} | Count : {gb.Values.Count()} ****");
                foreach (var product in gb.Values)
                    Console.WriteLine($"  - ID : {product.Key} , Amount : {product.Value}");

                Console.Write("\n");
            }
        }

        // Problem 3: Combine filtering, ordering, slicing, and projection
        // Given a dictionary mapping server names to CPU usage percentages:
        // "web-01" = 78, "db-01" = 92, "cache-01" = 34, "worker-01" = 85,
        // "auth-01" = 61, "worker-02" = 92, "log-01" = 22,
        // select servers whose CPU usage is strictly above 50,
        // order them from highest to lowest CPU usage, and if two servers share the same usage,
        // order them by server name ascending, take the top 3,
        // project them into summary records with server name, usage, and alert level
        // ("Critical" when usage is at least 90, otherwise "Warning"), and print each summary.
        public static void AdvancedLinqDictProblemThree()
        {
            Dictionary<string, int> serverNameCpuUsageDic = new Dictionary<string, int>
            {
                { "web-01", 78 },
                { "db-01", 92 },
                { "cache-01", 34 },
                { "worker-01", 61 },
                { "auth-01", 61 },
                { "worker-02", 92 },
                { "log-01", 22 }
            };

            var orderedSelectedServersWithCpuUsage = serverNameCpuUsageDic.Where(s => s.Value > 50)
                .OrderByDescending(s => s.Value)
                .ThenBy(s => s.Key)
                .Take(3);

            var summaryRecordForCpuUsage = orderedSelectedServersWithCpuUsage
                .Select(s => new 
                {
                    ServerName = s.Key,
                    CpuUsage = s.Value,
                    AlertLevel = s.Value >= 90 ? "Critical" : "Warning"
                });

            foreach (var su in summaryRecordForCpuUsage)
                Console.WriteLine($"{su.ServerName} - {su.CpuUsage} - {su.AlertLevel}");
        }

        // Problem 4: Group entries and identify the winning group
        // Given a dictionary mapping ticket IDs to support categories:
        // 10 = "Billing", 11 = "Technical", 12 = "Billing", 13 = "Account",
        // 14 = "Technical", 15 = "Billing", 16 = "Technical", 17 = "Sales",
        // group the tickets by category, print each category along with its ticket count and ticket IDs,
        // and determine and print which category (or categories in case of a tie) has the most tickets.
        public static void AdvancedLinqDictProblemFour()
        {
            Dictionary<int, string> tickets = new Dictionary<int, string>
            {
                { 10, "Billing" },
                { 11, "Technical" },
                { 12, "Billing" },
                { 13, "Account" },
                { 14, "Technical" },
                { 15, "Billing" },
                { 16, "Technical" },
                { 17, "Sales" }
            };

            var gbCategoryAndTickets = tickets.GroupBy(t => t.Value);

            Console.OutputEncoding = System.Text.Encoding.Unicode;
            foreach (var kvp in gbCategoryAndTickets)
            {
                Console.WriteLine("************************************************************");
                Console.WriteLine($"{kvp.Key} - {kvp.Count()} - IDs → ({string.Join(", ", kvp.Select(k => k.Key))})" );
            }

            var maxCount = gbCategoryAndTickets.Max(g => g.Count());

            Console.WriteLine($"\n\n***** Max Category Count → ({maxCount}) *****");
            foreach (var kvp in gbCategoryAndTickets.Where(g => g.Count() == maxCount))
            {
                Console.WriteLine(kvp.Key);
            }
        }

        #endregion
    }
}
