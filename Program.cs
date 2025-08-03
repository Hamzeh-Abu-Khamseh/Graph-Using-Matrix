using System;
using System.Collections.Generic;


public class Graph
{
    public enum enGraphDirectionType { Directed = 0, Undirected }

    private int[,] _adjacencyMatrix;
    private Dictionary<string, int> _vertexDictionary;

    private int _vertexCount;
    private enGraphDirectionType _GraphDirectionType=enGraphDirectionType.Undirected;

    public Graph(List<string>vertices,enGraphDirectionType GraphDirectionType)
    {
        _GraphDirectionType = GraphDirectionType;
        _vertexCount = vertices.Count;
        _adjacencyMatrix = new int[_vertexCount, _vertexCount];
        _vertexDictionary = new Dictionary<string, int>();
        for (int i = 0; i < _vertexCount; i++)
        {
            _vertexDictionary[vertices[i]] = i;
        }
    }

    public void AddEdge(string source,string destination, int weight = 1)
    {
        if(_vertexDictionary.ContainsKey(source.ToString()) && _vertexDictionary.ContainsKey(destination.ToString()))
        {
            int srcIndex = _vertexDictionary[source];
            int destIndex = _vertexDictionary[destination];
            _adjacencyMatrix[srcIndex, destIndex] = weight;
            if (_GraphDirectionType == enGraphDirectionType.Undirected)
            {
                _adjacencyMatrix[destIndex, srcIndex] = weight;
            }
        }
        else
        {
            Console.WriteLine("One or both vertices not found in the graph.");
        }
    }
    public void RemoveEdge(string source, string destination)
    {
        if (_vertexDictionary.ContainsKey(source) && _vertexDictionary.ContainsKey(destination))
        {
            int sourceIndex = _vertexDictionary[source];
            int destinationIndex = _vertexDictionary[destination];

            _adjacencyMatrix[sourceIndex, destinationIndex] = 0;
            _adjacencyMatrix[destinationIndex, sourceIndex] = 0;  
        }
        else
        {
            Console.WriteLine("Invalid vertices.");
        }
    }
    public void DisplayGraph(string Message)
    {
        Console.WriteLine("\n" + Message + "\n");

        Console.Write("   ");
        foreach (var vertex in _vertexDictionary.Keys)
        {
            Console.Write($"{vertex,3}");

        }
        Console.WriteLine();

        foreach (var source in _vertexDictionary)
        {
            Console.Write(source.Key + "  ");

            for (int j = 0; j < _vertexCount; j++)
            {
                Console.Write($"{_adjacencyMatrix[source.Value, j],3}");

            }
            Console.WriteLine();
        }
    }
    public bool IsEdge(string source, string destination)
    {
        if (_vertexDictionary.ContainsKey(source) && _vertexDictionary.ContainsKey(destination))
        {
            int sourceIndex = _vertexDictionary[source];
            int destinationIndex = _vertexDictionary[destination];

            return _adjacencyMatrix[sourceIndex, destinationIndex] > 0;
        }

        return false;
    }
    public int GetInDegree(string vertex)
    {
        int degree = 0;

        if (_vertexDictionary.ContainsKey(vertex))
        {
            int vertexIndex = _vertexDictionary[vertex];

            for (int i = 0; i < _vertexCount; i++)
            {
                if (_adjacencyMatrix[i, vertexIndex] > 0)
                    degree++;
            }
        }

        return degree;
    }

    public int GetOutDegree(string vertex)
    {
        int degree = 0; 

        if (_vertexDictionary.ContainsKey(vertex))
        {
            int vertexIndex = _vertexDictionary[vertex];

            for (int i = 0; i < _vertexCount; i++)
            {
                if (_adjacencyMatrix[vertexIndex, i] > 0)
                    degree++;
            }
        }

        return degree;
    }
    public static void Main(string[] args)
    {
        List<string> vertices = new List<string> { "A", "B", "C", "D", "E" };


        Graph graph1 = new Graph(vertices, enGraphDirectionType.Undirected);

        graph1.AddEdge("A", "B", 1);
        graph1.AddEdge("A", "C", 1);
        graph1.AddEdge("B", "D", 1);
        graph1.AddEdge("C", "D", 1);
        graph1.AddEdge("B", "E", 1);
        graph1.AddEdge("D", "E", 1);



        graph1.DisplayGraph("Adjacency Matrix for Example1 (Undirected Graph):");

        Console.WriteLine("\n------------------------------\n");

        Graph graph2 = new Graph(vertices, enGraphDirectionType.Directed);

        graph2.AddEdge("A", "A", 1);
        graph2.AddEdge("A", "B", 1);
        graph2.AddEdge("A", "C", 1);
        graph2.AddEdge("B", "E", 1);
        graph2.AddEdge("D", "B", 1);
        graph2.AddEdge("D", "C", 1);
        graph2.AddEdge("D", "E", 1);

        graph2.DisplayGraph("Adjacency Matrix for Example2 (Directed Graph):");


        Console.WriteLine("\nInDegree of vertex D: " + graph2.GetInDegree("D"));

        Console.WriteLine("\nOutDegree of vertex D: " + graph2.GetOutDegree("D"));

        Console.WriteLine("\n------------------------------\n");

        Graph graph3 = new Graph(vertices, enGraphDirectionType.Undirected);

        graph3.AddEdge("A", "B", 5);
        graph3.AddEdge("A", "C", 3);
        graph3.AddEdge("B", "D", 12);
        graph3.AddEdge("C", "D", 10);
        graph3.AddEdge("B", "E", 2);
        graph3.AddEdge("D", "E", 7);

        graph3.DisplayGraph("Adjacency Matrix for Example3 (Weighted Graph):");


        Console.WriteLine("\nIs there an edge between A and B in Graph3? " + graph3.IsEdge("A", "B"));


        Console.WriteLine("\nIs there an edge between B and C in Graph3? " + graph3.IsEdge("B", "C"));


        Console.WriteLine("\nIs there an edge between E and D in Graph3? " + graph3.IsEdge("E", "D"));

        Console.WriteLine("\nIs there an edge between A and A in Graph3? " + graph3.IsEdge("A", "A"));


        Console.WriteLine("\nInDegree of vertex A: " + graph3.GetInDegree("A"));

        Console.WriteLine("\nOutDegree of vertex A: " + graph3.GetOutDegree("A"));

        Console.WriteLine("\n------------------------------\n");


        Console.WriteLine("\nRemoveing Edge between E and D:");
        graph3.RemoveEdge("E", "D");

        graph3.DisplayGraph("After Removeing Edge between E and D:");


        Console.WriteLine("\nIs there an edge between E and D in Graph3? " + graph3.IsEdge("E", "D"));


        Console.ReadKey();

    }

}