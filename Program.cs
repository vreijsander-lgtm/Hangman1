using System.ComponentModel.Design;
using System.Globalization;

var list = new List<string>
{
    "acorn", "accordion", "amber", "albatross", "apple", "applejack", "apricot", "aspen",
    "artichoke", "avocado", "balloon", "banyan", "baboon", "barnacle", "beat", "bluejay",
    "blueberry", "blizzard", "boat", "breeze", "bridge", "buttercup", "butterscotch", "butterfly",
    "cabbage", "candle", "caterpillar", "castle", "citrine", "chair", "cherry", "cloud",
    "cobblestone", "cobweb", "comet", "coral", "crown", "crimson", "cumin", "cumulus",
    "dance", "dahlia", "door", "dragon", "dragonfly", "djembe", "dolphin", "dolphinfly",
    "driftwood", "drum", "dune", "dandelion", "drizzle", "desert", "eagle", "eaglewood",
    "echo", "echidna", "ember", "elephant", "emerald", "emperor", "everest", "everglade", "evergreen",
    "fennel", "fiddlehead", "figment", "firefly", "firestorm", "flute", "fountain", "forest", "fresco",
    "galaxy", "galleon", "gazelle", "gitar", "gondola", "gossamer", "gorilla", "grape", "grotto",
    "hammock", "hamburger", "harlequin", "harpoon", "happy", "horizon", "house", "hummingbird", "hurricane",
    "icicle", "igloo", "iguanodon", "indigo", "iris", "jacket", "javelin", "jackfruit", "jackal",
    "jigsaw", "jungle", "junglecat", "kangaroo", "kelp", "kettle", "kiwifruit", "kiwi", "kiwiana",
    "kraken", "labyrinth", "lamp", "lavender", "lemongrass", "lemon", "lemur", "lion", "lotus",
    "marathon", "mariner", "mangrove", "mango", "mangoose", "meadow", "melon", "metal", "mirror", "monsoon",
    "mountain", "mountainous", "nectar", "nectarine", "nightingale", "nightshade", "narwhal", "nectar", "narwhal",
    "nose", "novel", "oasis", "octopus", "obsidian", "ocean", "oceanic", "onyx", "orangutan", "orange",
    "orbit", "origami", "palisade", "panther", "peach", "pebble", "penguin", "piano", "pinecone", "pinnacle",
    "poepie op je hoofd", "planet", "poem", "potion", "pyramid", "quagmire", "quicksand", "quintet", "quiver",
    "quokka", "quartz", "quartzite", "rain", "rainbow", "raptor", "raccoon", "river", "reef", "robin",
    "rocket", "rosewood", "saxophone", "sandstone", "sapphire", "school", "sequoia", "shadow", "song",
    "squid", "station", "sunny", "sword", "snow", "snowflake", "tamarind", "table", "telescope", "tower",
    "trampoline", "tulip", "tropic", "tornado", "umbrella", "umbra", "unicorn", "upland", "valerian",
    "valley", "vanguard", "vineyard", "volcano", "voltage", "vulture", "whale", "whirlpool", "willow",
    "willowisp", "wind", "windmill", "walnut", "walrus", "xenagogue", "xenial", "xenon", "xenops",
    "xylitol", "xylophone", "yam", "yamaha", "yarrow", "yew", "yeti", "yogurt", "zebra", "zealot",
    "zephyr", "zodiac", "zucchini", "Pneumonoultramicroscopicsilicovolcanoconiosis"
};

bool x = true;
while (x == true)
{
    Console.WriteLine("Welcome to Hangman!\nRules: \n1)Only 1 letter the rest doesnt count\n2)Have fun!\nStart?(y/n)");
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