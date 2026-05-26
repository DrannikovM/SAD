namespace Program.Models.Common
{
    public enum ActivityType
    {
        Lecture,
        LabWork,
        CourseWork,
        MTW,            // modular test work
        Exam,
        PracticalWork,
        Credit,
        Reading,
        WritingTests,
        Speaking
    }
    public enum EquipmentType
    {
        PC,
        Laptop,
        AudioSystem
    }
    public enum RoomType
    {
        LectureHall,
        ComputerClass
    }
    public enum SelectionFilter
    {
        All,
        Owned,
        Missing
    };
    public enum GradeStatus
    {
        NotAttended,
        Passed,
        Failed
    }
}
