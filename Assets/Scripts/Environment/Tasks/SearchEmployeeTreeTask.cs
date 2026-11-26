using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;
using Data;
using Utils;


namespace Environment.Tasks
{

    [CreateAssetMenu(fileName = "SearchEmployeeTree Task", menuName = "SearchEmployeeTree Task")]
    public class SearchEmployeeTreeTask : Task
    {
        [SerializeField] private BuildEmployeeTreeTask treeTask;
        [SerializeField] private string rangeStart = "2234-08-09T22:00:00";
        [SerializeField] private string rangeEnd = "2234-08-09T23:00:00";
        [SerializeField] private int benchmarkIterations = 1000;

        public override void Execute()
        {
            EmployeeTree tree = treeTask.Tree;

            if (tree == null || tree.Root == null)
            {
                return;
            }

            if (!DateTime.TryParse(rangeStart, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime start) || !DateTime.TryParse(rangeEnd, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime end))
            {
                return;
            }

            List<Employee> results = null;
            double averageMs = Benchmark.Measure(() => results = SearchDFS(tree.Root, start, end), benchmarkIterations);
            Debug.Log("Tree search found " + results.Count + " employees who entered between " + rangeStart + " and " + rangeEnd + ":");

            foreach (Employee employee in results)
            {
                Debug.Log(employee.Name + " (ID " + employee.EmployeeId + ") - entered " + employee.LastEntranceInEngineRoom);
            }
            
            Debug.Log("Tree search (DFS) took " + averageMs + " ms on average (" + benchmarkIterations + " runs).");
        }

        private List<Employee> SearchDFS(EmployeeTreeNode root, DateTime start, DateTime end)
        {
            List<Employee> results = new List<Employee>();
            Stack<EmployeeTreeNode> stack = new Stack<EmployeeTreeNode>();
            EmployeeTreeNode current = root;

            while (current != null || stack.Count > 0)
            {
                while (current != null)
                {
                    if (current.Entrance < start)
                    {
                        current = current.Right;
                    }

                    else
                    {
                        stack.Push(current);
                        current = current.Left;
                    }
                }

                if (stack.Count == 0)
                {
                    break;
                }

                current = stack.Pop();

                if (current.Entrance > end)
                {
                    break;
                }

                results.Add(current.Employee);
                current = current.Right;
            }
            return results;
        } 
    }
}
