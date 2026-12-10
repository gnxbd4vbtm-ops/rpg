
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace Player
{
	[RequireComponent(typeof(Player))]
	public class Movement : MonoBehaviour
	{
		private Player playerScript;

		private void Awake()
		{
			playerScript = GetComponent<Player>();
		}

		private void FixedUpdate()
		{
			if (playerScript.currentState == State.Grappling)
			{
				playerScript.rb.linearVelocity = Vector2.zero;
				return;
			}

			Vector2 input = playerScript.moveAction.ReadValue<Vector2>();

			playerScript.rb.linearVelocity = new Vector2(input.x * playerScript.moveSpeed, playerScript.rb.linearVelocity.y);

			if (input.x != 0f)
				playerScript.currentState = State.Moving;
			else
				playerScript.currentState = State.Idle;
		}

	}
}
