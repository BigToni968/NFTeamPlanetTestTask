using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Game.ReadOnly;
using UnityEngine;
using Game.UI;

namespace Game
{
    public class BoardController : MonoBehaviour
    {
        [SerializeField] private GameConfigSO _gameConfig;
        [SerializeField] private GridLayoutGroup _gridLayout;
        [SerializeField] private CellView _cellPrefab;
        [SerializeField] private ItemView _itemPrefab;

        private BoardModel _boardModel;
        private readonly Dictionary<Vector2Int, CellView> _cellViews = new();
        private readonly Dictionary<Vector2Int, ItemView> _itemViews = new();

        public GameConfigSO GameConfig => _gameConfig;

        private void Awake()
        {
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            _boardModel = new BoardModel(_gameConfig.Columns, _gameConfig.Rows);
            _gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _gridLayout.constraintCount = _gameConfig.Columns;

            for (int y = 0; y < _gameConfig.Rows; y++)
            {
                for (int x = 0; x < _gameConfig.Columns; x++)
                {
                    Vector2Int coords = new Vector2Int(x, y);
                    CellView cell = Instantiate(_cellPrefab, _gridLayout.transform);
                    cell.Init(coords);
                    _cellViews.Add(coords, cell);
                }
            }
        }

        public bool TrySpawnItem(ItemConfigSO config)
        {
            if (!_boardModel.TryGetRandomEmptyCell(out Vector2Int emptyCoords))
                return false;

            CreateItemAt(config, emptyCoords);
            return true;
        }

        private void CreateItemAt(ItemConfigSO config, Vector2Int coords)
        {
            _boardModel.SetItem(coords, config);

            CellView cellView = _cellViews[coords];
            ItemView itemView = Instantiate(_itemPrefab, cellView.transform);
            itemView.Setup(config, coords);

            itemView.OnItemClicked += HandleItemClick;
            itemView.OnItemDropped += HandleItemDrop;

            _itemViews.Add(coords, itemView);
        }

        private void HandleItemClick(ItemView item)
        {
            if (!item.Config.IsSpawner) return;

            ItemConfigSO droppedConfig = DropEvaluator.Evaluate(item.Config);
            if (droppedConfig != null)
            {
                TrySpawnItem(droppedConfig);
            }
        }

        private void HandleItemDrop(ItemView draggedItem, Vector2 screenPosition)
        {
            CellView targetCell = RaycastCell(screenPosition);

            if (targetCell == null || targetCell.Coords == draggedItem.Coords)
            {
                draggedItem.ReturnToParent();
                return;
            }

            Vector2Int sourceCoords = draggedItem.Coords;
            Vector2Int targetCoords = targetCell.Coords;

            if (_boardModel.IsCellEmpty(targetCoords))
            {
                MoveItem(sourceCoords, targetCoords);
            }
            else
            {
                ItemView targetItem = _itemViews[targetCoords];
                if (TryMerge(draggedItem, targetItem))
                {
                    // Мердж успешен
                }
                else
                {
                    draggedItem.ReturnToParent();
                }
            }
        }

        private void MoveItem(Vector2Int from, Vector2Int to)
        {
            ItemConfigSO config = _boardModel.GetItem(from);
            ItemView itemView = _itemViews[from];

            _boardModel.RemoveItem(from);
            _itemViews.Remove(from);

            _boardModel.SetItem(to, config);
            _itemViews.Add(to, itemView);

            itemView.UpdatePosition(to, _cellViews[to].transform);
        }

        private bool TryMerge(ItemView sourceItem, ItemView targetItem)
        {
            if (sourceItem.Config != targetItem.Config) return false;

            MergeChainSO chain = sourceItem.Config.IsSpawner
                ? _gameConfig.SpawnerItemsChain
                : _gameConfig.RegularItemsChain;

            ItemConfigSO nextConfig = chain.GetNextLevel(sourceItem.Config);
            if (nextConfig == null) return false;

            Vector2Int targetCoords = targetItem.Coords;
            Vector2Int sourceCoords = sourceItem.Coords;

            RemoveItemAt(sourceCoords);
            RemoveItemAt(targetCoords);

            CreateItemAt(nextConfig, targetCoords);
            return true;
        }

        private void RemoveItemAt(Vector2Int coords)
        {
            if (_itemViews.TryGetValue(coords, out ItemView itemView))
            {
                itemView.OnItemClicked -= HandleItemClick;
                itemView.OnItemDropped -= HandleItemDrop;
                Destroy(itemView.gameObject);
                _itemViews.Remove(coords);
            }

            _boardModel.RemoveItem(coords);
        }

        private CellView RaycastCell(Vector2 position)
        {
            PointerEventData eventData = new PointerEventData(EventSystem.current) { position = position };
            List<RaycastResult> results = new();
            EventSystem.current.RaycastAll(eventData, results);

            foreach (var result in results)
                if (result.gameObject.TryGetComponent<CellView>(out var cellView))
                    return cellView;

            return null;
        }
    }
}