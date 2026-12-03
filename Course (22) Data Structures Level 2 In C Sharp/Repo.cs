using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course__22__Data_Structures_Level_2_In_C_Sharp
{
    public static class Repo
    {
        public class Person
        {
            public string Name { get; set; }
            public int Age { get; set; }

            public Person(string name, int age)
            {
                Name = name;
                Age = age;
            }
        }

        // Helper method returning a sample list of Person objects
        public static List<Person> GetPeople()
        {
            return new List<Person>
            {
                new Person("Omar", 22),
                new Person("Salma", 34),
                new Person("Karim", 28),
                new Person("Nadia", 41),
                new Person("Tarek", 19),
                new Person("Mona", 30),
                new Person("Youssef", 26),
                new Person("Laila", 37)
            };
        }
    }
}
