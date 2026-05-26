using Program.Models.Entities;

namespace Program.Models.Common
{
    public static class ActivityHandlerFactory
    {
        public static ILessonActivityHandler GetHandler(ActivityType activity)
        {
            return activity switch
            {
                ActivityType.PracticalWork => new PracticalActivictyHandler(),
                ActivityType.MTW => new ExamActivityHandler(),
                ActivityType.Exam => new ExamActivityHandler(),
                ActivityType.Credit => new ExamActivityHandler(),
                _ => new GeneralActivictyHandler()
            };
        }
    }
}
