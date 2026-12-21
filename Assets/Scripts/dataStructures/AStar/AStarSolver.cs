using System;
using Galagedon.DataStructures.CoreStructures;
using Galagedon.Estructuras;

public class AStarSolver<T> : IPathfindingSolver<T>
{
    private Func<GraphNode<T>, GraphNode<T>, int> heuristic;

    // Constructor que recibe la función heurística
    public AStarSolver(Func<GraphNode<T>, GraphNode<T>, int> heuristic)
    {
        this.heuristic = heuristic;
    }
    
    public ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>>GetAllShortestPaths(GraphNode<T> origin,IGraph<GraphNode<T>> graph)
    {
        throw new NotImplementedException();
    }
    
    public ISimpleList<GraphNode<T>> GetShortestPath(GraphNode<T> origin, GraphNode<T> destination, IGraph<GraphNode<T>> graph)
    {
        // Diccionario con costos y nodos anteriores
        ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> table =
            new SimpleArrayDictionary<GraphNode<T>, Edge<GraphNode<T>>>();

        // Cola de prioridad para nodos no visitados
        SimpleArrayPriorityQueue<GraphNode<T>> unvisited =
            new SimpleArrayPriorityQueue<GraphNode<T>>();

        // Conjunto de nodos visitados 
        SimpleArraySet<GraphNode<T>> visited =
            new SimpleArraySet<GraphNode<T>>();
        // Verificamos que el origen y destino existan en el grafo
        if (!graph.ContainsVertex(origin) || !graph.ContainsVertex(destination))
        {
            return null;
        }

        GraphNode<T>[] vertices = graph.Vertices;

        for (int i = 0; i < vertices.Length; i++)
        {
            table.Add(vertices[i], new Edge<GraphNode<T>>(null, int.MaxValue));
        }

        // El costo inicial es cero
        table[origin].weight = 0;

        unvisited.Enqueue(origin, heuristic(origin, destination));

        while (!unvisited.IsEmpty())
        {
            GraphNode<T> current = unvisited.Dequeue();

            if (visited.Contains(current))
                continue;

            // Llegamos al destino
            if (current == destination)
            {
                return GeneratePath(destination, table);
            }

            visited.Add(current);

            ISimpleList<Edge<GraphNode<T>>> neighbors = graph.GetNeighbors(current);

            for (int i = 0; i < neighbors.Count; i++)
            {
                GraphNode<T> next = neighbors[i].to;

                // g(n): costo acumulado
                int totalWeight = table[current].weight + neighbors[i].weight;

                if (totalWeight < table[next].weight)
                {
                    table[next].weight = totalWeight;
                    table[next].to = current;

                    // h(n): costo estimado hasta el destino
                    int estimatedCost = heuristic(next, destination);

                    // f(n) = g(n) + h(n)
                    int priority = totalWeight + estimatedCost;

                    visited.Remove(next);

                    unvisited.Enqueue(next, priority);
                }
            }
        }

        return null;
    }
    // Genera el camino desde el destino hasta el origen utilizando la tabla de costos y nodos anteriores
    private ISimpleList<GraphNode<T>> GeneratePath( GraphNode<T> destination, ISimpleDictionary<GraphNode<T>, Edge<GraphNode<T>>> table)
    {
        ISimpleStack<GraphNode<T>> reversePath = new SimpleLinkedStack<GraphNode<T>>();

        GraphNode<T> current = destination;

        while (current != null)
        {
            reversePath.Push(current);

            current = table[current].to;
        }

        ISimpleList<GraphNode<T>> path = new SimpleArrayList<GraphNode<T>>(reversePath.Count);

        while (!reversePath.IsEmpty())
        {
            path.Add(reversePath.Pop());
        }

        return path;
    }
}