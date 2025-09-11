namespace ClassRoom
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Tool[] toolCatalog = new Tool[]
            {
                new Tool {Name = "C#", Difficulty = 15,Description = "Basic Programing"},
                new Tool {Name = "Git", Description = "Source control", Difficulty = 10},
                new Tool {Name = "SQL", Difficulty = 15, Description = "Relation database"},
                new Tool {Name = "Debugging", Description = "Solve problems", Difficulty = 15},
                new Tool {Name = "Javascript", Description = "Poop", Difficulty = 12}

             };

            List<Student> studentList = new List<Student>
            {
                new Student {Name = "Linda", IsPresent = false, ProgramingLevel = 0, ToolsList = new List<Tool>()},
                new Student {Name = "Emma", IsPresent = false, ProgramingLevel = 0, ToolsList = new List<Tool>()},
                new Student {Name = "Robin", IsPresent = false, ProgramingLevel = 0, ToolsList = new List<Tool>()},
                new Student {Name = "Sebastian", IsPresent = false, ProgramingLevel = 0, ToolsList = new List<Tool>()},
                new Student {Name = "Alina", IsPresent = false, ProgramingLevel = 0, ToolsList = new List<Tool>()}

            };



            bool isRunning = true;


            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("\n=== KlASSRUMSIMULATORN ===");
                Console.WriteLine("[1] Add student");
                Console.WriteLine("[2] Take attendence");
                Console.WriteLine("[3] Run lecture (Choos tool)");
                Console.WriteLine("[4] Show Student List");
                Console.WriteLine("[5] Show individual details");
                Console.WriteLine("[6] Resete attendenc list");
                Console.WriteLine("[7] Exit program\n");

                Console.Write("Option: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        ClassRoomHelper.AddStudent(studentList);
                        break;
                    case 2:
                        ClassRoomHelper.TakeAttendence(studentList);
                        break;
                    case 3:
                        ClassRoomHelper.RunLesson(studentList, toolCatalog);
                        break;
                    case 4:
                        ClassRoomHelper.ShowStudentList(studentList);
                        break;
                    case 5:
                        ClassRoomHelper.ShowStudentDetails(studentList);
                        break;
                    case 6:
                        ClassRoomHelper.ReseteAttendenc(studentList);
                        break;
                    case 7:
                        isRunning = false;
                        Console.WriteLine("You exit the program");
                        break;

                    default:
                        break;
                }


            }


        }
    }
}
