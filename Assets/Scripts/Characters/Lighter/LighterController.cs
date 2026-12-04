using UnityEngine;
using Random = UnityEngine.Random;

public class LighterController : MonoBehaviour
{
    [SerializeField] private Lighter _lighter;
    [SerializeField] private Transform _target;
    private Vector3 _offset;
    
    private float _parallelSwaySpeed;
    private float _parallelSwayAmplitude;
    
    private float _perpendicularSwaySpeed;
    private float _perpendicularSwayAmplitude;
    private float _perpendicularSwayOffset;

    [SerializeField] private float _approachingSpeed;
    [SerializeField] private float _initialDistance;
    
    [SerializeField] private float _maxParallelSwaySpeed;
    [SerializeField] private float _minParallelSwaySpeed;
    [SerializeField] private float _maxParallelSwayAmplitude;
    [SerializeField] private float _minParallelSwayAmplitude;
    
    [SerializeField] private float _maxPerpendicularSwaySpeed;
    [SerializeField] private float _minPerpendicularSwaySpeed;
    [SerializeField] private float _maxPerpendicularSwayAmplitude;
    [SerializeField] private float _minPerpendicularSwayAmplitude;

    private void Awake()
    {
        AttachToLighter(_lighter);
    }

    private void RandomizeSway()
    {
        _parallelSwaySpeed = Random.Range(_minParallelSwaySpeed, _maxParallelSwaySpeed);
        _parallelSwayAmplitude = Random.Range(_minParallelSwayAmplitude, _maxParallelSwayAmplitude);
        _perpendicularSwaySpeed = Random.Range(_minPerpendicularSwaySpeed, _maxPerpendicularSwaySpeed);
        _perpendicularSwayAmplitude = Random.Range(_minPerpendicularSwayAmplitude, _maxPerpendicularSwayAmplitude);
        _perpendicularSwayOffset = Random.Range(0, Mathf.PI);
    }

    private void LateUpdate()
    {
        Vector2 parallelSway = Vector2.Normalize(_offset);
        parallelSway *= _parallelSwayAmplitude;
        parallelSway *= Mathf.Sin(Time.time * _parallelSwaySpeed);
        
        Vector2 perpendicularSway = Vector2.Normalize(new Vector2(_offset.y, -_offset.x));
        perpendicularSway *= _perpendicularSwayAmplitude;
        perpendicularSway *= Mathf.Sin(Time.time * _perpendicularSwaySpeed + _perpendicularSwayOffset);
        
        _lighter.SetPositionAndLookAt(_target.position + _offset + (Vector3)parallelSway + (Vector3)perpendicularSway, _target.position);
        float distance = _offset.magnitude;
        distance -= _approachingSpeed * Time.deltaTime;
        _offset = _offset.normalized * distance;
    }

    private void AttachToLighter(Lighter lighter)
    {
        _lighter = lighter;
        RandomizeSway();
        float offsetAngle = Random.Range(0, Mathf.PI * 2);
        _offset = _initialDistance * new Vector2(Mathf.Cos(offsetAngle), Mathf.Sin(offsetAngle));
    }
}
