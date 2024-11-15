using System;

namespace TreeNode
{
    public class Node<T> where T : IComparable
    {
        private T data;
        private Node<T> left = null;
        private Node<T> right = null;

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
        public Node<T> Left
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
        public Node<T> Right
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

        public Node()
        {
            Data = default;
        }

        public Node(T data)
        {
            Data = data;
        }

        public Node(Node<T> root)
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

        public int Height(Node<T> node)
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

                Node<T> oldRight = right;
                Node<T> oldLeft = left;

                Node<T> newNode = new Node<T>(data);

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
                Node<T> oldRight = right;
                Node<T> oldLeft = left;

                Node<T> newNode = new Node<T>(data);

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
        public Node<T> LeftRotate(Node<T> node)
        {
            if(node != null && node.left != null)
            {

                Node<T> oldRight = node.right;
                Node<T> oldLeft = node.left;

                Node<T> newNode = new Node<T>(node.data);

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
        public Node<T> RightRotate(Node<T> node)
        {
            if(node != null && right != null)
            {

                Node<T> oldRight = node.right;
                Node<T> oldLeft = node.left;

                Node<T> newNode = new Node<T>(node.data);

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
                if(Data.CompareTo(value)<0)
                {
                    if(Left == null)
                    {
                        Left = new Node<T>(value);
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
                        Right = new Node<T>(value);
                    }
                    else
                    {
                        Right.Insert(value);
                    }
                }
                int bf = GetBalance(this);

                if(bf!=-1 && bf!=0 && bf!=1)
                {
                    Node<T> newRoot = Balance(bf ,this);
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
        public Node<T> Insert(Node<T> value)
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
                    Node<T> newRoot = Balance(bf ,this);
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
        public bool Delete(Node<T> node) => throw new System.NotImplementedException();
        public Node<T> Remove(Node<T> node) => throw new System.NotImplementedException();
        public bool Contains(Node<T> node)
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
        public Node<T> Find(T value)
        {
            if(this == null || Data.CompareTo(value) == 0)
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

        public void InOrderTravers(Node<T> root)
        {
            if(root == null)
            {
                return;
            }
            InOrderTravers(root.Left);
            //Console.WriteLine(root.Data);
            InOrderTravers(root.Right);
        }
        public void PreOrderTravers(Node<T> root)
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
        public void PostOrderTravers(Node<T> root)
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
        public int GetBalance(Node<T> node)
        {

            if(node == null)
            {
                return -1;
            }

            return Height(node.Left) - Height(node.Right);

        }
        public Node<T> Balance(int BalFac, Node<T> node)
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
        public Node<T> Min()
        {
            if(left == null)
            {
                return new Node<T>(Data);
            }
            return left.Min();
        }
        public Node<T> Max()
        {
            if(right == null)
            {
                return new Node<T>(Data);
            }
            return right.Max();
        }

        public Node<T> Min(Node<T> node)
        {
            if(node.left == null)
            {
                return new Node<T>(node.Data);
            }
            return Min(node.left);
        }
        public Node<T> Max(Node<T> node)
        {
            if(node.right == null)
            {
                return new Node<T>(node.data);
            }
            return Max(node.right);
        }
        public Node<T> Successor(Node<T> node)
        {

            if(node.left == null)
            {
                return Successor(node.right);
            }

            return node;
        }
        public Node<T> Predcessor(Node<T> node)
        {
            return new Node<T>();
        }

        public Node<T> Successor()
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
        public Node<T> Predcessor()
        {
            return new Node<T>();
        }

        public override bool Equals(object obj) => base.Equals(obj);
        public override int GetHashCode() => base.GetHashCode();
        public override string ToString() => base.ToString();

    }
}