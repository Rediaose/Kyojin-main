using System;
using UnityEngine;

namespace ColliderSys
{
    public class ColliderSystem : MonoBehaviour
    {
        private WorldMaster _worldMaster;
        [SerializeField] private GroundCollider groundCollider;

        private void Awake()
        {
            _worldMaster = GetComponentInParent<WorldMaster>();
        }

        private void Start()
        {
            groundCollider.CreateGroundCollider(_worldMaster.gridGen.GetGrid());
        }
    }
}
