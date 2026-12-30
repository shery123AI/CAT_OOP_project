using System;
using System.Collections.Generic;
using System.Text;

namespace CAT_OOP_project
{
    internal class StudyGroup
    {
        public string GroupId { get; }
        public string CourseCode { get; }
        public List<string> StudentIds { get; }

        public StudyGroup(string groupId, string courseCode, List<string> studentIds)
        {
            GroupId = groupId;
            CourseCode = courseCode;
            StudentIds = studentIds;
        }
    }
}
