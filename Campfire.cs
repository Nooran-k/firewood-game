using UnityEngine;

public class Campfire : MonoBehaviour
{
    [Header("Fuel Settings")]
    public float maxFuel = 100f;
    public float currentFuel = 60f;
    public float drainRate = 2f;
    public float fuelPerStick = 25f;

    private bool isOut = false;

    void Update()
    {
        if (isOut) return;

        // drain 2 feul per second
        currentFuel -= drainRate * Time.deltaTime;

        if (currentFuel <= 0f)
        {
            currentFuel = 0f;
            isOut = true;
            Debug.Log("GAME OVER: The fire went out!");
            GameManager.Instance.TriggerLose("The fire went out...");
        }
    }

    // Call when the player adds firewood with E
    public void AddFuel()
    {
        if (isOut) return;

        currentFuel = Mathf.Min(currentFuel + fuelPerStick, maxFuel);
        Debug.Log("Added firewood! Current fuel: " + Mathf.RoundToInt(currentFuel));
    }
}