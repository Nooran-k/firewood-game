using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public Transform playerCamera;
    public float interactRange = 3f;
    public float grabRadius = 0.35f;

    [Header("Inventory")]
    public int firewoodCount = 0;
    public int maxFirewood = 5;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(playerCamera.position, playerCamera.forward);
            RaycastHit hit;

            if (Physics.SphereCast(ray, grabRadius, out hit, interactRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.CompareTag("Interactable"))
                {
                    // Case 1: Looking at or near the Campfire
                    Campfire campfire = hit.collider.GetComponent<Campfire>();
                    if (campfire != null)
                    {
                        if (firewoodCount > 0)
                        {
                            firewoodCount--;
                            campfire.AddFuel();
                            Debug.Log("Firewood remaining: " + firewoodCount + " / " + maxFirewood);
                        }
                        else
                        {
                            Debug.Log("No firewood to add! Go find sticks in the forest.");
                        }
                        return;
                    }

                    // Case 2: Looking at or near a Firewood Stick
                    if (firewoodCount < maxFirewood)
                    {
                        firewoodCount++;
                        Destroy(hit.collider.gameObject);
                        Debug.Log("Picked up firewood! Inventory: " + firewoodCount + " / " + maxFirewood);
                    }
                    else
                    {
                        Debug.Log("Inventory full (" + maxFirewood + " / " + maxFirewood + ")!");
                    }
                }
            }
        }
    }
}