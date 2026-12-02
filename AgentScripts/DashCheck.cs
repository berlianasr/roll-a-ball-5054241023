using UnityEngine;
GameObject player = GameObject.Find("Player");
PlayerController controller = player.GetComponent<PlayerController>();
bool accepted = controller.TryDash();
return new { DashAccepted = accepted, Cooldown = controller.DashCooldownRemaining, GameEnded = GameManager.Instance.IsEnded };
