using UnityEngine;
using Utils;
using System;
using System.Collections.Generic;
using System.Globalization;
using Data;

namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "SearchEmployees Task", menuName = "SearchEmployees Task")]
    public class SearchEmployeesTask : Task
    {
        [SerializeField] private SortEmployeesTask sortTask;
        [SerializeField] private string rangeStart = "2234-08-09T22:00:00";
        [SerializeField] private string rangeEnd =  "2234-08-09T23:00:00";
        [SerializeField] private int benchmarkIterations = 1000;

        private Employee[] employees;

        public override void Execute()
        {
            employees = sortTask.SortedEmployees;

            if (employees == null)
            {
                return;
            }
            if (!DateTime.TryParse(rangeStart, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime start) || !DateTime.TryParse(rangeEnd, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime end))
            {
                return;
            }

            List<Employee> results = null;
            double averageMs = Benchmark.Measure(() => results = SearchByEnterance(start, end), benchmarkIterations);
            Debug.Log("Found " + results.Count + " employees who entered between " + rangeStart + " and " + rangeEnd + ":");

            foreach (Employee employee in results)
            {
                Debug.Log(employee.Name + " (ID " + employee.EmployeeId + ") - entered " + employee.LastEntranceInEngineRoom);
            }
            Debug.Log("Search took " + averageMs + " ms on average (" + benchmarkIterations + " runs).");
        }

        private List<Employee> SearchByEnterance(DateTime start, DateTime end)
        {
            List<Employee> results = new List<Employee>();
            int first = FindFirstAtOrAfter(start);
 
            for (int i = first; i<employees.Length; i++)
            {
                if (GetEntrance(employees[i]) > end)
                {
                    break;
                }
                results.Add(employees[i]);
            }
            return results;
        }

        private int FindFirstAtOrAfter(DateTime target)
        {
            int low = 0;
            int high = employees.Length - 1;
            int result = employees.Length;

            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                
                if (GetEntrance(employees[mid]) >= target)
                {
                    result = mid;
                    high = mid -1;
                }
                else
                {
                    low = mid + 1;
                }
            }
            return result;
        }

        private DateTime GetEntrance(Employee employee)
        {
            return DateTime.Parse(employee.LastEntranceInEngineRoom, CultureInfo.InvariantCulture);
        }
    }
}
