using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

GameObject player = GameObject.Find("Player");
GameObject timer = GameObject.Find("Timer");
return new
{
    Scene = SceneManager.GetActiveScene().name,
    PlayerFound = player != null,
    DashCooldown = player != null ? player.GetComponent<PlayerController>().DashCooldownRemaining : -1f,
    TimerText = timer != null ? timer.GetComponent<Text>().text : "missing",
    GameEnded = GameManager.Instance != null && GameManager.Instance.IsEnded
};
