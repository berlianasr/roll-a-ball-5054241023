using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
GameObject timer = GameObject.Find("Timer");
GameObject canvas = GameObject.Find("HUD Canvas");
Text timerText = timer != null ? timer.GetComponent<Text>() : null;
GameManager manager = GameObject.FindObjectOfType<GameManager>();
return new { Scene = SceneManager.GetActiveScene().name, TimerExists = timer != null, TimerText = timerText != null ? timerText.text : "missing", TimerRect = timerText != null ? timerText.rectTransform.anchoredPosition.ToString() : "missing", ManagerExists = manager != null };
