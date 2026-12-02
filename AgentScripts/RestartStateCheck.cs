using UnityEngine;
using UnityEngine.UI;
GameObject player = GameObject.Find("Player");
return new { ScoreAfter = GameObject.Find("Score").GetComponent<Text>().text, Timer = GameObject.Find("Timer").GetComponent<Text>().text, PlayerPosition = player.transform.position.ToString(), GameEnded = GameManager.Instance.IsEnded };
