using LevelTimeline;
using Tools;
using UnityEngine;

namespace Characters.Hand
{
    [CreateAssetMenu(fileName = "New Hand Layout Transition LevelEvent", menuName = "ScriptableObjects/LevelEvents/Hand Layout Transition Level")]
    public class HandLayoutTransitionEvent : LevelEvent
    {
        [SerializeField] public HandsLayout Layout;
        
        public override void Execute() 
            => EventBus<HandLayoutTransitionEvent>.Invoke(this);
    }
}