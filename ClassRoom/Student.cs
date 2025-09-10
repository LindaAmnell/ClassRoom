namespace ClassRoom
{
    public class Student
    {


        public string Name;
        public int ProgramingLevel;
        public bool IsPresent;
        public List<Tool> ToolsList;


        public void LearnTool(Tool tool)
        {
            bool alreadyLearnd = false;

            foreach (Tool t in ToolsList)
            {
                if (t.Name == tool.Name)
                {
                    alreadyLearnd = true;
                    break;
                }
            }
            if (!alreadyLearnd)
            {
                ToolsList.Add(tool);
            }

        }

    }
}
