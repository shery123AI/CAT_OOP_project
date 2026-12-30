using System;
using System.Collections.Generic;
using System.Text;

namespace CAT_OOP_project
{
    internal class StudentFileParser
    {
        public List<Student> Parse(string filePath)
        {
            var students = new List<Student>();
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Input file not found: {filePath}");

            foreach (var rawLine in File.ReadAllLines(filePath))
            {
                var line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split('|').Select(p => p.Trim()).ToArray();
                if (parts.Length < 4) continue;

                string id = parts[0];
                string name = parts[1];

                int level = 1;
                var levelPart = parts[2];
                if (levelPart.StartsWith("level=", StringComparison.OrdinalIgnoreCase))
                    int.TryParse(levelPart.Substring("level=".Length).Trim(), out level);

                var courses = new List<string>();
                var coursesPart = parts[3];
                if (coursesPart.StartsWith("courses=", StringComparison.OrdinalIgnoreCase))
                {
                    courses = coursesPart.Substring("courses=".Length)
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(c => c.Trim())
                        .Where(c => !string.IsNullOrEmpty(c))
                        .Distinct()
                        .ToList();
                }

                students.Add(new Student(id, name, level, courses));
            }

            return students;
        }
    }
}
