using System;

namespace Topic_5___If_Statements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int personOne;
            int personTwo;
            int personThree;

            Console.WriteLine("Person One's age: ");
            while (!Int32.TryParse(Console.ReadLine(), out personOne));
            Console.WriteLine();

            Console.WriteLine("Person Two's age: ");
            while (!Int32.TryParse(Console.ReadLine(), out personTwo));
            Console.WriteLine();
            Console.WriteLine("Person Three's age:");
            while (!Int32.TryParse(Console.ReadLine(), out personThree));
            Console.WriteLine();


            // Easy
            if (personOne > personTwo)
            {
               Console.WriteLine("Person One is older than Person Two.");
            }
            if (personThree < personOne)
            {
               Console.WriteLine("Person Three is younger than Person One.");
            }
            if (personTwo == personThree)
            {
                Console.WriteLine("Person Two and Person Three are the same age.");
            }

            // Medium

            if (personTwo < personOne && personTwo < personThree)
            {
                Console.WriteLine("Person 2 is the yougest.");
            }

            if (personOne > personTwo && personTwo > personThree)
            {
                Console.WriteLine("Person 1 is the oldest.");
            }


            //  Medium/Hard

            if(personTwo == personOne ||personTwo == personThree && personTwo != personThree)
            {
                Console.WriteLine("Person 2 is the same age as one other person.");
            }

            if (personOne != personTwo && personOne != personThree)
            {
                Console.WriteLine("No one is the same age as person 1");
            }

            if (personOne == personTwo && personOne == personThree)
            {
                Console.WriteLine(" Everyone is the same age.");
            }

            if (personOne != personTwo && personOne != personThree && personTwo != personThree)
            {
                Console.WriteLine("Everyone is a diffrent age");
            }

            // Challenge

            if (!(personOne == personTwo &&  personOne == personThree) && (personOne == personTwo || personOne == personThree || personTwo == personThree))
            {
                Console.WriteLine("Exactly 2 people are the same age, but not everyone.");
            }
        }
    }
}
