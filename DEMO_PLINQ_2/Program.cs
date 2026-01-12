using System.Collections.Concurrent;
using System.Diagnostics;

namespace DEMO_PLINQ_2
{
    class Program
    {
        private static bool IsPrime(int number)
        {
            bool result = true;
            if (number < 2)
            {
                result = false;
            }
            for (var divisor = 2; divisor <=Math.Sqrt(number) && result == true; divisor++)
            {
                if (number % divisor == 0)
                {
                    result = false;
                }
            }
            return result;
        }//end IsPrime

        //GetPrimeList returns Prime numbers by using sequential ForEach
        private static IList<int> GetPrimeList(IList<int> numbers) => numbers.Where(n => IsPrime(n)).ToList();

        //GetPrimeListWithParallel returns Prime numbers by using Parallel.ForEach
        private static IList<int> GetPrimeListWithParallel(IList<int> numbers)
        {
            var primeNumbers = new ConcurrentBag<int>();
            Parallel.ForEach(numbers, number =>
            {
                if (IsPrime(number))
                {
                    primeNumbers.Add(number);
                }
            });
            return primeNumbers.ToList();
        }//end GetPrimeListWithParallel

        static void Main()
        {
            //2 million
            var limit = 2_000_000;
            var numbers = Enumerable.Range(1, limit).ToList();

            var watch = Stopwatch.StartNew();
            var primeNumbersFromForeach = GetPrimeList(numbers);
            watch.Stop();

            var watchForParallel = Stopwatch.StartNew();
            var primeNumbersFromParallelForEach = GetPrimeListWithParallel(numbers);
            watchForParallel.Stop();

            Console.WriteLine($"Classical foreach loop | Total prime numbers: {primeNumbersFromForeach.Count}, Time taken: {watch.ElapsedMilliseconds} ms");
            Console.WriteLine($"Parallel.ForEach loop  | Total prime numbers: {primeNumbersFromParallelForEach.Count}, Time taken: {watchForParallel.ElapsedMilliseconds} ms");

            Console.WriteLine("Press any key to exit");
            Console.ReadLine();
        }// end Main
    }// end Program
}
