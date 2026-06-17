using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleUI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// Building a "house" from the blueprint
            //PersonModel person = new PersonModel();
            //person.firstName = "Tim";

            //// Building another one from the same blueprint (saving multiple instances of data)
            //PersonModel secondPerson = new PersonModel();
            //secondPerson.firstName = "Sue";

            //Console.WriteLine(person.firstName);
            //Console.WriteLine(secondPerson.firstName);

            //____________________________________________
            //List<PersonModel> people = new List<PersonModel>(); // list of people (same like list of string, int,.. but it's from our own model

            //// Variable holds the street address
            //PersonModel person = new PersonModel();
            //person.firstName = "Neven";
            //people.Add(person);

            //person = new PersonModel(); // Building a new house, but at a different address
            //person.firstName = "Sue";
            //people.Add(person);

            //// We can keep on adding new people without overwriting the data

            //foreach (PersonModel p in people)
            //{
            //    Console.WriteLine(p.firstName);
            //}

            List<PersonModel> people = new List<PersonModel>();
            string firstName = "";

            do
            {
                Console.Write("What is your first name (or type exit to stop): ");
                firstName = Console.ReadLine();

                Console.Write("What is your last name (or type exit to stop): ");
                string lastName = Console.ReadLine();

                if (firstName.ToLower() != "exit")
                {
                    PersonModel person = new PersonModel();
                    person.FirstName = firstName;
                    person.LastName = lastName;
                    people.Add(person);
                }
            } while (firstName.ToLower() != "exit");

            foreach (PersonModel p in people)
            {
                ProcessPerson.GreetPerson(p);
            }

            Console.ReadLine();
        }
    }
}
