
using UnityEngine;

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


	}
}
