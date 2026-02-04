using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private string message = "You found the magic coin!";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        var ui = FindFirstObjectByType<PickupMessageUI>();
        if (ui != null)
            ui.ShowMessage(message);

        Destroy(gameObject);
    }
}
