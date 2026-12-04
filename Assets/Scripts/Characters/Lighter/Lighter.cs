using Characters;
using UnityEngine;

public class Lighter : MonoBehaviour
{
    private Health _health;
    private Animation _animation;
    
    private void Awake()
    {
        _health = GetComponent<Health>();
        if (_health == null)
        {
            Debug.LogError($"No Health component attached to {gameObject.name}");
            return;
        }
    }

    public void SetPositionAndLookAt(Vector3 position, Vector3 lookAt)
    {
        transform.position = position;
        
        Vector2 relativePositionOfTarget = lookAt - position;
        float desiredRotation = Mathf.Atan2(relativePositionOfTarget.y, relativePositionOfTarget.x) * Mathf.Rad2Deg;
        
        transform.eulerAngles = new Vector3(0, 0, desiredRotation);
    }
}
