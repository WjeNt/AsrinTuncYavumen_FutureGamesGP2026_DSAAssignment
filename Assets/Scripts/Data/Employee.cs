using System;

namespace Data 
{
    
    [Serializable]
    public class Employee
    {
        public string Name;
        public int EmployeeId;
        public bool HasEngineRoomClearance;
        public string LastEntranceInEngineRoom;
        public string LastExitFromEngineRoom;
    }

    [Serializable]
    public class EmployeeList 
    {
        public Employee[] Employees;
    }
}
