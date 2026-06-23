using System;

public static class EventManager
{
    // Events without parameters
    public static event Action OnHRConnect;
    public static event Action OnHRScanResult;
    public static event Action<int> OnHRBpmReceived;

    // Trigger methods
    public static void TriggerOnHRConnect() => OnHRConnect?.Invoke();
    public static void TriggerOnHRScanResult() => OnHRScanResult?.Invoke();
    public static void TriggerOnHRBpmReceived(int bpm) => OnHRBpmReceived?.Invoke(bpm);
}

//////////////////

// Usage example:

// Broadcasting an event:

// using UnityEngine;

// public class PlayerHealth : MonoBehaviour
// {
//     private int currentScore = 0;

//     public void TakeDamage()
//     {
//         // Trigger death event when player dies
//         EventManager.RaisePlayerDeath();
//     }

//     public void AddScore(int points)
//     {
//         currentScore += points;
//         // Trigger score event and pass the new total
//         EventManager.RaiseScoreChanged(currentScore);
//     }
// }

/////////////////

// Listening for events:

// using UnityEngine;

// public class GameUI : MonoBehaviour
// {
//     private void OnEnable()
//     {
//         // Subscribe to the events
//         EventManager.OnPlayerDeath += ShowGameOverScreen;
//         EventManager.OnScoreChanged += UpdateScoreText;
//     }

//     private void OnDisable()
//     {
//         // Unsubscribe from the events
//         EventManager.OnPlayerDeath -= ShowGameOverScreen;
//         EventManager.OnScoreChanged -= UpdateScoreText;
//     }

//     private void ShowGameOverScreen()
//     {
//         Debug.Log("Showing Game Over Screen...");
//     }

//     private void UpdateScoreText(int currentScore)
//     {
//         Debug.Log($"UI Updated! Score is now: {currentScore}");
//     }
// }
