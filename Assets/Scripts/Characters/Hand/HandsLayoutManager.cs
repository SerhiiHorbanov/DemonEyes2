using System;
using System.Collections.Generic;
using Unity.Mathematics.Geometry;
using UnityEngine;

namespace Characters.Hand
{
    public class HandsLayoutManager : MonoBehaviour
    {
        [SerializeField] private HandsLayout _initialLayout;
        [SerializeField] private GameObject _handPrefab;
        [SerializeField] private GameObject _controllerPrefab;
        [SerializeField] private Transform _targetTransform;
        private List<HandController> _handControllers = new();

        public void Awake()
        {
            ApplyLayout(_initialLayout);
        }

        private void ApplyLayout(HandsLayout initialLayout)
        {
            _handControllers.Clear();
            foreach (MinMaxAABB bounds in initialLayout.Boxes)
            {
                GameObject handGameObject = Instantiate(_handPrefab);
                GameObject controllerGameObject = Instantiate(_controllerPrefab);
                HandController controller = controllerGameObject.GetComponent<HandController>();
                Hand hand = handGameObject.GetComponent<Hand>();

                if (controller == null)
                {
                    Debug.LogError($"HandController component was not found on a prefab used in HandsLayoutManager");
                    continue;
                }

                if (hand == null)
                {
                    Debug.LogError($"Hand component was not found on a prefab used in HandsLayoutManager");
                    continue;
                }
                
                controller.SetTarget(_targetTransform);
                controller.SetHand(hand);
                handGameObject.transform.position = bounds.Center;
                controller.ApplyLayoutBox(bounds);
                _handControllers.Add(controller);
            }
        }
    }
}