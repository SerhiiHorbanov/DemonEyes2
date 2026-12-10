using LevelTimeline;
using UnityEngine;

namespace Characters.Rose
{
    [CreateAssetMenu(fileName = "New Rose Spawn LevelEvent", menuName = "ScriptableObjects/LevelEvents/Rose Spawn")]
    public class RoseSpawnEvent : LevelEvent
    {
        [SerializeField] private GameObject _rosePrefab;
        
        public override void Execute()
        {
            Vector2 spawnPosition = ArenaArea.Instance.GetRandomPositionInside();
            
            Instantiate(_rosePrefab, spawnPosition, Quaternion.identity);
        }
    }
}