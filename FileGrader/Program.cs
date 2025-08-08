using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileGrader
{
    internal class Program
    {
        public class Student
        {
            public int Id { get; }
            public string FullName { get; }
            public int Score { get; }

            public Student(int id, string fullName, int score)
            {
                Id = id;
                FullName = fullName;
                Score = score;
            }

            public string GetGrade()
            {
                return Score switch
                {
                    >= 80 and <= 100 => "A",
                    >= 70 and < 80 => "B",
                    >= 60 and < 70 => "C",
                    >= 50 and < 60 => "D",
                    _ => "F"
                };
            }
        }

        public class InvalidScoreFormatException : Exception
        {
            public InvalidScoreFormatException(string message) : base(message) { }
        }

        public class MissingFieldException : Exception
        {
            public MissingFieldException(string message) : base(message) { }
        }

        public class StudentResultProcessor
        {
            public List<Student> ReadStudentsFromFile(string inputFilePath)
            {
                var students = new List<Student>();
                int lineNumber = 0;

                try
                {
                    using var reader = new StreamReader(inputFilePath);
                    while (!reader.EndOfStream)
                    {
                        lineNumber++;
                        var line = reader.ReadLine();
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var fields = line.Split(',');
                        if (fields.Length < 3)
                            throw new MissingFieldException($"Line {lineNumber}: Missing fields. Expected 3, got {fields.Length}");

                        if (!int.TryParse(fields[0].Trim(), out int id))
                            throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid ID format");

                        if (!int.TryParse(fields[2].Trim(), out int score))
                            throw new InvalidScoreFormatException($"Line {lineNumber}: Invalid score format");

                        students.Add(new Student(id, fields[1].Trim(), score));
                    }
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Error: Input file not found");
                    throw;
                }

                return students;
            }

            public void WriteReportToFile(List<Student> students, string outputFilePath)
            {
                using var writer = new StreamWriter(outputFilePath);
                foreach (var student in students)
                {
                    writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
                }
            }
        }
        static void Main(string[] args)
        {
            const string inputFile = "students.txt";
            const string outputFile = "report.txt";

            // Create sample input file
            File.WriteAllText(inputFile,
                "101, John Doe, 85\n" +
                "102, Jane Smith, 72\n" +
                "103, Alex Johnson, 65\n" +
                "104, Sarah Williams, 92\n" +
                "105, Mike Brown, 58");
            var proc = new StudentResultProcessor();

            try
            {
                var students = proc.ReadStudentsFromFile(inputFile);
                proc.WriteReportToFile(students, outputFile);

                Console.WriteLine("\n--- GRADING REPORT ---");
                Console.WriteLine(File.ReadAllText(outputFile));
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"File error: {ex.Message}");
            }
            catch (MissingFieldException ex)
            {
                Console.WriteLine($"Data error: {ex.Message}");
            }
            catch (InvalidScoreFormatException ex)
            {
                Console.WriteLine($"Score error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}
