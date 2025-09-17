namespace Labb_4_Felsökning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //case 1
            //else if statment was incorrectly spaced, and fixed a missing semicolon

            //int number = 2;

            //if (number > 3)
            //{
            //    Console.WriteLine("Talet är större än tre"); //<--
            //}
            //else if(number < 3) //<--
            //{
            //    Console.WriteLine("Talet är mindre än tre");
            //}

            //case 2
            //changed so that it goes to 100 insted of being less than 100 and stopping in 99

            //for (int i = 1; i <= 100; i++)
            //{
            //    Console.WriteLine(i);
            //}

            //case 3
            //fixed the for loops by doing i++ and j++ so that with every iteration it adds 1 otherwise the for loop breaks

            //for (int i = 1; i <= 5; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write(j + " ");
            //    }
            //    Console.WriteLine();
            //}

            //case 4
            //this wont work because you need something for the console.write to print out otherwise it breaks

            //int i = 1;
            //while (i <= 5)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*");
            //    }

            //    Console.WriteLine();
            //    i++;
            //}

            //case 5
            //The switch case does work its just that case 1 didnt have any code to execute so it went to case 2

            //int i = 1;

            //switch (i)
            //{
            //    case 1:
            //        Console.WriteLine("");
            //        break;
            //    case 2:
            //        Console.WriteLine("Two");
            //        break;
            //    default:
            //        Console.WriteLine("Other");
            //        break;
            //}

            //case 6
            //the if statment was constucted wrong its trying to assign int i to be 5 but it cant you need == for the compare two values

            //int i = 10;

            //if (i == 5)
            //{
            //    Console.WriteLine("i är 5");
            //}
        }
    }
}
