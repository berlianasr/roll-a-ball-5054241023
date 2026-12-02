using UnityEngine;
using UnityEngine.UI;
GameManager.Instance.Collect();
string before = GameObject.Find("Score").GetComponent<Text>().text;
GameManager.Instance.RestartGame();
return before;
