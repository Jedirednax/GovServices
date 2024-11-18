using System.Collections.Generic;

namespace GovServices.Models
{
    public class Graph<T>
    {
        public List<Node<T>> Nodes = new List<Node<T>>();
        public List<Edge<T>> Edges = new List<Edge<T>>();

        public void AddNode(Node<T> node)
        {
            this.Nodes.Add(node);
        }

        public void AddEdge(Node<T> from, Node<T> to, int weight = 1)
        {
            Edge<T> edge = new Edge<T>(from, to, weight);
            this.Edges.Add(edge);

            from.Neighbours.Add(to);
            from.Weights.Add(weight);
        }
        public List<T> DisplayGraph()
        {
            List<T> deps = new List<T>();
            foreach(Node<T> node in Nodes)
            {
                deps.Add(node.Data);
                for(int i = 0; i < node.Neighbours.Count; i++)
                {

                }
            }
            return deps;
        }
    }
    public class Node<T>
    {
        //public int Index { get; set; }
        public T Data { get; set; }

        public List<Node<T>> Neighbours { get; set; } = new List<Node<T>>();

        // The below Weights List<int> is important AF
        // It stores the weights of the edges in the same order as the neighbours
        public List<int> Weights { get; set; } = new List<int>();

        public Node(T data)
        {
            //this.Index = index;
            this.Data = data;
        }
    }
    public class Edge<T>
    {
        Node<T> From { get; set; }
        Node<T> To { get; set; }
        int Weight { get; set; }

        public Edge(Node<T> from, Node<T> to, int weight)
        {
            this.From = from;
            this.To = to;
            this.Weight = weight;
        }
    }
}
