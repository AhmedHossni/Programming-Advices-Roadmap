using System;
using System.Collections.Generic;
using static Course__22__Data_Structures_Level_2_In_C_Sharp.TreeDS<string>;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TestBinaryTree();
        }

        public static void TestBinaryTree()
        {
            Console.Title = "Test My Binary Tree";
            BinaryTreeDS<string> binaryTreeDS = new BinaryTreeDS<string>();

            binaryTreeDS.Insert("1");
            binaryTreeDS.Insert("2");
            binaryTreeDS.Insert("3");

            binaryTreeDS.Insert("4");
            binaryTreeDS.Insert("5");
            binaryTreeDS.Insert("6");
            binaryTreeDS.Insert("7");

            binaryTreeDS.Insert("8");
            binaryTreeDS.Insert("9");
            binaryTreeDS.Insert("10");
            binaryTreeDS.Insert("11");
            binaryTreeDS.Insert("12");
            binaryTreeDS.Insert("13");
            binaryTreeDS.Insert("14");
            binaryTreeDS.Insert("15");

            binaryTreeDS.Insert("16");
            binaryTreeDS.Insert("17");
            binaryTreeDS.Insert("18");
            binaryTreeDS.Insert("19");
            binaryTreeDS.Insert("20");
            binaryTreeDS.Insert("21");
            binaryTreeDS.Insert("22");
            binaryTreeDS.Insert("23");
            binaryTreeDS.Insert("24");
            binaryTreeDS.Insert("25");
            binaryTreeDS.Insert("26");
            binaryTreeDS.Insert("27");
            binaryTreeDS.Insert("28");
            binaryTreeDS.Insert("29");
            binaryTreeDS.Insert("30");
            binaryTreeDS.Insert("31");

            binaryTreeDS.PrintBinaryTree();

            Console.WriteLine("\n*******************************************");
            Console.WriteLine("Pre-order Traversal :-");
            binaryTreeDS.PreOrderTraversal();

            Console.WriteLine("\n*******************************************");
            Console.WriteLine("Post-order Traversal :-");
            binaryTreeDS.PostOrderTraversal();
            Console.WriteLine("\n*******************************************");
            Console.WriteLine("In-Order Traversal :-");
            binaryTreeDS.InOrderTraversal();

            Console.ReadKey();
        }

        public static void TestGeneralTreeDS()
        {
            Action<List<TreeNode>> AddChildren = (children) => {
                children.Add(new TreeNode("Technical Skills", (tSkills) => {
                    tSkills.Add(new TreeNode("Databases", (dbSkills) => {
                        dbSkills.Add(new TreeNode("Microsoft SQL Server"));
                        dbSkills.Add(new TreeNode("Relational Database Design"));
                    }));

                    tSkills.Add(new TreeNode("Core Concepts", (ccSkills) => {
                        ccSkills.Add(new TreeNode("Data Structures & Algorithms"));
                        ccSkills.Add(new TreeNode("Problem-Solving"));
                    }));

                    tSkills.Add(new TreeNode("Languages", (languagesSkills) => {
                        languagesSkills.Add(new TreeNode("C#"));
                        languagesSkills.Add(new TreeNode("C++"));
                        languagesSkills.Add(new TreeNode("T-SQL"));
                    }));
                }));

                children.Add(new TreeNode("Soft Skills", (sSkills) => {
                    sSkills.Add(new TreeNode("Effective Communication"));
                    sSkills.Add(new TreeNode("Teamwork & Collaboration"));
                    sSkills.Add(new TreeNode("Time & Self-Management"));
                }));
            };

            TreeNode rootNode = new TreeNode("Skills", AddChildren);

            TreeDS<string> mySkills = new TreeDS<string>(rootNode);

            mySkills.PrintTree("- ");

            Console.WriteLine("\n****************************************");
            string valueToSearchFor = "Teamwork & Collaboration";
            if (mySkills.Find(valueToSearchFor) is null)
                Console.WriteLine($"Value ({valueToSearchFor}) is not found :(");
            else
                Console.WriteLine($"Value ({valueToSearchFor}) is found :)");

            Console.ReadKey();
        }

    }
}
