using UnityEngine;

namespace Game.UI
{
    public class CellView : MonoBehaviour
    {
        private Vector2Int _coords;
        public Vector2Int Coords => _coords;

        public void Init(Vector2Int coords)
        {
            _coords = coords;
        }
    }
}