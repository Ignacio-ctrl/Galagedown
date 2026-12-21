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
        // Obtenemos los límites del mapa a partir del BoxCollider2D
        Bounds bounds = mapBounds.bounds;

        origin = bounds.min;
        // Calculamos el tamaño de la grilla en función del tamaño del mapa y el tamaño de celda
        width = Mathf.FloorToInt(bounds.size.x / cellSize);
        height = Mathf.FloorToInt(bounds.size.y / cellSize);
        // Inicializamos la matriz de nodos
        nodes = new GraphNode<Vector2Int>[width, height];

        // Creamos los nodos libres de obstaculos
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Creamos un nodo para la celda actual
                Vector2Int cell = new Vector2Int(x, y);

                Vector2 position = GetWorldPosition(cell);
                // Verificamos si hay un obstáculo en la posición del nodo
                if (Physics2D.OverlapCircle(position, clearance, obstacleLayer) != null)
                {
                    continue;
                }
                // Creamos un nodo para la celda libre
                nodes[x, y] = new GraphNode<Vector2Int>(cell);
                // Agregamos el nodo al grafo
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
        // Verificamos que las coordenadas del vecino estén dentro de los límites de la grilla
        if (nextX < 0 || nextX >= width || nextY < 0 || nextY >= height)
        {
            return;
        }
        // Verificamos que el vecino exista (no sea un obstáculo)
        if (nodes[nextX, nextY] == null)
            return;
        // Obtenemos las posiciones en el mundo de los nodos actual y vecino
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
        // Calculamos la dirección del movimiento
        Vector2 direction = to - from;
        // Si la dirección es muy pequeña, consideramos que podemos movernos
        if (direction.magnitude < 0.001f)
            return true;
        // Realizamos un CircleCast para verificar si hay obstáculos en el camino
        RaycastHit2D hit = Physics2D.CircleCast(from, clearance, direction.normalized, direction.magnitude, obstacleLayer);
        return hit.collider == null;
    }
    // Encuentra el nodo más cercano a una posición dada, opcionalmente verificando si hay un camino directo
    private GraphNode<Vector2Int> FindNearestNode(Vector2 position, bool checkPath)
    {
        GraphNode<Vector2Int> nearest = null;
        // Inicializamos la distancia mínima como infinito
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
            
            // Verificamos si hay un camino directo hacia el nodo
            if (checkPath && !CanMoveStraight(position, nodePosition))
                continue;
            // Actualizamos el nodo más cercano y la distancia mínima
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
        // Creamos una instancia del solver A* con la heurística de Manhattan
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