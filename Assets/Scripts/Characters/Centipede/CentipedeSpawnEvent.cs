using LevelTimeline;
using UnityEngine;

namespace Characters.Centipede
{
    [CreateAssetMenu(fileName = "New Centipede Spawn LevelEvent", menuName = "ScriptableObjects/LevelEvents/Centipede Spawn")]
    public class CentipedeSpawnEvent : LevelEvent
    {
        [SerializeField] private GameObject _centipedePrefab;
        
        public override void Execute()
        {
            GameObject centipede = Instantiate(_centipedePrefab);
            CentipedeHead head = centipede.GetComponentInChildren<CentipedeHead>();
            head.transform.position = ArenaArea.Instance.GetRandomEdgePosition();
        }
    }
}