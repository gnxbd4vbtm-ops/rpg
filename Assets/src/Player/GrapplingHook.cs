using UnityEditor.EventSystems;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
	[RequireComponent(typeof(Player))]
	public class GrapplingHook : MonoBehaviour
	{
		[SerializeField] public LayerMask grappleLayer;
		[SerializeField] public Transform tip;

		private Player playerScript;

		public bool grappling
		{
			get; private set;
		}

		private Vector3 point;

		private void Awake()
		{
			playerScript = GetComponent<Player>();

			playerScript.distanceJoint.enabled = false;
			playerScript.lineRenderer.enabled = false;
		}

		private void Update()
		{
			if (playerScript.grappleAction.WasPressedThisFrame())
			{
				point = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

				if (Physics2D.OverlapCircle(point, 0.1f, grappleLayer))
				{
					grappling = true;
					playerScript.lineRenderer.SetPosition(0, tip.position);
					playerScript.lineRenderer.SetPosition(1, point);

					playerScript.distanceJoint.enabled = true;
					playerScript.distanceJoint.connectedAnchor = point;
				}
			}

			if (playerScript.grappleAction.WasReleasedThisFrame())
			{
				grappling = false;

				playerScript.lineRenderer.enabled = false;
				playerScript.distanceJoint.enabled = false;
			}
			if (grappling)
			{
				playerScript.lineRenderer.SetPosition(0, tip.position);
				playerScript.lineRenderer.SetPosition(1, point);
			}

		}
	}
}
