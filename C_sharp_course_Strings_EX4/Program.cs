namespace C_sharp_course_Strings_EX4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a few words separated by a space: ");
            var input = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(input))
                return;

            var output = "";
            foreach (var word in input.Split(" "))
            {
                var namePascaalCase = char.ToUpper(word[0]) + word.ToLower().Substring(1);
                output += namePascaalCase;
            }
            Console.WriteLine(output);

        }
    }
}
