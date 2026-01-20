using System;

namespace HomeWork7.Services
{
    public class RandomNumberService
    {
        public int Number { get; }
        
        public RandomNumberService()
        {
            var random = new Random();
            Number = random.Next(1, 101); // Generates a number between 1 and 100 inclusive
        }
    }
}