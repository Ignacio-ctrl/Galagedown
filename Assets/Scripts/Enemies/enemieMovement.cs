using Unity.Mathematics;
using UnityEngine;
using Galagedon.DataStructures.CoreStructures;

[RequireComponent(typeof(Rigidbody2D))]
public class enemieMovement : MonoBehaviour, IDifficultyConfigurable
{
   

    private NavigationGrid navigationGrid;

    private ISimpleList<GraphNode<Vector2Int>> path;

    private int pathIndex;

    [SerializeField] private float pathRefreshInterval = 0.75f;

    private float nextPathTime;

    [Header("Movimiento")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float fireInterval = 3f;

    // Asegurate de que sea menor que detectionDistance para que dispare
    [SerializeField] private float stoppingDistance = 5f;

    [Header("Disparo")]
    [SerializeField] private float detectionDistance = 8f;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform bulletSpawnPoint;

    [Header("Jugador")]
    [SerializeField] private GameObject Player;

   

 

    private Rigidbody2D rb;
    

  

    private Vector2 lastPathTarget;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Validamos que el Player asignado sea el de la escena actual, no un Prefab (que suele estar en 0,0,0)
        if (Player == null || !Player.scene.IsValid())
        {
            Player = GameObject.FindWithTag("Player");
        }

        

        InvokeRepeating(nameof(enemieShot), fireInterval, fireInterval);

        // Buscamos el NavigationGrid en la escena
        navigationGrid = FindFirstObjectByType<NavigationGrid>();
    }


    private void FixedUpdate()
    {
        if (Player != null)
        {
            MoveTowards(Player.transform.position);
        }
    }

    private void MoveTowards(Vector2 target)
    {
        Vector2 direction = target - rb.position;

        float distance = direction.magnitude;
        // Si estamos muy cerca del objetivo, no nos movemos
        if (distance < 0.0001f)
            return;

        // Si el camino esta libre, perseguimos directamente
        if (navigationGrid == null ||
            navigationGrid.CanMoveStraight(rb.position, target))
        {
            path = null;
            nextPathTime = 0f;
            // Nos movemos hacia el objetivo, pero nos detenemos a cierta distancia
            if (distance > stoppingDistance)
            {
                float movement = Mathf.Min(
                    speed * Time.fixedDeltaTime,
                    distance - stoppingDistance);

                Vector2 nextPosition = Vector2.MoveTowards(
                    rb.position,
                    target,
                    movement);

                rb.MovePosition(nextPosition);
            }
        }
        else // Si hay obstáculos, seguimos el camino calculado
        {
            FollowPath(target);
        }

        // Seguimos mirando hacia el jugador
        float angle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg - 90f;

        rb.MoveRotation(angle);
    }

    private void FollowPath(Vector2 target)
    {
        // Recalculamos el camino cada cierto tiempo
        if (Time.time >= nextPathTime)
        {
            // Si el jugador se ha movido lo suficiente, recalculamos el camino
            bool playerMoved =
                Vector2.Distance(lastPathTarget, target) >= 3f;
            // Si no tenemos camino o el jugador se ha movido, recalculamos el camino
            if (path == null || playerMoved)
            {
                path = navigationGrid.GetPath(rb.position, target);

                pathIndex = 0;

                lastPathTarget = target;
            }

            nextPathTime = Time.time + pathRefreshInterval;
        }

        if (path == null || pathIndex >= path.Count)
            return;

        Vector2 nextPosition =
            navigationGrid.GetWorldPosition(path[pathIndex].Value);
        // Nos movemos hacia el siguiente nodo del camino
        if (Vector2.Distance(rb.position, nextPosition) < 0.05f)
        {
            pathIndex++;
            return;
        }
        // Validamos que podamos movernos hacia el siguiente nodo
        if (!navigationGrid.CanMoveStraight(rb.position, nextPosition))
            return;

        Vector2 movement = Vector2.MoveTowards(
            rb.position,
            nextPosition,
            speed * Time.fixedDeltaTime);

        rb.MovePosition(movement);
    }

    private void enemieShot()
    {
      

        if (Player == null ||
            bullet == null ||
            bulletSpawnPoint == null)
        {
            return;
        }

        float distance = Vector2.Distance(
            rb.position,
            Player.transform.position);

        if (distance > detectionDistance)
        {
            return;
        }

        BulletPool.Instance.Get(
            bullet,
            bulletSpawnPoint.position,
            bulletSpawnPoint.rotation);
    }

    private void OnValidate()
    {
        speed = Mathf.Max(0f, speed);
        stoppingDistance = Mathf.Max(0.1f, stoppingDistance);
        
    }

    public void ConfigureDifficulty(float speedMultiplier, float cadenceMultiplier)
    {
        //aum velociad segun ronda
        speed *= speedMultiplier;

        //dispara mas rapido
        fireInterval = fireInterval / cadenceMultiplier;

        //limitacion 
        fireInterval = Mathf.Max(0.5f, fireInterval);
    }
}