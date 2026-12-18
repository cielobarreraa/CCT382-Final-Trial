using UnityEngine;

public class WinZoneTrigger : MonoBehaviour
{
    public string playerTag = "Player";
    public WinLossManager winLossManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (winLossManager == null)
        {
            Debug.LogWarning(name + ": No WinLossManager assigned.");
            return;
        }

        winLossManager.OnWinZoneEntered();
    }
}
