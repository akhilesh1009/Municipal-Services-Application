using ST10281011_PROG7312_POE_PART_2.Models;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{
    public class Custom_Feedback_LinkedList
    {
        private class Node
        {
            public Feedback Data { get; set; }
            public Node Next { get; set; }

            public Node(Feedback data) 
            { 
                Data = data;
                Next = null;
            }
        }

        private Node head;

        public void Add(Feedback feedback)
        {
            Node node = new Node(feedback);

            if (head == null)
            {
                head = node;
                return;
            }

            Node current = head;
            while (current.Next != null)
            {
                current = current.Next;
            }
            current.Next = node;
        }

        public List<Feedback> GetAll()
        {
            List<Feedback> list = new List<Feedback>();
            Node current = head;

            while (current != null)
            {
                list.Add(current.Data);
                current = current.Next;
            }

            return list;
        }
    }
}
