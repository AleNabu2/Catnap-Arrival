using UnityEngine;

public class PagePickup : MonoBehaviour
{
    public int pageID = 0; // opcional, por si luego quieres saber qué nota es

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PageManager.instance.CollectPage();
            Destroy(this.gameObject); // Destroy la nota cuando la recoge
        }
    }
}
