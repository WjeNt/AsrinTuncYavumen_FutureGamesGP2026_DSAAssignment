using System;
using System.Globalization;
using Data;
using UnityEngine;

namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "SortEmployees Task", menuName = "SortEmployees Task")]

    public class SortEmployeesTask : Task
    {
        private Employee[] employees;

        public Employee[] SortedEmployees => employees;

        public void SetInput(Employee[] insertedEmployees)
        {
            employees = insertedEmployees;
        }

        public override void Execute()
        {
            if (employees == null)
            {
                return;
            }

            QuickSort(employees, 0, employees.Length -1);
            Debug.Log("Sorted " + employees.Length + " employees by lastEntranceInEngineRoom:");
            int count = Mathf.Min(5, employees.Length);

            for (int i = 0; i < count; i++)
            {
                LogEmployee(i);
            }

            for (int i = employees.Length - count; i < employees.Length; i++)
            {
                LogEmployee(i);
            }
        }

        private void QuickSort(Employee[] array, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(array, low, high);
                QuickSort(array,low, pivotIndex -1);
                QuickSort(array, pivotIndex + 1, high);
            }
        }

        private int Partition(Employee[] array, int low, int high)
        {
            //Swap(array, low, high);
            DateTime pivot = GetEntrance(array[high]);
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (GetEntrance(array[j]) <= pivot)
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            Swap(array, i + 1, high);
            return i + 1;
        }

        private void Swap(Employee[] array, int a, int b)
        {
            Employee temp = array[a];
            array[a] = array[b];
            array[b] = temp;
        }

        private DateTime GetEntrance(Employee employee)
        {
            return DateTime.Parse(employee.LastEntranceInEngineRoom, CultureInfo.InvariantCulture);
        }

        private void LogEmployee(int index)
        {
            Employee e = employees[index];
            Debug.Log("[" + index + "] " + e.Name + " - " + e.LastEntranceInEngineRoom);
        }

    }
}
