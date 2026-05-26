namespace Program.Logic.ConsoleApp
{
    public partial class ConsoleApp
    {
        public Scene ShowMainMenu()
        {
            _pathNodes.Clear();
            UpdatePath("Main menu");
            string sceneContext =
                "Chose an option:\n" +
                "0. Exit\n" +
                "1. Lessons menu\n" +
                "2. Teachers menu\n" +
                "3. Groups menu\n" +
                "4. Classrooms menu";
            ShowScene(sceneContext);
            int choice = RequestInt();
            switch (choice)
            {
                case 0: return Scene.Exit;
                case 1: return Scene.Lesson;
                case 2: return Scene.Teacher;
                case 3: return Scene.Group;
                case 4: return Scene.Classroom;
                default: return Scene.Main;
            }
        }
    }
}
