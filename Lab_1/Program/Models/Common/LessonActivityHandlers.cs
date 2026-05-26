using Program.Models.Entities;
using Program.Models.Subjects;

namespace Program.Models.Common
{
    public class GeneralActivictyHandler : ILessonActivityHandler { }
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
    }
    public class ExamActivityHandler : ILessonActivityHandler
    {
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
                            // if for some reason student have more grades than needed
                            // we use expected amount in totalSubmitted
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
