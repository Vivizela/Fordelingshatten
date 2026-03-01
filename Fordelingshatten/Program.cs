namespace Fordelingshatten
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Yes, I think you will go to... " + SortingHatChoose() + "!");
        }

        public enum Houses
        {
            Gryffindor,
            Hufflepuff,
            Ravenclaw,
            Slytherin
        }

        public static Random random = new Random();

        public static Houses SortingHatChoose()
        {
            Houses[] sortingHat = (Houses[])Enum.GetValues(typeof(Houses));

            return sortingHat[random.Next(0,4)];
        }
    }
}
