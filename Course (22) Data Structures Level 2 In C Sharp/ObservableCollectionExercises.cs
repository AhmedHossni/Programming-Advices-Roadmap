using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class ObservableCollectionExercises
    {
        #region ObservableCollection<T> and Change Notifications

        // Problem 1: Create, populate, inspect, and iterate an ObservableCollection
        // Given initial task titles:
        // "Design schema", "Implement repository", "Write unit tests",
        // add "Review pull request", remove "Write unit tests",
        // print all remaining tasks in order,
        // and print the total task count.
        public static void ObservableCollectionBasicOperationsProblemOne()
        {
            ObservableCollection<string> taskTitles = new ObservableCollection<string>()
            {
                "Design schema", "Implement repository", "Write unit tests"
            };

            taskTitles.Add("Review pull request");
            taskTitles.Remove("Write unit tests");

            Console.WriteLine($"********** Task Titles **********");
            foreach (var taskTitle in taskTitles)
                Console.WriteLine($"  - {taskTitle}");

            Console.WriteLine("***********************************");
            Console.WriteLine($"Total Count : {taskTitles.Count}");
        }

        // Problem 2: React to Add, Remove, and Replace actions via CollectionChanged
        // Given an observable collection of active environment names:
        // attach a change handler that logs the action type and affected items,
        // add "Staging", replace "Staging" with "QA", and remove "QA",
        // then print the final contents of the collection.
        public static void ObservableCollectionChangeEventsProblemTwo()
        {
            ObservableCollection<string> activeEnviNames = new ObservableCollection<string>();
            List<string> allEvents = new List<string>();

            NotifyCollectionChangedEventHandler handler = (obj, e) =>
            {
                switch (e.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                        if (!(e.NewItems is null))
                        {
                            foreach (var item in e.NewItems)
                                allEvents.Add($"  - Item ({item}) is added");
                        }
                        break;

                    case NotifyCollectionChangedAction.Remove:
                        if (!(e.OldItems is null))
                        {
                            foreach (var item in e.OldItems)
                                allEvents.Add($"  - Item ({item}) is removed");
                        }
                        break;

                    case NotifyCollectionChangedAction.Replace:
                        if (!(e.OldItems is null) && !(e.NewItems is null))
                        {
                            int count = Math.Min(e.OldItems.Count, e.NewItems.Count);
                            for (int i = 0; i < count; i++)
                                allEvents.Add($"  - Item ({e.OldItems[i]}) is replaced by item ({e.NewItems[i]})");
                        }
                        break;

                    case NotifyCollectionChangedAction.Move:
                        if (!(e.OldItems is null))
                        {
                            foreach (var item in e.OldItems)
                                allEvents.Add($"  - Item ({item}) moved from index " +
                                    $"{e.OldStartingIndex} to {e.NewStartingIndex}");
                        }
                        break;

                    case NotifyCollectionChangedAction.Reset:
                        allEvents.Add("  - Collection is cleared");
                        break;

                    default:
                        allEvents.Add("  - Unknown Action !");
                        break;
                }
            };

            activeEnviNames.CollectionChanged += handler;

            try
            {
                activeEnviNames.Add("Staging");
                activeEnviNames[0] = "QA";
                activeEnviNames.Remove("QA");
            }
            finally
            {
                activeEnviNames.CollectionChanged -= handler;
            }

            Console.WriteLine("********** Final Content After All Operations **********");
            foreach (var name in activeEnviNames)
                Console.WriteLine($"  - {name}");

            Console.WriteLine("\n********** All Events That Took Place **********");
            foreach (var eventDetails in allEvents)
                Console.WriteLine(eventDetails);
        }

        // Problem 3: Track live changes and query filtered items with LINQ
        // Given an observable collection of build durations in seconds:
        // 45, 120, 30, 95, 210,
        // subscribe to changes so slow builds above 100 seconds are flagged on addition,
        // add a build of 150 seconds and a build of 60 seconds,
        // then print all builds above 100 seconds ordered from highest to lowest.
        public static void ObservableCollectionLinqAndAlertsProblemThree()
        {
            ObservableCollection<int> buildDurations = new ObservableCollection<int>()
            {
                45, 120, 30, 95, 210
            };

            NotifyCollectionChangedEventHandler handler = (obj, e) =>
            {
                switch (e.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                        if (!(e.NewItems is null))
                        {
                            foreach (var item in e.NewItems)
                            {
                                if(item is int itemValue && itemValue > 100)
                                    Console.WriteLine($"Slow Build ({itemValue})");
                            }
                        }
                        break;
                }
            };

            buildDurations.CollectionChanged += handler;

            buildDurations.Add(150);
            buildDurations.Add(60);

            Console.WriteLine($"\n********** All Build Durations > 100 **********");
            foreach (var duration in buildDurations.Where(d => d > 100).OrderByDescending(d => d))
                Console.WriteLine($"  {duration}");

            buildDurations.CollectionChanged -= handler;
        }

        // Problem 4: Handle Reset and Move/Remove safely in a notification log
        // Given an observable collection of notification messages:
        // attach a handler that logs additions, removals, and full clears clearly,
        // add two messages, clear the collection, and add one final message,
        // and print the resulting message count.
        public static void ObservableCollectionClearAndLifecycleProblemFour()
        {
            ObservableCollection<string> notificationMessages = new ObservableCollection<string>();

            NotifyCollectionChangedEventHandler handler = (obj, e) =>
            {
                switch (e.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                        if (!(e.NewItems is null))
                            Console.WriteLine($"{e.NewItems.Count} Item(s) is added");
                        break;

                    case NotifyCollectionChangedAction.Remove:
                        if (!(e.OldItems is null))
                            Console.WriteLine($"{e.OldItems.Count} Item(s) is Removed");
                        break;

                    case NotifyCollectionChangedAction.Reset:
                        Console.WriteLine("Collection is cleared");
                        break;
                }
            };

            notificationMessages.CollectionChanged += handler;

            Console.WriteLine("**** All Events ****");
            int messageCount = 1;
            notificationMessages.Add($"Message {messageCount++}");
            notificationMessages.Add($"Message {messageCount++}");

            notificationMessages.Clear();
            notificationMessages.Add($"Message {messageCount++}");

            notificationMessages.CollectionChanged -= handler;

            Console.WriteLine("\n**** Final Items In Collection ****");
            foreach(var message in notificationMessages)
                Console.WriteLine(message);

            Console.WriteLine("***********************************");
            Console.WriteLine($"Total Count : {notificationMessages.Count}");
        }

        #endregion
    }
}
