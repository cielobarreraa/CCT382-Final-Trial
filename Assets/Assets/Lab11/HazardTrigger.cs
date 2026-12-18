using UnityEngine;

// Subtracts health when the player enters (e.g. a kill zone under a gap)
public class HazardTrigger : MonoBehaviour
{
    public string playerTag = "Player";
    public float damage = 100f;
    public FloatVariableSO playerHealth;
    public GameEventSO onHealthChanged;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerHealth.value -= damage;
        onHealthChanged.Raise();
    }
}
