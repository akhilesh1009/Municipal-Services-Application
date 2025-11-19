using System;
using System.Collections.Generic;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{

    // Custom HashSet used to store unique event categories
    public class Custom_Category_HashSet
    {
        // Number of buckets used in the hash table
        private const int capacity = 10;

        // Each bucket is a linked list used to handle hash collisions
        private LinkedList<string>[] buckets;

        public Custom_Category_HashSet()
        {
            buckets = new LinkedList<string>[capacity];

            for (int i = 0; i < capacity; i++)
            {
                buckets[i] = new LinkedList<string>();
            }

            // Add default category values
            Add("Technology");
            Add("Entertainment");
            Add("Community");
            Add("Education");
            Add("Sports & Fitness");
            Add("Health & Wellness");
            Add("Arts & Culture");
            Add("Government & Civic");
            Add("Environment");
            Add("Utilities & Infrastructure");
        }

        // Generates an index based on the hash code.
        private int GetBucketIndex(string key)
        {
            int hash = key.GetHashCode();
            int index = Math.Abs(hash % buckets.Length);

            return index;
        }

        // Adds a new category if it does not already exist
        public void Add(string category)
        {
            int index = GetBucketIndex(category);

            // Prevent duplicates
            if (!buckets[index].Contains(category))
            {
                buckets[index].AddLast(category);
            }
        }

        // Checks whether a category already exists in the hash set
        public bool Contains(string category)
        {
            int index = GetBucketIndex(category);

            return buckets[index].Contains(category);
        }

        // Returns the total number of categories in the hash set
        public int Count()
        {
            int count = 0;
            foreach (var bucket in buckets)
            {
                count += bucket.Count;
            }
            return count;
        }


        // Returns a list of all stored categories
        public List<string> GetCategories()
        {
            List<string> allCategories = new List<string>();

            foreach (var bucket in buckets)
            {
                foreach (var item in bucket)
                {
                    allCategories.Add(item);
                }
            }
            return allCategories;
        }
    }
}

//References
//GeeksforGeeks, 2025.
// Stack Class in C# [Online]. 
// Available at: https://www.geeksforgeeks.org/c-sharp/stack-class-in-c-sharp/ [Accessed: 12 October 2025].
