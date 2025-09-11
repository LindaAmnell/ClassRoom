namespace ClassRoom
{
    public class ClassRoomHelper
    {
        //case 1
        public static void AddStudent(List<Student> student)
        {

            Console.Write("Enter students name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter start level: ");
            int levle = int.Parse(Console.ReadLine());

            Student addStudent = new Student
            {
                Name = name,
                ProgramingLevel = levle,
                IsPresent = false,
                ToolsList = new List<Tool>()
            };

            student.Add(addStudent);
            Console.WriteLine("");
            Console.WriteLine($"Student {name} was added to the list, press any key to continue\n");
            Console.ReadKey();

        }

        //case 2
        public static void TakeAttendence(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students in the list");
                return;
            }


            for (int i = 0; i < students.Count; i++)
            {
                var s = students[i];
                Console.WriteLine($"{i + 1}. {s.Name} is here :");
                string respons = Console.ReadLine().ToLower();
                students[i].IsPresent = (respons == "yes");

            }

            Console.WriteLine("Attendace updated, press any key to continue");
            Console.ReadKey();
        }

        //case 3 
        public static void RunLesson(List<Student> students, Tool[] toolList)
        {

            if (students.Count == 0)
            {
                Console.WriteLine("No students in the list, press any key to continue");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Choose todays topic: ");
            for (int i = 0; i < toolList.Length; i++)
            {
                Tool t = toolList[i];
                Console.WriteLine($" [{i + 1}]. {t.Name} {t.Difficulty} - {t.Description}");

            }
            Console.Write($"Choose number 1- {toolList.Length} ");
            int choice = int.Parse(Console.ReadLine());

            Tool choosenTool = toolList[choice - 1];
            int level = 5;
            int presentCount = 0;

            foreach (Student s in students)
            {
                if (s.IsPresent)
                {
                    presentCount++;
                    s.ProgramingLevel += level;
                    s.LearnTool(choosenTool);
                }
            }
            if (presentCount > 0)
            {
                Console.WriteLine($"Lecture i finished in {choosenTool.Name}, {presentCount} taught. All attended students have been updated. ");
            }
            else
            {
                Console.WriteLine("No students attended");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        //case 4
        public static void ShowStudentList(List<Student> students)
        {

            if (students.Count == 0)
            {
                Console.WriteLine("No students in the list");
                return;
            }
            Console.WriteLine("=== CLASSLIST ===");
            for (int i = 0; i < students.Count; i++)
            {
                var s = students[i];
                Console.WriteLine($"{i + 1}. {s.Name} | level: {s.ProgramingLevel} | present: {s.IsPresent}");

            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        //case 5 
        public static void ShowStudentDetails(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students in list, press any key to continue");
                Console.ReadKey();
                return;
            }
            for (int i = 0; i < students.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {students[i].Name}");
            }

            Console.WriteLine($"Choose student [{students.Count}]: ");
            int pick = int.Parse(Console.ReadLine());

            Student s = students[pick - 1];
            Console.WriteLine($"=== student details ===");
            Console.WriteLine($"Name: {s.Name} ");
            Console.WriteLine($"Programing level: {s.ProgramingLevel}/100");
            Console.WriteLine("Tools:");
            if (s.ToolsList.Count == 0)
            {
                Console.WriteLine("No tools yet");
            }
            else
            {
                foreach (Tool t in s.ToolsList)
                {
                    Console.WriteLine($" - {t.Name} | (Difficulty: {t.Difficulty} | Description: {t.Description})");
                }

            }

            Console.WriteLine("===============");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        //case 6
        public static void ReseteAttendenc(List<Student> students)
        {
            foreach (Student s in students)
            {
                s.IsPresent = false;
            }
            Console.WriteLine("Attendence was reset, press any key to continue");
            Console.ReadKey();
        }



    }


}
