using Environment.Tasks;
using UnityEngine;
using Utils;

namespace Environment {
    public class Computer : MonoBehaviour, IInteractable {
       
        [SerializeField] private Task[] tasks; // Put your stack/queue here :)

        private readonly TaskQueue _taskQueue = new TaskQueue();

        private void Start()
        {
            foreach (var task in tasks)
            {
                if (task != null)
                {
                    _taskQueue.Enqueue(task);
                }
            }
        }

        public void OnInteract() 
        {
            if (_taskQueue.Count > 0)
            {
                _taskQueue.Dequeue().Execute();
            }
        }
    }
}
