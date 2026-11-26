using UnityEngine;
using Data;

namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "InsertEmployees Task", menuName = "InsertEmployees Task")]
    public class InsertEmployeesTask : Task 
    {
        [SerializeField] private SortEmployeesTask sortTask;

        private Employee[] input;
        private Employee[] employees;


        public void SetInput(Employee[] parsedEmployees)
        {
            input = parsedEmployees;
        }

        public override void Execute()
        {
            if (input == null)
            {
                return;
            }
            employees = new Employee[input.Length];

            for (int i = 0; i < input.Length; i++)
            {
                employees[i] = input[i];
            }
            
            Debug.Log("Inserted " + employees.Length + " employees into the array.");

            sortTask.SetInput(employees);
        }
    }
}
