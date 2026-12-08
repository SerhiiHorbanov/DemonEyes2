using UnityEngine;

namespace Characters.Centipede
{
    public class CentipedeController : MonoBehaviour
    {
        [SerializeField] private CentipedeHead _head;

        [SerializeField] private float _circlingRadius;
        
        private void FixedUpdate()
        {
            var circlingDirection = CalculateCirclingDirection();
            _head.SetDirection(circlingDirection);
        }

        private Vector2 CalculateCirclingDirection()
        {
            Vector2 perpendicularToCenter = new  Vector2(transform.position.y, -transform.position.x).normalized;
            Vector2 toCorrectDistanceFromCenter = transform.position.normalized * _circlingRadius - transform.position;
            Vector2 circlingDirection = (perpendicularToCenter.normalized + toCorrectDistanceFromCenter).normalized;
            return circlingDirection;
        }
    }
}