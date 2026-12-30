using System;
using System.IO;

namespace StudyGroupMatcher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string baseDir = Directory.GetCurrentDirectory();
            string inputPath = args.Length > 0 ? args[0] : Path.Combine(baseDir, "students.txt");
            string groupsPath = Path.Combine(baseDir, "groups.txt");
            string unplacedPath = Path.Combine(baseDir, "unplaced.txt");

            var parser = new StudentFileParser();
            var matcher = new GroupMatcher();
            var writer = new ReportWriter();

            var students = parser.Parse(inputPath);
            var (groups, unplaced) = matcher.Match(students);

            writer.WriteGroups(groupsPath, groups);
            writer.WriteUnplaced(unplacedPath, students, unplaced);

            Console.WriteLine($"Done. Created {groups.Count} groups and {unplaced.Count} unplaced student entries.");
        }
    }
}