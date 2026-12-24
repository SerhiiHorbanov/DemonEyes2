using System;
using Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Characters.Player
{
	[RequireComponent(typeof(PlayerProjectileFactory))]
	[RequireComponent(typeof(PlayerAim))]
	public class AlphaShootingAbility : AbilityWithCooldown
	{
		private PlayerProjectileFactory _projectileFactory;
		private PlayerAim _aim;

		[SerializeField] private IAudioGenerator _shotAudioGenerator;
		[SerializeField] private float _spreadDeg;
		[SerializeField] private float _projectileSpeed;
		[SerializeField] private float _projectileSpeedSpread;
		[FormerlySerializedAs("_ShotAudio")] [SerializeField] private AudioSourcePool _shotAudio;

		private void Awake()
		{
			_projectileFactory = GetComponent<PlayerProjectileFactory>();
			_aim = GetComponent<PlayerAim>();
		}
		
		protected override void ActivateAfterCooldown()
		{
			float spreadOffset = Random.Range(0, _spreadDeg) - (_spreadDeg * 0.5f);
			float zRotationTowardsTarget = _aim.GetRotationDegTowardsTarget();
			float projectileZRotation = zRotationTowardsTarget + spreadOffset;
			
			float speedOffset = Random.Range(0, _projectileSpeedSpread) - (_projectileSpeedSpread * 0.5f);
			float speed = _projectileSpeed + speedOffset;
			
			_projectileFactory.SpawnProjectile(projectileZRotation, speed);
			
			_shotAudio.PlayEnsured();
		}

		private void OnDrawGizmosSelected()
		{
			float fromAngleRad = (transform.eulerAngles.z - _spreadDeg * 0.5f) * Mathf.Deg2Rad;
			Vector2 from = new Vector2(Mathf.Cos(fromAngleRad), Mathf.Sin(fromAngleRad));
			
			Handles.DrawWireArc(transform.position, new Vector3(0, 0, 1), from, _spreadDeg, 5f);
			Handles.DrawLine(transform.position, transform.position + (Vector3)(from * 5f));
			
			float spreadRad = _spreadDeg * Mathf.Deg2Rad;
			Vector2 to = new Vector2(Mathf.Cos(fromAngleRad + spreadRad), Mathf.Sin(fromAngleRad + spreadRad));
			Handles.DrawLine(transform.position, transform.position + (Vector3)(to * 5f));
		}
	}
}
