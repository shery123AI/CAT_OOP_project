using System;
using System.Collections.Generic;
using System.Text;

namespace CAT_OOP_project
{
    internal class GroupMatcher
    {
        public (List<StudyGroup> Groups, Dictionary<string, List<string>> UnplacedByStudent) Match(List<Student> students)
        {
            var courseStudents = new Dictionary<string, List<Student>>();

            foreach (var student in students)
            {
                foreach (var course in student.Courses)
                {
                    if (!courseStudents.ContainsKey(course))
                        courseStudents[course] = new List<Student>();
                    courseStudents[course].Add(student);
                }
            }

            var groups = new List<StudyGroup>();
            var unplacedByStudent = new Dictionary<string, List<string>>();
            int groupCounter = 1;

            foreach (var kvp in courseStudents)
            {
                string course = kvp.Key;
                var enrolled = kvp.Value;

                if (enrolled.Count < 3)
                {
                    foreach (var s in enrolled)
                    {
                        if (!unplacedByStudent.ContainsKey(s.Id))
                            unplacedByStudent[s.Id] = new List<string>();
                        unplacedByStudent[s.Id].Add(course);
                    }
                    continue;
                }

                var sizes = SplitIntoValidGroupSizes(enrolled.Count);
                int index = 0;

                foreach (int size in sizes)
                {
                    var memberIds = enrolled.Skip(index).Take(size).Select(s => s.Id).ToList();
                    index += size;
                    groups.Add(new StudyGroup($"G{groupCounter++}", course, memberIds));
                }
            }

            return (groups, unplacedByStudent);
        }

        private List<int> SplitIntoValidGroupSizes(int total)
        {
            int groupCount = Math.Max(1, (int)Math.Ceiling(total / 5.0));
            while (groupCount * 3 > total) groupCount--;

            var sizes = Enumerable.Repeat(total / groupCount, groupCount).ToList();
            int remainder = total % groupCount;
            for (int i = 0; i < remainder; i++)
                sizes[i]++;

            if (sizes.Any(s => s < 3 || s > 5))
            {
                sizes.Clear();
                int rem = total;
                while (rem > 5)
                {
                    if (rem == 6 || rem == 7)
                    {
                        sizes.Add(3);
                        rem -= 3;
                    }
                    else
                    {
                        sizes.Add(4);
                        rem -= 4;
                    }
                }
                if (rem > 0) sizes.Add(rem);
            }

            return sizes;
        }
    }
}
