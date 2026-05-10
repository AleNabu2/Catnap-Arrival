using UnityEngine;

public class CatnapSlender : MonoBehaviour
{
    public Transform player;
    public float minSpawnDistance = 30f;
    public float maxSpawnDistance = 60f;

    public float teleportInterval = 8f;
    private float teleportTimer;

    public float lookAtSpeed = 5f;

    public float staticDistance = 20f;   // NUEVO: distancia para estática

    private CameraStatic cameraStatic;   // NUEVO

    void Start()
    {
        TeleportToRandomPosition();

        cameraStatic = FindFirstObjectByType<CameraStatic>();

    }

    void Update()
    {
        teleportTimer += Time.deltaTime;

        if (teleportTimer >= teleportInterval)
        {
            teleportTimer = 0;
            TeleportToRandomPosition();
        }

        LookAtPlayer();
        HandleStaticEffect();  // NUEVO
    }

    void TeleportToRandomPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(minSpawnDistance, maxSpawnDistance);

        Vector3 newPos = new Vector3(
            player.position.x + randomCircle.x,
            player.position.y,
            player.position.z + randomCircle.y
        );

        transform.position = newPos;

        transform.LookAt(player);
    }

    void LookAtPlayer()
    {
        Vector3 lookDir = (player.position - transform.position).normalized;
        Quaternion lookRot = Quaternion.LookRotation(lookDir);
        transform.rotation = Quaternion.Lerp(transform.rotation, lookRot, Time.deltaTime * lookAtSpeed);
    }

    // NUEVO
    void HandleStaticEffect()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < staticDistance)
            cameraStatic.ShowStatic();
        else
            cameraStatic.HideStatic();
    }
}
