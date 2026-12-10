
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
	[RequireComponent(typeof(Rigidbody2D))]
	[RequireComponent(typeof(LineRenderer))]
	[RequireComponent(typeof(DistanceJoint2D))]

	public class Player : MonoBehaviour
	{
		[Header("Input")]
		[SerializeField] private InputActionAsset inputAction;
		public InputAction grappleAction
		{
			get;
			private set;
		}
		public InputAction moveAction
		{
			get;
			private set;
		}

		[Header("Components")]
		public State currentState = State.Idle;

		public Rigidbody2D rb
		{
			get; private set;
		}
		public LineRenderer lineRenderer
		{
			get; private set;
		}
		public DistanceJoint2D distanceJoint
		{
			get; private set;
		}

		public Movement movement
		{
			get; private set;
		}
		public GrapplingHook grapplingHook
		{
			get; private set;
		}
		public Animations animations
		{
			get; private set;
		}

		[Header("Stats")]
		public float moveSpeed;

		private void Awake()
		{
			rb = GetComponent<Rigidbody2D>();
			lineRenderer = GetComponent<LineRenderer>();
			distanceJoint = GetComponent<DistanceJoint2D>();

			movement = GetComponent<Movement>();
			grapplingHook = GetComponent<GrapplingHook>();
			animations = GetComponent<Animations>();

			grappleAction = inputAction.FindActionMap("Player").FindAction("Grapple");
			moveAction = inputAction.FindActionMap("Player").FindAction("Move");

		}

		private void OnEnable()
		{
			grappleAction.Enable();
		}

		private void OnDisable()
		{
			grappleAction.Disable();
		}
	}
	public enum State
	{
		Grappling,
		Moving,
		Idle,
		Sprinting,
	}
}
