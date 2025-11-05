using System.ComponentModel.Design;
using System.Globalization;

var list = new List<string>
{
    "Nugget" , "Pneumonoultramicroscopicsilicovolcanoconiosis" , "Walter" , "Spiderman", "Batman","Printer", "Developer", "Computer"
    ,"Explosion", "Error", "Google", "Monitor", "USB","Hardware", "Software", "MEGAKNIGHT","Data", "Moederbord", "Graphics card", "Boat", "Vliegtuig",
    "Brandweer", "Laptop", "Kat", "ForkNight", "Toren", "Bulbasaur", "Toetsenbord", "Ceruledge", "Gengar", "Venusaur", "Charizard","Charmander","Charmeleon",
    "Badeend", "Digibord", "Arcade", "Furnace", "Keuken", "Pan","Aansprakelijkheidswaardevaststellingsveranderingen","kindercarnavalsoptochtvoorbereidingswerkzaamhedencomitéleden",
    "Methionylthreonylthreonylglutaminylalanylprolylthreonylphenylalanylvalylphenylalanylglutaminylglycylserylglutaminylserylisoleucylglutamylthreonylleucylglycylalanylglutaminylglutamylserylleucylphenylalanylvalylarginylglutaminylthreonylthreonylglutaminylalanylprolylthreonylphenylalanylvalylphenylalanylglutaminylglycylserylglutaminylserylisoleucylglutamylthreonylleucylglycylalanylglutaminylglutamylserylleucylphenylalanylvalylarginylglutaminylthreonylthreonylglutaminylalanylprolylthreonylphenylalanylvalylphenylalanylglutaminylglycylserylglutaminylserylisoleucylglutamylthreonylleucylglycylalanylglutaminylglutamylserylleucylphenylalanylvalylarginylglutaminylthreonylthreonylglutaminylalanylprolylthreonylphenylalanylvalylphenylalanylglutaminylglycylserylglutaminylserylisoleucylglutamylthreonylleucylglycylalanylglutaminylglutamylserylleucylphenylalanylvalylarginylglutaminylthreonylthreonylglutaminylalanylprolylthreonylphenylalanylvalylphenylalanylglutaminylglycylserylglutaminylserylisoleucylglutamylthreonylleucylglycylalanylglutaminylglutamylserylleucylphenylalanylvalylarginylglutaminylthreonylthreonylglutaminylalanylprolylthreonylphenylalanylvalylphenylalanylglutaminylglycylserylglutaminylserylisoleucylglutamylthreonylleucylglycylalanylglutaminylglutamylserylleucylphenylalanylvalylarginylglutaminylthreonylthreonylglutaminylalanylprolylthreonylphenylalanylvalylphenylalanylglutaminylglycylserylglutaminylserylisoleucylglutamylthreonylleucylglycylalanylglutaminylglutamylserylleucylphenylalanylvalylarginylglutaminylthreonylthreonylglutaminylalanylprolylthreonylphenylalanylvalylphenylalanylglutaminylglycylserylglutaminylserylisoleucylglutamylthreonylleucylglycylalanylglutaminylglutamylserylleucylphenylalanylvalylarginyl",
    "Zonnestraal", "Zwaard", "Schild","Pizza", "Muis","Muismat","Deur", "Water", "Eend","Console.WriteLine('')","print('')", "Chatgpt", "Draak", "Pancakes", "Monkey","Waddle dee", "Debugging","PacMan", "Hangman", "Pokeball"
    , "Portal", "Multiverse", "Nightmare", "Castle", "Hell", "Cd", "Skibidi", "R2D2", "Skills", "Pinguin", "Diglett"
};

bool x = true;
while (x == true)
{
    Console.WriteLine("Welcome to Hangman!\nRules: \n1)Only 1 letter the rest doesnt count\n2)Have fun!(Note: There may be numbers)\nStart?(y/n)");
    string start = Console.ReadLine();
    if (start == "y")
    {
        Console.WriteLine("How many tries?: \n");
        string attempts1 = Console.ReadLine();
        int attempts = int.Parse(attempts1);
        var random = new Random();
        int index = random.Next(list.Count);
        string randomWord = list[index];
        int letterCount = randomWord.Length;
        char[] display = new char[letterCount];
        Console.WriteLine($"There are: {letterCount} letters in the word! Good luck!\n");
        for (int i = 0; i < display.Length; i++)
        {
            display[i] = '_';
        }
        Console.WriteLine(string.Join(" ", display));
        bool correctguess = false;
        while (attempts > 0 && display.Contains('_'))
        {
            Console.WriteLine($"You have: {attempts} attempts left!\n");
            String input = Console.ReadLine().ToUpper();
            for (int i = 0; i < randomWord.Length; i++)
            {
                char guess = input[0];
                if (char.ToUpper(randomWord[i]) == guess)
                {
                    display[i] = randomWord[i];
                    correctguess = true;
                }
            }
            if (!correctguess)
            {
                attempts--;
                Console.WriteLine($"Wrong Attempts left: {attempts}");
            }
            else
            {
                correctguess = false;
            }
            Console.WriteLine(string.Join(" ", display));
        }
        if (!display.Contains('_'))
        {

            Console.WriteLine("You won!");
        }
        else
        {
            Console.WriteLine($"You lost the word was: {randomWord}");
        }
        bool r = true;
        while (r)
        {
            Console.WriteLine("Again?(y/n)");
            string again = Console.ReadLine();
            if (again == "y")
            {
                r = false;
            }
            else if (again == "n")
            {
                x = false;
                r = false;
            }
            else
            {
                Console.WriteLine("Wrong input try again (y/n)");
            }
        }
    }
    else if (start == "n")
    {
        x = false;
    }
    else
    {
        Console.WriteLine("Try Again");
    }
}
Console.WriteLine("You stopped the program");