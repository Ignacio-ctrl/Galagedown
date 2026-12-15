using UnityEngine;
using Galagedon.DataStructures.CoreStructures;

public class NavigationGrid : MonoBehaviour
{
    [SerializeField] private BoxCollider2D mapBounds;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float cellSize = 2f;
    [SerializeField] private float clearance = 0.5f;

    private GraphNode<Vector2Int>[,] nodes;

    private ListGraph<GraphNode<Vector2Int>> graph = new ListGraph<GraphNode<Vector2Int>>();

    private Vector2 origin;

    private int width;
    private int height;

    private void Awake()
    {
        BuildGraph();
    }

    private void BuildGraph()
    {
        Bounds bounds = mapBounds.bounds;

        origin = bounds.min;

        width = Mathf.FloorToInt(bounds.size.x / cellSize);
        height = Mathf.FloorToInt(bounds.size.y / cellSize);

        nodes = new GraphNode<Vector2Int>[width, height];

        // Creamos los nodos libres de obstaculos
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);

                Vector2 position = GetWorldPosition(cell);

                if (Physics2D.OverlapCircle(position, clearance, obstacleLayer) != null)
                {
                    continue;
                }

                nodes[x, y] = new GraphNode<Vector2Int>(cell);

                graph.AddVertex(nodes[x, y]);
            }
        }

        // Conectamos cada nodo con sus vecinos
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (nodes[x, y] == null)
                    continue;
                // Conectamos con los vecinos adyacentes (arriba, abajo, izquierda, derecha)
                ConnectNode(x, y, x + 1, y);
                ConnectNode(x, y, x - 1, y);
                ConnectNode(x, y, x, y + 1);
                ConnectNode(x, y, x, y - 1);
            }
        }
    }

    // Conecta un nodo con su vecino si es posible moverse en línea recta entre ellos
    private void ConnectNode(int x, int y, int nextX, int nextY)
    {
        if (nextX < 0 || nextX >= width || nextY < 0 || nextY >= height)
        {
            return;
        }

        if (nodes[nextX, nextY] == null)
            return;

        Vector2 from = GetWorldPosition(nodes[x, y].Value);
        Vector2 to = GetWorldPosition(nodes[nextX, nextY].Value);

        if (CanMoveStraight(from, to))
        {
            graph.AddEdge(nodes[x, y], nodes[nextX, nextY], 1);
        }
    }
    // Convierte una celda de la grilla a una posición en el mundo
    public Vector2 GetWorldPosition(Vector2Int cell)
    {
        return origin + new Vector2((cell.x + 0.5f) * cellSize, (cell.y + 0.5f) * cellSize);
    }
    // Convierte una posición en el mundo a una celda de la grilla
    public bool CanMoveStraight(Vector2 from, Vector2 to)
    {
        Vector2 direction = to - from;

        if (direction.magnitude < 0.001f)
            return true;

        RaycastHit2D hit = Physics2D.CircleCast(from, clearance, direction.normalized, direction.magnitude, obstacleLayer);
        return hit.collider == null;
    }
    // Encuentra el nodo más cercano a una posición dada, opcionalmente verificando si hay un camino directo
    private GraphNode<Vector2Int> FindNearestNode(Vector2 position, bool checkPath)
    {
        GraphNode<Vector2Int> nearest = null;

        float minDistance = Mathf.Infinity;
        // Recorremos todos los nodos para encontrar el más cercano
        foreach (GraphNode<Vector2Int> node in nodes)
        {
            if (node == null)
                continue;

            Vector2 nodePosition = GetWorldPosition(node.Value);

            float distance = Vector2.Distance(position, nodePosition);

            if (distance >= minDistance)
                continue;

            if (checkPath && !CanMoveStraight(position, nodePosition))
                continue;

            minDistance = distance;
            nearest = node;
        }
        // Devolvemos el nodo más cercano encontrado
        return nearest;
    }
    // Obtiene el camino más corto entre dos posiciones en el mundo
    public ISimpleList<GraphNode<Vector2Int>> GetPath(Vector2 start, Vector2 destination)
    {
        var startNode = FindNearestNode(start, true);
        var destinationNode = FindNearestNode(destination, false);

        if (startNode == null || destinationNode == null)
            return null;

        AStarSolver<Vector2Int> solver = new AStarSolver<Vector2Int>(Heuristic);

        return solver.GetShortestPath(startNode, destinationNode, graph);
    }
    // Heurística de Manhattan para el algoritmo A*
    private int Heuristic(GraphNode<Vector2Int> current, GraphNode<Vector2Int> destination)
    {
        // Usamos la distancia Manhattan como heurística
        return Mathf.Abs(destination.Value.x - current.Value.x) + Mathf.Abs(destination.Value.y - current.Value.y);
    }
}