using System;
using System.Collections.Generic;
using GovServices.Models;

namespace TreeNode
{

    public class TreeNode<T> where T : IComparable
    {
        private T data;
        private TreeNode<T> left = null;
        private TreeNode<T> right = null;

        public T Data
        {
            get
            {
                return data;
            }
            set
            {
                data=value;
            }
        }
        public TreeNode<T> Left
        {
            get
            {
                return left;
            }
            set
            {
                left = value;
            }
        }
        public TreeNode<T> Right
        {
            get
            {
                return right;
            }

            set
            {
                right=value;
            }
        }

        public TreeNode()
        {
            Data = default;
        }

        public TreeNode(T data)
        {
            Data = data;
        }

        public TreeNode(TreeNode<T> root)
        {
            Data = root.Data;
            Left = root.Left;
            Right = root.Right;
        }

        public int Height()
        {
            if(this == null)
            {
                return -1;
            }
            else
            {
                int left = Height(Left);
                int right = Height(Right);

                if(left > right)
                {
                    return left + 1;
                }
                else
                {
                    return right + 1;
                }
            }
        }

        public int Height(TreeNode<T> node)
        {
            if(node == null)
            {
                return -1;
            }
            else
            {
                int left = Height(node.Left);
                int right = Height(node.Right);

                if(left > right)
                {
                    return left + 1;
                }
                else
                {
                    return right + 1;
                }
            }
        }

        /// <summary>
        /// <example>
        /// <code>
        ///   A   -> B
        ///  / \  ->  \
        /// B   C ->   A
        ///             \
        ///              C
        /// </code>
        /// </example>
        /// </summary>
        /// <returns>
        /// </returns>
        public bool RotateRight()
        {
            if(this != null && left != null)
            {

                TreeNode<T> oldRight = right;
                TreeNode<T> oldLeft = left;

                TreeNode<T> newNode = new TreeNode<T>(data);

                newNode.left = oldLeft.right;
                newNode.right = oldRight;

                this.right = newNode;
                this.left = oldLeft.left;

                data = oldLeft.data;
                return true;
            }
            else { return false; }
        }

        /// <summary>
        /// <example>
        /// <code>
        ///   A   ->     C
        ///  / \  ->    /
        /// B   C ->   A
        ///           /
        ///          B
        /// </code>
        /// </example>
        /// </summary>
        /// <returns>
        /// </returns>
        public bool RotateLeft()
        {
            if(this != null && right != null)
            {
                TreeNode<T> oldRight = right;
                TreeNode<T> oldLeft = left;

                TreeNode<T> newNode = new TreeNode<T>(data);

                newNode.right = oldRight.left;
                newNode.left = oldLeft;

                this.left = newNode;
                this.right = oldRight.right;
                data = oldRight.data;
                return true;
            }
            else { return false; }
        }

        /// <summary>
        /// <example>
        /// <code>
        ///   A   -> B
        ///  / \  ->  \
        /// B   C ->   A
        ///             \
        ///              C
        /// </code>
        /// </example>
        /// </summary>
        /// <returns>
        /// </returns>
        public TreeNode<T> LeftRotate(TreeNode<T> node)
        {
            if(node != null && node.left != null)
            {

                TreeNode<T> oldRight = node.right;
                TreeNode<T> oldLeft = node.left;

                TreeNode<T> newNode = new TreeNode<T>(node.data);

                newNode.left = oldLeft.right;
                newNode.right = oldRight;

                node.right = newNode;
                node.left = oldLeft.left;

                node.data = oldLeft.data;
                return node;
            }
            else { return null; }
        }

