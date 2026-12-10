using System;
using System.Collections.Generic;
using Tools;
using UnityEngine;
using UnityEngine.Audio;

namespace Characters.Rose
{
    public class Rose : MonoBehaviour
    {
        private Health _health;
        private CircleCollider2D _collider;
        
        [SerializeField] private List<Animation> _animationPlayersOfPetals;

        [SerializeField] private SpriteRenderer _center;
        [SerializeField] private List<Color> _centerColorStages;
        private int _currentCenterColorStageIndex;

        [SerializeField] private AnimationCurve _colliderRadiusCurve;
        
        [SerializeField] private float _healthForMaxCollider;
        
        private int _discoloredPetalsAmount;
        
        [SerializeField] private AudioSourcePool _audioSourcePool;
        
        [SerializeField] private AnimationClip _petalDiscoloringClip;
        [SerializeField] private AnimationClip _petalFallingOffClip;
        
        private void Awake()
        {
            _collider = GetComponent<CircleCollider2D>();
            _health = GetComponent<Health>();
        }
        
        public void UpdatePetalVisuals()
        {
            if (_discoloredPetalsAmount < _animationPlayersOfPetals.Count)
            {
                PlayAnimationOnPetal(_discoloredPetalsAmount, _petalDiscoloringClip);
                
                _discoloredPetalsAmount++;
            }
            else if (_currentCenterColorStageIndex < _centerColorStages.Count) 
            {
                _center.color = _centerColorStages[_currentCenterColorStageIndex];
                _currentCenterColorStageIndex++;
            }
            else if (_animationPlayersOfPetals.Count > 0)
            {
                int idx = _animationPlayersOfPetals.Count - 1;
                PlayAnimationOnPetal(idx, _petalFallingOffClip);
                _animationPlayersOfPetals[idx].transform.parent = transform.parent;
                _animationPlayersOfPetals.RemoveAt(idx);
            }
        }
        
        private void PlayAnimationOnPetal(int petalIndex, AnimationClip clip)
        {
            Animation animationPlayer = _animationPlayersOfPetals[petalIndex].GetComponent<Animation>();

            if (animationPlayer != null)
                animationPlayer.PlayQueued(clip.name);
            else
                Debug.Log($"petal {_animationPlayersOfPetals[petalIndex]} has no animationPlayer");
        }

        public void UpdateCollider()
        {
            float radius = _colliderRadiusCurve.Evaluate(1 - _health.Hp / _healthForMaxCollider);
            _collider.radius = radius;
        }

        public void SeparateAudioSourcePool()
        {
            _audioSourcePool.transform.parent = transform.parent;
            _audioSourcePool.DestroyAfterAllStoppedPlaying = true;
        }
    }
}