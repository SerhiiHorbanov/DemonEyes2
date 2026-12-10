using System.Collections.Generic;
using UnityEngine;

namespace Characters.Rose
{
    public class Rose : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _petals;
        private Health _health;
        [SerializeField] private float _maxColliderRadius;
        [SerializeField] private float _maxMinColliderRadius;
        [SerializeField] private float _healthForMaxColliderRadius;
        [SerializeField] private float _healthForMinColliderRadius;

        private void Awake()
        {
            _health = GetComponent<Health>();
        }

        public void UpdatePetalVisuals()
        {
            if (_petals.Count <= 0)
                return;
            
            Destroy(_petals[^1]);
            _petals.RemoveAt(_petals.Count - 1);
        }

        public void UpdateCollider()
        {
            
        }
    }
}