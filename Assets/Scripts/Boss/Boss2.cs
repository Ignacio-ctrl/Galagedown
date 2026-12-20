
using System.Collections;
using UnityEngine;

public class Boss2 : MonoBehaviour
{
   
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float aimedShotInterval = 1.5f;

   
    [SerializeField] private float tentacleInterval = 3f;

   
    [SerializeField] private Transform firePoint;

    private IBossState currentState;

    private enemieHealth bossHealth;
    private float maxhHealth;

    public float HealthPercentage => bossHealth != null && maxhHealth > 0 ? bossHealth.EnemieHealth / maxhHealth : 1f;

    private Transform player;
    private RadialShotWeapon radialWeapon;
    private float tentacleRotation = 0f;

    void Start()
    {
        bossHealth = GetComponent<enemieHealth>();

        if (bossHealth != null) maxhHealth = bossHealth.EnemieHealth;



        radialWeapon = GetComponent<RadialShotWeapon>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
            

        if (firePoint == null)
        {
            firePoint = transform;
        }
           

        if (radialWeapon == null)
        {
            Debug.LogError("Boss2 necesita RadialShotWeapon");
        }
           

        StartCoroutine(StartAttacksWithDelay());
    }
    private void Update()
    {
        currentState?.Update(this);
    }

    IEnumerator StartAttacksWithDelay()
    {
        yield return new WaitForSeconds(1f);

        ChangeState(new BossNormalState());
    }

    void ShootTentacles()
    {
        if (radialWeapon == null)
        {
            return;
        }
            

        //el boss usa el patron compartido
        if (radialWeapon.ShootPattern(tentacleRotation))
        {
            //rotacion individual del boss
            tentacleRotation += 15f;
        }
    }

    void ShootAtPlayer()
    {
        if (player == null || bulletPrefab == null)
        {
            return;
        }
            

        Vector2 direction = player.position - firePoint.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        BulletPool.Instance.Get(
            bulletPrefab,
            firePoint.position,
            Quaternion.Euler(0, 0, angle));
    }


    public void ChangeState(IBossState newState)
    {
        currentState?.Exit(this);

        currentState = newState;

        currentState.Enter(this);
    }
    public void StartPhaseAttacks(float multiplier)
    {
        InvokeRepeating(nameof(ShootTentacles), 0f,
            tentacleInterval / multiplier);

        InvokeRepeating(nameof(ShootAtPlayer), 1f,
            aimedShotInterval / multiplier);
    }

    public void StopAttacks()
    {
        CancelInvoke(nameof(ShootTentacles));
        CancelInvoke(nameof(ShootAtPlayer));
    }

    public void SetBossColor(Color color)
    {
        SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();

        if (sprite != null)
            sprite.color = color;
    }



}
