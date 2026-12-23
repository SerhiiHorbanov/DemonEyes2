using System.Collections.Generic;
using UnityEngine;

namespace Tools
{
    public class AudioSourcePool : MonoBehaviour
    {
        [SerializeField] public bool DestroyAfterAllStoppedPlaying;
        [SerializeField] private GameObject _SourcePrefab;
        private readonly List<AudioSource> _sources = new();
        
        public void TryPlayEmptySource()
            => PlayEmptySource();
        
        public bool PlayEmptySource()
        {
            foreach (AudioSource source in _sources)
            {
                if (source.isPlaying)
                    continue;
                
                source.Play();
                return true;
            }
            
            return false;
        }

        public void PlayEnsured()
        {
            if (PlayEmptySource())
                return;
            
            GameObject sourceObject = Instantiate(_SourcePrefab, transform);
            AudioSource source = sourceObject.GetComponent<AudioSource>();
            if (source == null)
            {
                Debug.LogError("Audio Source component was not found on a prefab used in AudioSourcePool");
            }
            
            _sources.Add(source);
            source.Play();
        }
        
        public bool IsPlaying()
        {
            foreach (AudioSource source in _sources)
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
