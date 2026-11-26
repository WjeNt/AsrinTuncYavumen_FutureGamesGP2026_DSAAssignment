using System;
using System.Collections.Generic;
using Environment.Tasks;


namespace Utils
{
    public class TaskQueue
    {
        private readonly List<Task> tasks = new List<Task>();

        public int Count => tasks.Count;

        public bool IsEmpty()
        {
            return tasks.Count == 0;
        }

        public void Enqueue(Task newTask)
        {
            tasks.Add(newTask);
        }

        public Task Peek()
        {
            return tasks[0];
        }

        public Task Dequeue()
        {
            Task first = tasks[0];
            tasks.RemoveAt(0);
            return first;
        } 
    }
}
    

