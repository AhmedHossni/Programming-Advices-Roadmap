using System;
using System.Collections.Generic;
using static Course__22__Data_Structures_Level_2_In_C_Sharp.TreeDS<string>;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    internal class Program
    {
        static void Main(string[] args)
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
