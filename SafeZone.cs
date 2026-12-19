using UnityEngine;

public class SafeZone : MonoBehaviour
{
    public static bool isPlayerSafe = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerSafe = true;
            Debug.Log("Entered Safe Zone");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerSafe = false;
            Debug.Log("Left Safe Zone!");
        }
    }
}