        /// <summary>
        /// <example>
        /// <code>
        ///   A   ->     C
        ///  / \  ->    /
        /// B   C ->   A
        ///           /
        ///          B
        /// </code>
        /// </example>
        /// </summary>
        /// <returns>
        /// </returns>
        public TreeNode<T> RightRotate(TreeNode<T> node)
        {
            if(node != null && right != null)
            {

                TreeNode<T> oldRight = node.right;
                TreeNode<T> oldLeft = node.left;

                TreeNode<T> newNode = new TreeNode<T>(node.data);

                newNode.right = oldRight.left;
                newNode.left = oldLeft;

                node.left = newNode;
                node.right = oldRight.right;
                node.data = oldRight.data;
                return node;
            }
            else { return null; }
        }

        public bool Insert(T value)
        {
            if(this == null)
            {
                return false;
            }

            if(value != null)
            {
                if(Data == null)
                {
                    Data = value;
                    return true;
                }
                if(Data.CompareTo(value) < 0)
                {
                    if(Left == null)
                    {
                        Left = new TreeNode<T>(value);
                    }
                    else
                    {
                        Left.Insert(value);
                    }
                }
                else
                {
                    if(Right == null)
                    {
                        Right = new TreeNode<T>(value);
                    }
                    else
                    {
                        Right.Insert(value);
                    }
                }
                int bf = GetBalance(this);

                if(bf!=-1 && bf!=0 && bf!=1)
                {
                    TreeNode<T> newRoot = Balance(bf ,this);
                    if(newRoot != null)
                    {

                        this.Data = newRoot.Data;
                        this.Left = newRoot.Left;
                        this.Right = newRoot.Right;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        public TreeNode<T> Insert(TreeNode<T> value)
        {
            if(this == null)
            {
                return value;
            }
            if(value != null)
            {
                if(Data.CompareTo(value.Data) > 0)
                {
                    if(Left == null)
                    {
                        Left = value;
                    }
                    else
                    {
                        Left.Insert(value);
                    }
                }
                else
                {
                    if(Right == null)
                    {
                        Right = value;
                    }
                    else
                    {
                        Right.Insert(value);
                    }
                }

                int bf = GetBalance(this);

                if(bf!=-1 && bf!=0 && bf!=1)
                {
                    TreeNode<T> newRoot = Balance(bf ,this);
                    this.Data = newRoot.Data;
                    this.Left = newRoot.Left;
                    this.Right = newRoot.Right;
                }
                return this;
            }
            else
            {
                return null;
            }
        }
        public bool Delete(TreeNode<T> node) => throw new System.NotImplementedException();
        public TreeNode<T> Remove(TreeNode<T> node) => throw new System.NotImplementedException();
        public bool Contains(TreeNode<T> node)
        {
            if(node == null)
            {
                return false;
            }
            if(this != node)
            {
                bool y = Contains(node.left);
                if(y)
                {
                    return y;
                }
                bool z = Contains(node.right);
                if(z)
                {
                    return z;
                }
                return false;
            }
            else
            {
                return true;
            }
        }
        public TreeNode<T> Find(T value)
        {
            if(this == null || Data.CompareTo(value) == 0 || Data.Equals(value))
            {
                return this;
            }
            if(Data.CompareTo(value) < 0)
            {
                return Left?.Find(value);
            }
            else // Otherwise, search the right subtree
            {
                return Right?.Find(value);
            }
        }
        public TreeNode<T> Find(Guid serviceID)
        {
            // Base case: if the current node is null, return null (not found)
            if(this == null)
            {
                return null;
            }
            if(this.data.Equals(serviceID))
            {
                return this;
            }
            TreeNode<T> res = Left.Find(serviceID);
            if(res != null)
            {
                return res;
            }
            else
            {
                return Right.Find(serviceID);
            }
        }
        public List<T> InOrderTraversal()
        {
            List<T> result = new List<T>();
            InOrderTraversal(this, result);
            return result;
        }

        private void InOrderTraversal(TreeNode<T> node, List<T> result)
        {
            if(node == null)
            {
                return;
            }
            InOrderTraversal(node.Left, result);
            result.Add(node.Data);
            InOrderTraversal(node.Right, result);
        }
        public void InOrderTravers(TreeNode<T> root)
        {
            if(root == null)
            {
                return;
            }
            InOrderTravers(root.Left);
            //Console.WriteLine(root.Data);
            InOrderTravers(root.Right);
        }
        public void PreOrderTravers(TreeNode<T> root)
        {
            // Base case
            if(root == null)
            {
                return;
            }
            //Console.WriteLine(root.Data);
            PreOrderTravers(root.Left);
            PreOrderTravers(root.Right);
        }
        public void PostOrderTravers(TreeNode<T> root)
        {
            // Base case
            if(root == null)
            {
                return;
            }
            PostOrderTravers(root.Left);
            PostOrderTravers(root.Right);
            //Console.WriteLine(root.Data);
        }

        public int GetBalance()
        {

            if(this == null)
            {
                return -1;
            }

            return Height(Left) - Height(Right);

        }
        public int GetBalance(TreeNode<T> node)
        {

            if(node == null)
            {
                return -1;
            }

            return Height(node.Left) - Height(node.Right);

        }
        public TreeNode<T> Balance(int BalFac, TreeNode<T> node)
        {

            if(BalFac > 1)
            {
                if(GetBalance(node.Left) >= 0)
                {
                    node = LeftRotate(node);
                    return node;
                }
                else if(GetBalance(node.Left) == -1)
                {
                    node.Left = RightRotate(node.Left);
                    node = LeftRotate(node);
                    return node;
                }
            }

            if(BalFac < -1)
            {
                if(GetBalance(node.Right) <= -0)
                {
                    node = RightRotate(node);
                    return node;
                }
                else if(GetBalance(node.Right) == 1)
                {
                    node.Right = LeftRotate(node.Right);
                    node = RightRotate(node);
                    return node;
                }
            }
            return null;
        }
        public TreeNode<T> Min()
        {
            if(left == null)
            {
                return new TreeNode<T>(Data);
            }
            return left.Min();
        }
        public TreeNode<T> Max()
        {
            if(right == null)
            {
                return new TreeNode<T>(Data);
            }
            return right.Max();
        }

        public TreeNode<T> Min(TreeNode<T> node)
        {
            if(node.left == null)
            {
                return new TreeNode<T>(node.Data);
            }
            return Min(node.left);
        }
        public TreeNode<T> Max(TreeNode<T> node)
        {
            if(node.right == null)
            {
                return new TreeNode<T>(node.data);
            }
            return Max(node.right);
        }
        public TreeNode<T> Successor(TreeNode<T> node)
        {

            if(node.left == null)
            {
                return Successor(node.right);
            }

            return node;
        }
        public TreeNode<T> Predcessor(TreeNode<T> node)
        {
            return new TreeNode<T>();
        }

        public TreeNode<T> Successor()
        {
            // Base case
            if(right == null)
            {
                return this;
            }
            if(right.left == null)
            {
                return right.right.Successor();
            }
            return Successor(right.right);
        }
        public TreeNode<T> Predcessor()
        {
            return new TreeNode<T>();
        }

        public Graph<T> ToGraph()
        {
            Graph<T> graph = new Graph<T>();
            if(this != null)
            {
                AddToGraph(this, graph, null);
            }
            return graph;
        }

        private void AddToGraph(TreeNode<T> current, Graph<T> graph, Node<T> parentGraphNode)
        {
            if(current == null)
            {
                return;
            }

            Node<T> currentGraphNode = new Node<T>(current.Data);
            graph.AddNode(currentGraphNode);

            if(parentGraphNode != null)
            {
                graph.AddEdge(parentGraphNode, currentGraphNode);
            }

            AddToGraph(current.Left, graph, currentGraphNode);
            AddToGraph(current.Right, graph, currentGraphNode);
        }
        public override bool Equals(object obj) => base.Equals(obj);
        public override int GetHashCode() => base.GetHashCode();
        public override string ToString() => base.ToString();

    }
}