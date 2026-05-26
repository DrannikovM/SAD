using Program.Models.Entities;
using Program.Models.Subjects;

namespace Program.Models.Common
{
    public class GeneralActivictyHandler : ILessonActivityHandler
    {
        public IEnumerable<StudentsGroup> GetEligibleGroups(IEnumerable<StudentsGroup> allGroups)
        {
            return allGroups.Where(g => g.Students.Count >= StudentsGroup.MinStudents);
        }

        public void UpdateAdmissionStatus(StudentsGroup group, Subject subject)
        {
            foreach (var student in group.Students)
            {
                student.HandleAdmissionChange(this, true);
            }
        }
    }
    public class PracticalActivictyHandler : ILessonActivityHandler
    {
        public IEnumerable<StudentsGroup> GetEligibleGroups(IEnumerable<StudentsGroup> allGroups)
        {
            var result = new List<StudentsGroup>();
            foreach (var group in allGroups)
            {
                if (group.Students.Count >= 20)
                    result.AddRange(group.TrySplit());
                else if (group.Students.Count >= StudentsGroup.MinStudents)
                    result.Add(group);
            }
            return result;
        }

        public void UpdateAdmissionStatus(StudentsGroup group, Subject subject)
        {
            foreach (var student in group.Students)
            {
                student.HandleAdmissionChange(this, true);
            }
        }
    }

    public class ExamActivityHandler : ILessonActivityHandler
    {
        public IEnumerable<StudentsGroup> GetEligibleGroups(IEnumerable<StudentsGroup> allGroups)
        {
            return allGroups.Where(g => g.Students.Count >= StudentsGroup.MinStudents);
        }

        public void UpdateAdmissionStatus(StudentsGroup group, Subject subject)
        {
            foreach (var student in group.Students)
            {
                var requirements = subject.RequiredActivities
                    .Where(ra => ra.Key != ActivityType.Exam && ra.Key != ActivityType.Credit)
                    .ToList();

                if (!requirements.Any())
                {
                    student.HandleAdmissionChange(this, true);
                    continue;
                }

                double totalRequired = requirements.Sum(ra => ra.Value);
                double totalSubmitted = 0;

                if (student.Journal?.Records != null &&
                    student.Journal.Records.TryGetValue(subject, out var subjectRecords))
                {
                    foreach (var req in requirements)
                    {
                        if (subjectRecords.TryGetValue(req.Key, out var grades))
                        {
                            totalSubmitted += Math.Min(grades.Count, req.Value);
                        }
                    }
                }
                double progress = (totalSubmitted / totalRequired) * 100;
                student.HandleAdmissionChange(this, progress >= 65);
            }
        }
    }
}
