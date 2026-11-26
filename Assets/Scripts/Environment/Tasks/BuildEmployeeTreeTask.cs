using UnityEngine;
using Data;

namespace Environment.Tasks 
{

    [CreateAssetMenu(fileName = "BuildEmployeeTree Task", menuName = "BuildEmployeeTree Task")]
    public class BuildEmployeeTreeTask : Task
    {
        [SerializeField] private LoadEmployeesTask loadTask;
        public EmployeeTree Tree { get; private set; }

        public override void Execute()
        {
            Employee[] employees = loadTask.ParsedEmployees;

            if (employees == null)
            {
                return;
            }
            
            Tree = new EmployeeTree();

            foreach (Employee employee in employees)
            {
                Tree.Insert(employee);
            }
            Debug.Log("Inserted " + Tree.Count + " employees into the binary search tree.");
            Debug.Log("Root: " + Tree.Root.Employee.Name + " (ID " + Tree.Root.Employee.EmployeeId + ") - entered " + Tree.Root.Employee.LastEntranceInEngineRoom);
        }
    }
}
