using ST10281011_PROG7312_POE_PART_2.Models;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{
    public class Custom_ReportIssues_LinkedList
    {
        private class Node
        {
            public ReportIssues Data { get; set; }
            public Node Next { get; set; }

            public Node(ReportIssues data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node head;

        public void Add(ReportIssues report)
        {
            Node node = new Node(report);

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
        public List<ReportIssues> GetAll()
        {
            List<ReportIssues> list = new List<ReportIssues>();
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
