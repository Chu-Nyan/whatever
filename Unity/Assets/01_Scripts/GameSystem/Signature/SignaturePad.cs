using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Whatever.GameSystems
{
    public class SignaturePad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RawImage _image;
        [SerializeField] private int _textureWidth = 512;
        [SerializeField] private int _textureHeight = 256;
        [SerializeField] private int _brushRadius = 2;
        [SerializeField] private float _minPointDistance = 2f;
        [SerializeField] private Color32 _brushColor = new Color32(0, 0, 0, 255);
        [SerializeField] private Color32 _backgroundColor = new Color32(255, 255, 255, 0);

        private SignatureData _data;
        private List<SignaturePoint> _currentStroke;
        private Texture2D _texture;
        private Color32[] _pixels;
        private Vector2 _lastPixel;

        public event Action<int> PadChanged;

        public SignatureData Data => _data;

        private void Awake()
        {
            _data = new();
            _texture = new Texture2D(_textureWidth, _textureHeight, TextureFormat.RGBA32, false);
            _texture.filterMode = FilterMode.Bilinear;
            _pixels = new Color32[_textureWidth * _textureHeight];
            _image.texture = _texture;
            _image.color = Color.white;
            ClearPixels();
            ApplyTexture();
        }

        public void SetData(SignatureData data)
        {
            _data = data;
            _currentStroke = null;
            Redraw();
            ApplyTexture();
            PadChanged?.Invoke(_data.Strokes.Count);
        }

        public void Clear()
        {
            _data.Strokes.Clear();
            _currentStroke = null;
            ClearPixels();
            ApplyTexture();
            PadChanged?.Invoke(_data.Strokes.Count);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (TryGetNormalized(eventData, out Vector2 normalized) == false)
                return;

            _currentStroke = new List<SignaturePoint>();
            AddPoint(normalized);
            Stamp(_lastPixel);
            ApplyTexture();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_currentStroke == null)
                return;
            if (TryGetNormalized(eventData, out Vector2 normalized) == false)
                return;
            if (Vector2.Distance(ToPixel(normalized), _lastPixel) < _minPointDistance)
                return;

            Vector2 from = _lastPixel;
            AddPoint(normalized);
            DrawLine(from, _lastPixel);
            ApplyTexture();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_currentStroke == null)
                return;

            _data.Strokes.Add(_currentStroke);
            _currentStroke = null;
            PadChanged?.Invoke(_data.Strokes.Count);
        }

        private bool TryGetNormalized(PointerEventData eventData, out Vector2 normalized)
        {
            normalized = default;
            RectTransform rectTransform = _image.rectTransform;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 local) == false)
                return false;

            Rect rect = rectTransform.rect;
            normalized = new Vector2(Mathf.Clamp01((local.x - rect.xMin) / rect.width), Mathf.Clamp01((local.y - rect.yMin) / rect.height));
            return true;
        }

        private void AddPoint(Vector2 normalized)
        {
            _currentStroke.Add(new SignaturePoint { x = normalized.x, y = normalized.y });
            _lastPixel = ToPixel(normalized);
        }

        private Vector2 ToPixel(Vector2 normalized)
        {
            return new Vector2(normalized.x * (_textureWidth - 1), normalized.y * (_textureHeight - 1));
        }

        private void Redraw()
        {
            ClearPixels();

            foreach (List<SignaturePoint> stroke in _data.Strokes)
            {
                if (stroke.Count == 0) continue;

                Vector2 prev = ToPixel(new Vector2(stroke[0].x, stroke[0].y));
                Stamp(prev);

                for (int i = 1; i < stroke.Count; i++)
                {
                    Vector2 current = ToPixel(new Vector2(stroke[i].x, stroke[i].y));
                    DrawLine(prev, current);
                    prev = current;
                }
            }
        }

        private void DrawLine(Vector2 from, Vector2 to)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(from, to));
            for (int i = 0; i <= steps; i++)
            {
                Stamp(Vector2.Lerp(from, to, steps == 0 ? 0f : (float)i / steps));
            }
        }

        private void Stamp(Vector2 center)
        {
            int cx = Mathf.RoundToInt(center.x);
            int cy = Mathf.RoundToInt(center.y);
            int sqrRadius = _brushRadius * _brushRadius;

            for (int y = -_brushRadius; y <= _brushRadius; y++)
            {
                int py = cy + y;
                if (py < 0 || py >= _textureHeight) continue;

                for (int x = -_brushRadius; x <= _brushRadius; x++)
                {
                    int px = cx + x;
                    if (px < 0 || px >= _textureWidth) continue;
                    if (x * x + y * y > sqrRadius) continue;

                    _pixels[py * _textureWidth + px] = _brushColor;
                }
            }
        }

        private void ApplyTexture()
        {
            _texture.SetPixels32(_pixels);
            _texture.Apply();
        }

        private void ClearPixels()
        {
            for (int i = 0; i < _pixels.Length; i++)
            {
                _pixels[i] = _backgroundColor;
            }
        }
    }
}
