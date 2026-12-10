
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Player))]
    public class Animations : MonoBehaviour
    {
        private Player playerScript;

        private void Awake()
        {
            playerScript = GetComponent<Player>();
        }
    }
}
