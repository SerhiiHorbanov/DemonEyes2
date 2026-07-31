using UnityEngine;

namespace LevelTimeline
{
	public class SpawnOnDistanceEvent : LevelEvent
	{
		[SerializeField] private float _Distance;
		[SerializeField] private float _DistanceVariation;
		[SerializeField] private GameObject _Prefab;
		
		private float HalfDistanceVariation => _DistanceVariation * 0.5f;
		
		public override void Execute()
		{
			float distance = (_Distance + Random.Range(-HalfDistanceVariation, HalfDistanceVariation));
			
			float directionAngleRad = Random.Range(0, Mathf.PI * 2);
			Vector2 spawnDirection = new(Mathf.Cos(directionAngleRad), Mathf.Sin(directionAngleRad));
			
			Vector2 spawnPosition = spawnDirection * distance;
			
			Instantiate(_Prefab, spawnPosition, Quaternion.identity);
		}
	}
}
