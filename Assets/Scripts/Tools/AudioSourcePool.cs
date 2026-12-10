using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tools
{
    public class AudioSourcePool : MonoBehaviour
    {
        [SerializeField] public bool WarnAboutBeingUnableToPlay = true;
        [SerializeField] public bool DestroyAfterAllStoppedPlaying;
        
        [FormerlySerializedAs("_Sources")] [SerializeField] public AudioSource[] Sources;

        public void TryPlayEmptySource()
            => PlayEmptySource();
        
        public bool PlayEmptySource()
        {
            foreach (AudioSource source in Sources)
            {
                if (source.isPlaying)
                    continue;
                
                source.Play();
                return true;
            }
            
            if (WarnAboutBeingUnableToPlay)
                Debug.LogWarning("No empty audio source found. Consider increasing pool size.");
            
            return false;
        }

        public bool IsPlaying()
        {
            foreach (AudioSource source in Sources)
            {
                if (source.isPlaying)
                    return true;
            }
            return false;
        }
        
        private void Update()
        {
            if (DestroyAfterAllStoppedPlaying && !IsPlaying())
            {
                Destroy(gameObject);
            }
        }
        
    }
}
