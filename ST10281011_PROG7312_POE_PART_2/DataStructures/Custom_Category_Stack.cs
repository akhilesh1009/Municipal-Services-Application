using System.Collections.Generic;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{

    // Custom Stack used to store to store & manage category data
    public class Custom_Category_Stack
    {
        // List used to store stack elements
        private List<string> items;

        public Custom_Category_Stack()
        {
            items = new List<string>();
        }

        // Adds a category to the top of the stack
        public void Push(string category)
        {
            if (!string.IsNullOrWhiteSpace(category))
            {
                items.Add(category);
            }
        }

        // Removes and returns the category from the top of the stack
        public string Pop()
        {
            if (items.Count == 0)
            {
                return null;
            }

            string topItem = items[items.Count - 1];
            items.RemoveAt(items.Count - 1);

            return topItem;
        }

        // Returns the top category without removing it
        public string Peek()
        {
            if (items.Count == 0)
            {
                return null;
            }

            return items[items.Count - 1];
        }

        // Returns all items currently in the stack (in LIFO order)
        public List<string> GetAll()
        {
            return new List<string>(items);
        }

        // Returns the total number of items in the stack
        public int Count()
        {
            return items.Count;
        }
    }
}
