using System.Collections.Generic;
using Game.ReadOnly;
using UnityEngine;

namespace Game
{
    public class BoardModel
    {
        private readonly int _columns;
        private readonly int _rows;
        private readonly ItemConfigSO[,] _grid;

        public int Columns => _columns;
        public int Rows => _rows;

        public BoardModel(int columns, int rows)
        {
            _columns = columns;
            _rows = rows;
            _grid = new ItemConfigSO[columns, rows];
        }

        public bool IsCellEmpty(Vector2Int coords) => _grid[coords.x, coords.y] == null;

        public ItemConfigSO GetItem(Vector2Int coords) => _grid[coords.x, coords.y];

        public void SetItem(Vector2Int coords, ItemConfigSO config)
        {
            _grid[coords.x, coords.y] = config;
        }

        public void RemoveItem(Vector2Int coords)
        {
            _grid[coords.x, coords.y] = null;
        }

        public bool TryGetRandomEmptyCell(out Vector2Int emptyCoords)
        {
            List<Vector2Int> emptyCells = new();

            for (int x = 0; x < _columns; x++)
            {
                for (int y = 0; y < _rows; y++)
                {
                    if (_grid[x, y] == null)
                        emptyCells.Add(new Vector2Int(x, y));
                }
            }

            if (emptyCells.Count == 0)
            {
                emptyCoords = -Vector2Int.one;
                return false;
            }

            emptyCoords = emptyCells[UnityEngine.Random.Range(0, emptyCells.Count)];
            return true;
        }
    }
}