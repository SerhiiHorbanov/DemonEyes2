using UnityEngine;
using UnityEngine.Serialization;

namespace Characters.Player
{
	public class PlayerProjectileFactory : MonoBehaviour
	{
		[FormerlySerializedAs("_ProjectilePrefab")] [SerializeField] private GameObject _projectilePrefab;
		
		public void SpawnProjectile(float directionDeg, float speed)
		{
			Quaternion rotation = Quaternion.Euler(0, 0, directionDeg);
			GameObject projectile = Instantiate(_projectilePrefab, transform.position, rotation);
			PlayerProjectile playerProjectile = projectile.GetComponent<PlayerProjectile>();
			
			if (playerProjectile == null)
			{
				Debug.LogError("no PlayerProjectile component was found on a prefab in PlayerProjectileFactory");
				return;
			}

			playerProjectile.Initialize(directionDeg, speed);
		}
	}
}
