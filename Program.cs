using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqLambdaExample
{
    public class Student
    {
        public string Name { get; set; }
        public int Grade { get; set; }
    }

    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
            {
                new Student { Name = "Aviv", Grade = 85 },
                new Student { Name = "Danny", Grade = 72 },
                new Student { Name = "Sarah", Grade = 95 },
                new Student { Name = "Michal", Grade = 60 },
                new Student { Name = "Yossi", Grade = 55 },
                new Student { Name = "Noa", Grade = 78 },
                new Student { Name = "Liam", Grade = 91 },
                new Student { Name = "Eyal", Grade = 88 },
                new Student { Name = "Dana", Grade = 66 },
                new Student { Name = "Shira", Grade = 99 },
                new Student { Name = "Ori", Grade = 70 },
                new Student { Name = "Daniel", Grade = 82 },
                new Student { Name = "Tamar", Grade = 90 },
                new Student { Name = "Liran", Grade = 59 },
                new Student { Name = "Alon", Grade = 74 }
            };

            
            var goodStudents = students.Where(s => s.Grade > 70).ToList();
            Console.WriteLine("Students with grade above 70:");
            goodStudents.ForEach(s => Console.WriteLine(s.Name));

            var nameWithD = students.Find(s => s.Name.StartsWith("D"))?.Name;
            Console.WriteLine($"\nFirst student with name starting with 'D': {nameWithD}");

            int totalGrades = students.Sum(s => s.Grade);
            Console.WriteLine($"\nTotal of all grades: {totalGrades}");

            var studentNames = students.Select(s => s.Name).ToList();
            Console.WriteLine("\nStudent names:");
            studentNames.ForEach(Console.WriteLine);

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 8 };
            var evenNumbers = numbers.FindAll(n => n % 2 == 0);
            Console.WriteLine("\nEven numbers:");
            evenNumbers.ForEach(Console.WriteLine);

            List<Product> products = new List<Product>
            {
                new Product { Name = "Product A", Price = 120 },
                new Product { Name = "Product B", Price = 90 },
                new Product { Name = "Product C", Price = 150 }
            };
            var expensiveProducts = products.Where(p => p.Price > 100).ToList();
            Console.WriteLine("\nProducts with price above 100:");
            expensiveProducts.ForEach(p => Console.WriteLine(p.Name));

            Console.WriteLine("\nAll student names:");
            students.ForEach(s => Console.WriteLine(s.Name));

            var nameLengths = studentNames.Select(name => name.Length).ToList();
            Console.WriteLine("\nLength of each name:");
            nameLengths.ForEach(Console.WriteLine);

            List<int> nums = new List<int> { -3, -1, 0, 2, -7 };
            var negatives = nums.Where(n => n < 0).ToList();
            Console.WriteLine("\nNegative numbers:");
            negatives.ForEach(Console.WriteLine);

            var topStudent = students.OrderByDescending(s => s.Grade).FirstOrDefault();
            Console.WriteLine($"\nTop student: {topStudent.Name}, Grade: {topStudent.Grade}");

            double avg = students.Average(s => s.Grade);
            Console.WriteLine($"\nAverage grade: {avg:F2}");

            
            var studentsWithL = students.Where(s => s.Name.Contains("l", StringComparison.OrdinalIgnoreCase)).ToList();
            Console.WriteLine("\nStudents with 'L' in their name:");
            studentsWithL.ForEach(s => Console.WriteLine(s.Name));

            
            var aNamesLengths = students
                .Where(s => s.Name.StartsWith("A"))
                .Select(s => s.Name.Length)
                .ToList();
            Console.WriteLine("\nLengths of names starting with 'A':");
            aNamesLengths.ForEach(Console.WriteLine);

            
            var divisibleBy3 = numbers.Where(n => n % 3 == 0).ToList();
            Console.WriteLine("\nNumbers divisible by 3:");
            divisibleBy3.ForEach(Console.WriteLine);

            
            int sum = numbers.Sum();
            Console.WriteLine($"\nSum of numbers: {sum}");

            var doubled = numbers.Select(n => n * 2).ToList();
            Console.WriteLine("\nNumbers doubled:");
            doubled.ForEach(Console.WriteLine);

            
            List<string> phoneNumbers = new List<string>
            {
                "048765432", "0523456789", "036543210", "0541234567"
            };
            var firstPhone = phoneNumbers.Find(p => p.StartsWith("05"));
            Console.WriteLine($"\nFirst phone number starting with '05': {firstPhone}");

            
            decimal totalPrice = products.Sum(p => p.Price);
            Console.WriteLine($"\nTotal product prices: {totalPrice}");

            
            var cheapestProduct = products.OrderBy(p => p.Price).FirstOrDefault()?.Name;
            Console.WriteLine($"Cheapest product: {cheapestProduct}");

            var longName = products.Find(p => p.Name.Length > 5)?.Name;
            Console.WriteLine($"First product name longer than 5 characters: {longName}");
        }
    }
}
