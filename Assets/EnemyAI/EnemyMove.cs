using ColliderSys;
using GridGen;
using UnityEngine;
using Grid = GridGen.Grid;

namespace EnemyAI
{
    public class EnemyMove : MonoBehaviour
    {
        private Vector2 _targetPos;
        
        private WorldMaster _worldMaster;
        private GridGenerator _gridGen;
        private Grid _grid;
        
        private void Awake()
        {
            _worldMaster = GetComponentInParent<WorldMaster>();
            _gridGen = _worldMaster.gridGen;
        }
        
        // Start is called before the first frame update
        void Start()
        {
            _grid = _gridGen.GetGrid();
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
