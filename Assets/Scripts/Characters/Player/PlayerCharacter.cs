using UnityEngine;
using UnityEngine.Serialization;

namespace Characters.Player
{
    public class PlayerCharacter : MonoBehaviour
    {
        public static PlayerCharacter Instance { get; private set; }
        
        private PlayerMovement _movement;
        private IDamageable _damageTakingBehaviour;
    
        [FormerlySerializedAs("_PrimaryAbility")] [SerializeField] private PlayerAbility _primaryAbility;
        [FormerlySerializedAs("_SecondaryAbility")] [SerializeField] private PlayerAbility _secondaryAbility;
    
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
            _primaryAbility?.Activate();
        }
        
        public void DeactivatePrimaryAbility()
        {
            _primaryAbility?.Deactivate();
        }

        public void ActivateSecondaryAbility()
        {
            _secondaryAbility?.Activate();
        }

        public void DeactivateSecondaryAbility()
        {
            _secondaryAbility?.Deactivate();
        }
    }
}
