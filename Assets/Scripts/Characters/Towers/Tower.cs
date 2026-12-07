using Characters.Boids;
using UnityEngine;
using UnityEngine.Serialization;

namespace Characters.Towers
{
	[RequireComponent(typeof(Rigidbody2D))]
	[RequireComponent(typeof(BoidFactory))]
	public class Tower : MonoBehaviour
	{
		private Vector2 _targetPosition;
		[FormerlySerializedAs("_Speed")] public float Speed;
		[SerializeField] private int _heartsLeft;
		
		private Rigidbody2D _rigidBody;
		private BoidFactory _boidFactory;

		private void Awake()
		{
			_rigidBody = GetComponent<Rigidbody2D>();
			_boidFactory = GetComponent<BoidFactory>();
		}
		
		public void SpawnBoid()
		{
			_boidFactory.InstantiateAndInitializeBoid();
		}

		private void FixedUpdate()
		{
			Vector2 deltaPosition = _targetPosition - (Vector2)transform.position;
			Vector2 direction = deltaPosition.normalized;
			
			_rigidBody.linearVelocity = direction * Speed;

			if (_heartsLeft <= 0)
				Die();
		}

		private void Die()
		{
			Destroy(gameObject);
		}

		public void MoveTowards(Vector2 target)
		{
			_targetPosition = target;
		}
		
		public void DecrementHearts()
		{
			_heartsLeft -= 1;
		}
	}
}
