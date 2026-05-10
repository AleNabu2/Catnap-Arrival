using UnityEngine;

public class CatnapStaticTrigger : MonoBehaviour
{
    public Transform player;         // jugador
    public float triggerDistance = 20f; // distancia a la que aparece estática
    public float stopDistance = 25f;    // cuando se aleja, desaparece

    private CameraStatic cameraStatic;

    void Start()
    {
        cameraStatic = FindFirstObjectByType<CameraStatic>();


        if(player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < triggerDistance)
        {
            cameraStatic.ShowStatic();
        }
        else if (distance > stopDistance)
        {
            cameraStatic.HideStatic();
        }
    }
}
