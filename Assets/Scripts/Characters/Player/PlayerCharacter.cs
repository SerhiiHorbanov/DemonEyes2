using UnityEngine;

namespace Characters.Player
{
    public class PlayerCharacter : MonoBehaviour
    {
        public static PlayerCharacter Instance { get; private set; }
        
        private PlayerMovement _movement;
        private IDamageable _damageTakingBehaviour;
    
        [SerializeField] private PlayerAbility _PrimaryAbility;
        [SerializeField] private PlayerAbility _SecondaryAbility;
    
        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            _damageTakingBehaviour = GetComponent<IDamageable>();

            if (Instance != null)
            {
                Debug.LogError($"Instance of {GetType()} already exists while trying to create a new one.");
                return;
            }
            Instance = this;
        }

        public void SetMoveDirection(Vector2 value)
        {
            _movement.SetMoveDirection(value);
        }

        public void ActivatePrimaryAbility()
        {
            _PrimaryAbility?.Activate();
        }
        
        public void DeactivatePrimaryAbility()
        {
            _PrimaryAbility?.Deactivate();
        }

        public void ActivateSecondaryAbility()
        {
            _SecondaryAbility?.Activate();
        }

        public void DeactivateSecondaryAbility()
        {
            _SecondaryAbility?.Deactivate();
        }
    }
}
