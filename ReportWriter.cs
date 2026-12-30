using System;
using System.Collections.Generic;
using System.Text;

namespace CAT_OOP_project
{
    internal class ReportWriter
    {
        public void WriteGroups(string path, List<StudyGroup> groups)
        {
            var lines = groups.Select(g => $"{g.GroupId} | {g.CourseCode} | {string.Join(", ", g.StudentIds)}");
            File.WriteAllLines(path, lines);
        }

        public void WriteUnplaced(string path, List<Student> students, Dictionary<string, List<string>> unplacedByStudent)
        {
            var lines = new List<string>();
            foreach (var student in students)
            {
                if (unplacedByStudent.TryGetValue(student.Id, out var courses) && courses.Count > 0)
                {
                    lines.Add($"{student.Id} | {student.Name} | {string.Join(", ", courses)}");
                }
            }
            File.WriteAllLines(path, lines);
        }
    }
}
