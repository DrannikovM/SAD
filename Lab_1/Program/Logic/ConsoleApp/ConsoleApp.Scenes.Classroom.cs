using Program.Models.Common;
using Program.Models.Entities;

namespace Program.Logic.ConsoleApp
{
    public partial class ConsoleApp
    {
        public Scene ShowClassroomMenu()
        {
            UpdatePath("Classroom menu");
            string context =
                "Choose an option:\n" +
                "0. Back\n" +
                "1. View all classrooms\n" +
                "2. Create a classroom (manual)\n" +
                "3. Generate classrooms\n" +
                "4. Remove a classroom";

            ShowScene(context);
            int choice = RequestInt();
            switch (choice)
            {
                case 0: return Scene.Main;
                case 1: ShowClassroomList(); return Scene.Classroom;
                case 2: CreateClassroomFlow(); return Scene.Classroom;
                case 3: ClassroomGeneratorFlow(); return Scene.Classroom;
                case 4: RemoveClassroomFlow(); return Scene.Classroom;
                default: return Scene.Classroom;
            }
        }
        public void ShowClassroomList()
        {
            SelectionFlow(
                "Classroom list",
                _manager.Classrooms,
                ShowClassroomInfo,
                c => $"{c.Id} {c.Type}",
                c => c.GetStatus()
                );
        }
        public void RemoveClassroomFlow()
        {
            SelectionFlow(
                "Removing classroom",
                _manager.Classrooms,
                r => RemoveEntity(
                    r,
                    _manager.Classrooms,
                    r => $"{r.Id} {r.Type}",
                    r => r.ToString()),
                r => r.GetName(),
                r => r.GetStatus()
                );
        }
        public void ShowClassroomInfo(Classroom room)
        {
            UpdatePath("Classroom details");
            while (true)
            {
                string sceneContext =
                    "0. Back\n" +
                    "1. Add item\n" +
                    "2. Remove item\n" +
                    "3. Change room type\n" +
                    "4. Remove classroom\n" +
                    "=======Info:=======\n" +
                    room.ToString();

                ShowScene(sceneContext);
                int choice = RequestInt();
                switch (choice)
                {
                    case 0: return;
                    case 1: PromptAddItem(room); break;
                    case 2: PromptRemoveItem(room); break;
                    case 3: PromptChangeRoomType(room); break;
                    case 4:
                        if (RemoveEntity(
                            room,
                            _manager.Classrooms,
                            r => $"{r.Id} {r.Type}",
                            r => r.ToString())
                            ) return;
                        break;
                    default: break;
                }
            }
        }
        public void CreateClassroomFlow()
        {
            UpdatePath("Creating classroom");

            Classroom newRoom = DataInitializer.CreateClassroom();
            newRoom.OnDataChanged += () => ShowScene(newRoom.ToString());

            ShowScene(newRoom.ToString());

            var answer = RequestString(
                "Would you like to change type of classtoom? (y/n):",
                s => s.ToLower() == "y" || s.ToLower() == "n"
                );
            if (answer.ToLower() == "y")
            {
                PromptChangeRoomType(newRoom);
            }
            ShowScene(newRoom.ToString());

            answer = RequestString(
                "Would you like to add some stuff ? (y / n) :",
                s => s.ToLower() == "y" || s.ToLower() == "n"
                );
            if (answer.ToLower() == "y")
            {
                while (true)
                {
                    if (!PromptAddItem(newRoom)) break;
                }
            }
            ShowScene(newRoom.ToString());

            newRoom.OnDataChanged -= () => ShowScene(newRoom.ToString());
            _manager.Classrooms.Add(newRoom);
            ShowMessage("Classroom created successfully! Press any key...");
        }
        public void ClassroomGeneratorFlow()
        {
            UpdatePath("Classrooms generation");
            ShowScene();

            var rooms = DataInitializer.GenerateClassrooms();

            if (rooms != null && rooms.Count > 0)
            {
                _manager.Classrooms.AddRange(rooms);
                Console.WriteLine("Following rooms are generated successfully:");
                foreach (var room in rooms)
                {
                    Console.WriteLine(room.ToString());
                }
                ShowMessage("Press any key to continue...");
            }
        }
        public void PromptChangeRoomType(Classroom room)
        {
            var allTypes = Enum.GetValues<RoomType>();
            while (true)
            {
                var availableTypes = allTypes.Where(t => t != room.Type);
                var selectedType = GetItemFromEnum(availableTypes);
                if (selectedType != null) room.Type = selectedType.Value;
                break;
            }
        }
    }
}
