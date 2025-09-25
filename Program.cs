using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PyramidByggaren_SUT25
    //Izabella Kondili-Sturesson SUT25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int chaos;
            // Ask the user to enter a number, which will become the pyramids height.
            Console.WriteLine("Hej! Välkommen till detta kuliga program där vi bygger en pyramid. Först, ange ett heltal som blir pyramidens höjd: ");
            int maxHeight = int.Parse(Console.ReadLine());

            // Tell the user that we're confirming the chosen height.B
            Console.WriteLine("Du valde höjd: " + maxHeight);

            // Ask the user to choose which keyboard button the program should construct the pyramid with
            Console.WriteLine("Välj ett tecken från tangentbordet för pyramiden: ");

            // * The 'extra credit' allowing the user to choose a button of choice from the keyboard
            char usersChoiceOfButton = Console.ReadKey().KeyChar; // Reads ONE keyboard button
            Console.WriteLine(); // Create a line break after this input from user

            // To draw the pyrmaid row by row
            for (int row = 1; row < maxHeight + 1; row++)
            {
                Console.WriteLine();

                for (int space = 0; space < (maxHeight - row); space++)
                {
                    Console.Write(" ");
                }

                // If the user decides on a keyboard character of choice
                for(int character = 0; character < (chaos = (2 * row -1)); character++)
                {
                    Console.Write(usersChoiceOfButton);
                }

                
             
            }
        }
    }
}
