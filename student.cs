using System;
using System.Collections.Generic;
using System.Text;

namespace CAT_OOP_project
{
    internal class student
    {
        public string Id { get; }
        public string Name { get; }
        public int Level { get; }
        public List<string> Courses { get; }

        public Student(string id, string name, int level, List<string> courses)
        {
            Id = id;
            Name = name;
            Level = level;
            Courses = courses;
        }
    }
}
