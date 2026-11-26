using UnityEngine;
using System.IO;
using Data;


namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "LoadEmployees Task", menuName = "LoadEmployees Task")]
    public class LoadEmployeesTask : Task
    {
        [SerializeField] private string fileName = "testEmployees.json";
        [SerializeField] private InsertEmployeesTask insertTask;

        public Employee[] ParsedEmployees { get; private set; }

        public override void Execute()
        {
            string path = Path.Combine(Application.streamingAssetsPath, fileName);
            if (!File.Exists(path))
            {
                return;
            }

            string json = File.ReadAllText(path);
            EmployeeList list = JsonUtility.FromJson<EmployeeList>(json);

            if (list == null || list.Employees == null) 
            {
                return;
            }

            Debug.Log("Loaded " + list.Employees.Length + " employees from " + fileName);
            ParsedEmployees = list.Employees;
            insertTask.SetInput(list.Employees);

        }
    }
}
