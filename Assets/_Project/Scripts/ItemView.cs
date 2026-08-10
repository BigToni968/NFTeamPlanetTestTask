using UnityEngine.EventSystems;
using UnityEngine.UI;
using Game.ReadOnly;
using UnityEngine;
using System;

namespace Game.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ItemView : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private CanvasGroup _canvasGroup;

        private ItemConfigSO _config;
        private RectTransform _rectTransform;
        private Transform _originalParent;

        public ItemConfigSO Config => _config;
        public Vector2Int Coords { get; private set; }

        public event Action<ItemView> OnItemClicked;
        public event Action<ItemView, Vector2> OnItemDropped;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Setup(ItemConfigSO config, Vector2Int coords)
        {
            _config = config;
            Coords = coords;
            _iconImage.sprite = config.Icon;
        }

        public void UpdatePosition(Vector2Int newCoords, Transform parent)
        {
            Coords = newCoords;
            transform.SetParent(parent);
            _rectTransform.anchoredPosition = Vector2.zero;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!eventData.dragging)
            {
                OnItemClicked?.Invoke(this);
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _originalParent = transform.parent;
            _canvasGroup.blocksRaycasts = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            _rectTransform.position = eventData.position;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _canvasGroup.blocksRaycasts = true;
            OnItemDropped?.Invoke(this, eventData.position);
        }

        public void ReturnToParent()
        {
            transform.SetParent(_originalParent);
            _rectTransform.anchoredPosition = Vector2.zero;
        }
    }
}