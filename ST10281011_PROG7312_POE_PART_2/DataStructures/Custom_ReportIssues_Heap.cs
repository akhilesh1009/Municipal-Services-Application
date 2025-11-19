using System;
using System.Collections.Generic;
using ST10281011_PROG7312_POE_PART_2.Models;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{
    // Custom max-heap used to organise ReportIssues by their DateTime
    public class Custom_ReportIssues_Heap
    {
        private List<ReportIssues> heap;

        public Custom_ReportIssues_Heap()
        {
            heap = new List<ReportIssues>();
        }

        // Inserts a new report into the heap
        public void Insert(ReportIssues report)
        {
            if (report == null)
            {
                return;
            }

            // Add the new report to the end of the heap
            heap.Add(report);
            int i = heap.Count - 1;

            // reorder elements to maintain max - heap structure
            while (i != 0 && heap[Parent(i)].DateTime < heap[i].DateTime)
            {
                Swap(i, Parent(i));
                i = Parent(i);
            }
        }

        // Removes and returns the most recent report
        public ReportIssues ExtractMax()
        {
            if (heap.Count == 0)
            {
                throw new InvalidOperationException("Heap is empty.");
            }

            ReportIssues root = heap[0];
            int lastIndex = heap.Count - 1;
            heap[0] = heap[lastIndex];
            heap.RemoveAt(lastIndex);

            if (heap.Count > 0)
            {
                Heapify(0);
            }

            return root;
        }

        // Returns the most recent report
        public ReportIssues PeekMax()
        {
            if (heap.Count == 0)
            {
                throw new InvalidOperationException("Heap is empty.");
            }

            return heap[0];
        }

        // Returns a list of reports sorted from most recent to oldest
        public List<ReportIssues> GetSortedReports()
        {
            var temp = new List<ReportIssues>(heap);
            var result = new List<ReportIssues>();

            while (temp.Count > 0)
            {
                var max = temp[0];
                int lastIndex = temp.Count - 1;
                temp[0] = temp[lastIndex];
                temp.RemoveAt(lastIndex);
                Heapify(temp, 0);
                result.Add(max);
            }

            return result;
        }
        public int Count
        {
            get
            {
                return heap.Count;
            }
        }

        // Returns the index of a node's parent
        private int Parent(int i)
        {
            return (i - 1) / 2;
        }

        // Returns the index of a node's left child
        private int Left(int i)
        {
            return 2 * i + 1;
        }

        // Returns the index of a node's right child
        private int Right(int i)
        {
            return 2 * i + 2;
        }

        // Swaps two nodes in the heap
        private void Swap(int i, int j)
        {
            var temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }

        // Restores heap order starting from a given index
        private void Heapify(int i)
        {
            int largest = i;
            int left = Left(i);
            int right = Right(i);

            // Compare left child
            if (left < heap.Count && heap[left].DateTime > heap[largest].DateTime)
            {
                largest = left;
            }

            // Compare right child
            if (right < heap.Count && heap[right].DateTime > heap[largest].DateTime)
            {
                largest = right;
            }

            // Swap and continue heapifying if needed
            if (largest != i)
            {
                Swap(i, largest);
                Heapify(largest);
            }
        }

        // Overloaded Heapify for temporary lists (used in sorting)
        private void Heapify(List<ReportIssues> temp, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < temp.Count && temp[left].DateTime > temp[largest].DateTime)
            {
                largest = left;
            }

            if (right < temp.Count && temp[right].DateTime > temp[largest].DateTime)
            {
                largest = right;
            }

            if (largest != i)
            {
                var swap = temp[i];
                temp[i] = temp[largest];
                temp[largest] = swap;
                Heapify(temp, largest);
            }
        }
    }
}
//References
//GeeksforGeeks, 2025. Heap Data Structure [Online] 
//Available at: https://www.geeksforgeeks.org/dsa/heap-data-structure/
// Accessed [05 November 2025].
