using System;
using System.Collections.Generic;
using ST10281011_PROG7312_POE_PART_2.Models;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{
    //Custom Queue used to store LocalEvents.
    public class Custom_Queue
    {
        // Internal list used to hold queue items
        private List<LocalEvents> queue;

        public Custom_Queue()
        {
            queue = new List<LocalEvents>();
        }

        // Add a single event to the back of the queue
        public void Enqueue(LocalEvents levent)
        {
            queue.Add(levent);
        }

        // Add multiple events to the queue at once
        public void EnqueueRange(List<LocalEvents> events)
        {
            if (events == null)
            {
                return;
            }
            foreach (var ev in events)
            {
                queue.Add(ev);
            }
        }

        // Remove and return the event at the front of the queue
        public LocalEvents Dequeue()
        {
            if (queue.Count == 0)
            {
                return null;
            }

            var first = queue[0];
            queue.RemoveAt(0);
            return first;
        }

        // View the event at the front of the queue
        public LocalEvents Peek()
        {
            if (queue.Count == 0)
            {
                return null;
            }

            return queue[0];
        }

        // Return the total number of events in the queue
        public int CountQueue()
        {
            return queue.Count;
        }

        // Return all items currently in the queue 
        public List<LocalEvents> GetAll()
        {
            return new List<LocalEvents>(queue);
        }

        // Clear all events from the queue
        public void Clear()
        {
            queue.Clear();
        }

    }
}
//References
//GeeksforGeeks, 2025. Queue Class in C# [Online] 
//Available at: https://www.geeksforgeeks.org/c-sharp/queue-class-in-c-sharp/.
// Accessed [11 October 2025].
