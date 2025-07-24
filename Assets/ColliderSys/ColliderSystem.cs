using System;
using UnityEngine;

namespace ColliderSys
{
    public class ColliderSystem : MonoBehaviour
    {
        private WorldMaster _worldMaster;
        private Material Material;
        [SerializeField] private GroundCollider groundCollider;

        private void Awake()
        {
            _worldMaster = GetComponentInParent<WorldMaster>();
            Material = Resources.Load<Material>("Material/Ground");
        }

        private void Start()
        {
            groundCollider.CreateGroundCollider(_worldMaster.gridGen.GetGrid(), Material);
        }
    }
}