using System;
using UnityEngine;

namespace Characters.Boids
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Boid))]
    public class BoidAnimatorSpeedController : MonoBehaviour
    {
	    private Boid _boid;
	    private Animator _animator;
	    private float _previousRotation;

	    private readonly static int LegsAnimationSpeedHash = Animator.StringToHash("Legs Speed");
	    private readonly static int BodyAnimationStateHash = Animator.StringToHash("Body Speed");
	    private readonly static int ClawsAnimationStateHash = Animator.StringToHash("Claws Speed");
	    
	    [SerializeField] private float _baseLegAnimationSpeed;
	    [SerializeField] private float _legAnimationSpeedRelationToSpeed;
	    
	    [SerializeField] private float _baseBodyAnimationSpeed;
	    [SerializeField] private float _bodyAnimationSpeedRelationToRotation;

	    [SerializeField] private float _baseClawsAnimationSpeed;
	    [SerializeField] private float _clawsAnimationSpeedRelationToDistanceToTarget;
	    [SerializeField] private float _maxClawsAnimationSpeed;
	    
	    private void Awake()
	    {
		    _animator = GetComponent<Animator>();
		    _boid = GetComponent<Boid>();
		    _previousRotation = transform.eulerAngles.z;
	    }

	    private void FixedUpdate()
	    {
		    UpdateBodyAnimationSpeed();

		    UpdateLegsAnimationSpeed();

		    UpdateClawsAnimationSpeed();
		    
		    _previousRotation = transform.eulerAngles.z;
	    }
	    
	    private void UpdateBodyAnimationSpeed()
	    {
		    float newRotation = transform.eulerAngles.z;
		    float deltaRotation = (_previousRotation - newRotation) * Time.fixedDeltaTime;
		    
		    _previousRotation = newRotation;

		    float bodySpeed = _baseBodyAnimationSpeed + Mathf.Abs(deltaRotation) * _bodyAnimationSpeedRelationToRotation;
		    _animator.SetFloat(BodyAnimationStateHash, bodySpeed);
	    }
	    
	    private void UpdateLegsAnimationSpeed()
	    {
		    float speed = _boid.Speed;
		    float legsSpeed = _baseLegAnimationSpeed + speed * _legAnimationSpeedRelationToSpeed;
		    _animator.SetFloat(LegsAnimationSpeedHash, legsSpeed);
	    }
	    
	    private void UpdateClawsAnimationSpeed()
	    {
		    float distanceToTarget = _boid.DistanceToTarget;
		    float clawsSpeed =  _baseClawsAnimationSpeed + (_clawsAnimationSpeedRelationToDistanceToTarget / distanceToTarget);
		    clawsSpeed = Math.Min(clawsSpeed, _maxClawsAnimationSpeed);
		    _animator.SetFloat(ClawsAnimationStateHash, clawsSpeed);
	    }
    }
}
