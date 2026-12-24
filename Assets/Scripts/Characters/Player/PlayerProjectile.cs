using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace Characters.Player
{
	[RequireComponent(typeof(Rigidbody2D))]
	public class PlayerProjectile : MonoBehaviour
	{
		private Rigidbody2D _rigidBody;
		[FormerlySerializedAs("_Lifetime")] [SerializeField] private float _lifetime;
		
		private void Awake()
		{
			_rigidBody = GetComponent<Rigidbody2D>();
			StartCoroutine(DestroyAfterLifetime());
		}

		private IEnumerator DestroyAfterLifetime()
		{
			yield return new WaitForSeconds(_lifetime - 1f);
			yield return new WaitForSeconds(1f);
			
			Destroy(gameObject);
		}
		
		public void Initialize(float directionDeg, float speed)
		{
			_rigidBody.linearVelocity = transform.right * speed;
		}
	}
}
