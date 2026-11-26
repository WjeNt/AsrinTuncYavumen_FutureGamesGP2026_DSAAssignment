using System;
using System.Globalization;

namespace Data
{
    public class EmployeeTreeNode
    {
        public Employee Employee;
        public DateTime Entrance;
        public EmployeeTreeNode Left;
        public EmployeeTreeNode Right;

        public EmployeeTreeNode(Employee employee)
        {
            Employee = employee;
            Entrance = DateTime.Parse(employee.LastEntranceInEngineRoom, CultureInfo.InvariantCulture);
        }
    }

    public class EmployeeTree
    {
        public EmployeeTreeNode Root { get; private set;}
        public int Count {get; private set;}

        public void Insert(Employee employee)
        {
            EmployeeTreeNode newNode = new EmployeeTreeNode(employee);
            Count++;

            if (Root == null)
            {
                Root = newNode;
                return;
            }
            EmployeeTreeNode current = Root;

            while (true)
            {
                if (newNode.Entrance < current.Entrance)
                {
                    if (current.Left == null)
                    {
                        current.Left = newNode;
                        return;
                    }
                    current = current.Left;
                }
                else
                {
                    if (current.Right == null)
                    {
                        current.Right = newNode;
                        return;
                    }
                    current = current.Right;
                }
            }    
        }
    }
}
