
namespace Akvelon_Coding_Task
{
    public class Program
    {
        
        public static void Main(string[] args)
        {
            string s =
                "Mary had a little lamb\n" +
                "Little lamb, little lamb\n" +
                "Mary had a little lamb\n" +
                "It's fleece was white as snow";

            Output res = FizzBuzzDetector.getOverlappings(s);
            Console.WriteLine(res.Result);
            Console.WriteLine(res.Count);
        }
    }
}
