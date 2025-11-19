using System;
using System.Collections.Generic;
using ST10281011_PROG7312_POE_PART_2.Models;

namespace ST10281011_PROG7312_POE_PART_2.DataStructures
{

    // Custom AVL Tree for storing ReportIssues objects
    public class Custom_ReportIssues_AVLTree
    {
        private class Node
        {
            public ReportIssues Data { get; set; } // The ReportIssues object stored in this node
            public Node Left { get; set; }  // Reference to the left child
            public Node Right { get; set; } // Reference to the right child
            public int Height { get; set; }  // Height of this node (used for balancing)

            public Node(ReportIssues data)
            {
                Data = data;
                Left = null;
                Right = null;
                Height = 1;
            }
        }

        private Node root;

        // Returns the height of a given node
        private int Height(Node node)
        {
            return node == null ? 0 : node.Height;
        }

        // Calculates the balance factor (difference between left and right subtree heights)
        private int GetBalance(Node node)
        {
            return node == null ? 0 : Height(node.Left) - Height(node.Right);
        }


        // Performs a right rotation to balance the tree
        private Node RotateRight(Node y)
        {
            Node x = y.Left;
            Node T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            // Update heights after rotation
            y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;
            x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;

            return x;
        }

        // Performs a left rotation to balance the tree
        private Node RotateLeft(Node x)
        {
            Node y = x.Right;
            Node T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            // Update heights after rotation
            x.Height = Math.Max(Height(x.Left), Height(x.Right)) + 1;
            y.Height = Math.Max(Height(y.Left), Height(y.Right)) + 1;

            return y;
        }


        // Inserts a new ReportIssues object into the AVL tree
        public void Insert(ReportIssues report)
        {
            root = InsertRecursive(root, report);
        }

        // Recursively inserts a node while maintaining AVL balance
        private Node InsertRecursive(Node node, ReportIssues report)
        {
            if (node == null)
            {
                return new Node(report);
            }

            // Compare by UniqueId to determine where to insert
            int comparison = report.UniqueId.CompareTo(node.Data.UniqueId);

            if (comparison < 0)
            {
                node.Left = InsertRecursive(node.Left, report);
            }
            else if (comparison > 0)
            {
                node.Right = InsertRecursive(node.Right, report);
            }
            else
            {
                Console.WriteLine($"Duplicate UniqueId {report.UniqueId} ignored.");
                return node;
            }

            // Update height of this node
            node.Height = Math.Max(Height(node.Left), Height(node.Right)) + 1;

            int balance = GetBalance(node);

            //Left Left
            if (balance > 1 && report.UniqueId.CompareTo(node.Left.Data.UniqueId) < 0)
            {
                return RotateRight(node);
            }

            //Right Right
            if (balance < -1 && report.UniqueId.CompareTo(node.Right.Data.UniqueId) > 0)
            {
                return RotateLeft(node);
            }

            //Left Right
            if (balance > 1 && report.UniqueId.CompareTo(node.Left.Data.UniqueId) > 0)
            {
                node.Left = RotateLeft(node.Left);
                return RotateRight(node);
            }

            // Right left
            if (balance < -1 && report.UniqueId.CompareTo(node.Right.Data.UniqueId) < 0)
            {
                node.Right = RotateRight(node.Right);
                return RotateLeft(node);
            }
            return node;
        }


        // Searches the tree for a report by its UniqueId
        public ReportIssues Search(Guid uniqueId)
        {
            var node = SearchRecursive(root, uniqueId);
            return node?.Data;
        }

        // Recursive search helper
        private Node SearchRecursive(Node node, Guid uniqueId)
        {
            if (node == null)
            {
                return null;
            }

            int comparison = uniqueId.CompareTo(node.Data.UniqueId);

            if (comparison == 0)
            {
                return node;
            }
            else if (comparison < 0)
            {
                return SearchRecursive(node.Left, uniqueId);
            }
            else
            {
                return SearchRecursive(node.Right, uniqueId);
            }
        }


        // Deletes a report from the tree by its UniqueId
        public void Delete(Guid uniqueId)
        {
            root = DeleteRecursive(root, uniqueId);
        }

        // Recursively deletes a node while maintaining tree structure
        private Node DeleteRecursive(Node node, Guid uniqueId)
        {
            if (node == null)
            {
                return null;
            }

            int comparison = uniqueId.CompareTo(node.Data.UniqueId);

            if (comparison < 0)
            {
                node.Left = DeleteRecursive(node.Left, uniqueId);
            }
            else if (comparison > 0)
            {
                node.Right = DeleteRecursive(node.Right, uniqueId);
            }
            else
            {
                if (node.Left == null)
                {
                    return node.Right;
                }
                else if (node.Right == null)
                {
                    return node.Left;
                }

                node.Data = FindMin(node.Right).Data;
                node.Right = DeleteRecursive(node.Right, node.Data.UniqueId);
            }

            return node;
        }

        // Finds the node with the smallest UniqueId (leftmost node)
        private Node FindMin(Node node)
        {
            Node current = node;
            while (current.Left != null)
            {
                current = current.Left;
            }
            return current;
        }

        // Returns all stored reports in ascending order (by UniqueId)
        public List<ReportIssues> GetAllInOrder()
        {
            List<ReportIssues> list = new List<ReportIssues>();
            InOrderTraversal(root, list);
            return list;
        }

        // Performs in-order traversal (Left → Root → Right)
        private void InOrderTraversal(Node node, List<ReportIssues> list)
        {
            if (node == null)
            {
                return;
            }

            InOrderTraversal(node.Left, list);
            list.Add(node.Data);
            InOrderTraversal(node.Right, list);
        }
    }
}
//References
//GeeksforGeeks, 2025. AVL Tree Data Structure [Online] 
//Available at: https://www.geeksforgeeks.org/dsa/introduction-to-avl-tree/
// Accessed [05 November 2025].
