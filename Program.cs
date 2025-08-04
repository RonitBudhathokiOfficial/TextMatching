using SubtextMatcher.Matchers;
using SubtextMatcher.Models;
using System;
using System.Collections.Generic;

namespace SubtextMatcher
{
    public class Program
    {
        public static void Main()
        {
            bool runAgain;

            do
            {
                Console.Clear();
                string mainText = Prompt("Enter the main text:");
                var subTextInputs = GetSubTextInputs();

                Console.WriteLine("\n--- Matching Results ---");

                ISubtextMatcher matcher = new NaiveSubtextMatcher();

                foreach (var input in subTextInputs)
                {
                    var result = matcher.FindMatches(mainText, input.Subtext!, input.CaseSensitive);
                    Console.WriteLine(result);
                }

                runAgain = AskYesNo("\nDo you want to enter another main text? (Y/N)");
            } while (runAgain);

            Console.WriteLine("Thank you. Exiting.");
        }

        private static string Prompt(string message)
        {
            string? input;
            do
            {
                Console.WriteLine(message);
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    Console.WriteLine("Input cannot be empty. Please try again.");

            } while (string.IsNullOrWhiteSpace(input));

            return input;
        }

        private static List<SubtextInput> GetSubTextInputs()
        {
            var inputs = new List<SubtextInput>();
            bool addMore;

            do
            {
                string subtext = Prompt("Enter a subtext:");
                bool caseSensitive = AskYesNo("Should this subtext match be case sensitive? (Y/N)");

                inputs.Add(new SubtextInput
                {
                    Subtext = subtext,
                    CaseSensitive = caseSensitive
                });

                addMore = AskYesNo("Do you want to add another subtext? (Y/N)");
            } while (addMore);

            return inputs;
        }

        private static bool AskYesNo(string message)
        {
            string? response;
            do
            {
                Console.WriteLine(message);
                response = Console.ReadLine()?.Trim().ToUpper();

                if (response != "Y" && response != "N")
                {
                    Console.WriteLine("Invalid input. Please enter 'Y' or 'N'.");
                }

            } while (response != "Y" && response != "N");

            return response == "Y";
        }
    }
}
