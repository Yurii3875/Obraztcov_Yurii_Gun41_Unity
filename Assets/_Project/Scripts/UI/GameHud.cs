using UnityEngine;
using UnityEngine.UI;

namespace NeonBreach
{
    public sealed class GameHud : MonoBehaviour
    {
        private Text _healthText; private Text _weaponText; private Text _objectiveText; private RawImage _minimap; private GameObject _overlay; private Text _overlayText; private PlayerController _player;
        public void Initialize(PlayerController player)
        {
            _player = player;
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _healthText = Label("Health", new Vector2(18, -18), TextAnchor.UpperLeft, font, 24);
            _weaponText = Label("Weapon", new Vector2(18, -54), TextAnchor.UpperLeft, font, 18);
            _objectiveText = Label("Objective", new Vector2(18, -82), TextAnchor.UpperLeft, font, 17);
            _minimap = new GameObject("Minimap", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); _minimap.transform.SetParent(transform, false); RectTransform mapRect = _minimap.rectTransform; mapRect.anchorMin = mapRect.anchorMax = new Vector2(1, 1); mapRect.pivot = new Vector2(1, 1); mapRect.anchoredPosition = new Vector2(-18, -18); mapRect.sizeDelta = new Vector2(170, 170);
            _overlay = new GameObject("Overlay", typeof(RectTransform), typeof(Image)); _overlay.transform.SetParent(transform, false); RectTransform root = _overlay.GetComponent<RectTransform>(); root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one; root.offsetMin = root.offsetMax = Vector2.zero; _overlay.GetComponent<Image>().color = new Color(0f, 0f, 0f, .75f); _overlayText = Label("Overlay Text", Vector2.zero, TextAnchor.MiddleCenter, font, 28); _overlayText.transform.SetParent(_overlay.transform, false); RectTransform textRect = _overlayText.rectTransform; textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one; textRect.offsetMin = textRect.offsetMax = Vector2.zero;
            _player.Health.Changed += (value, maximum) => _healthText.text = "HP  " + value + " / " + maximum;
            _healthText.text = "HP  " + _player.Health.Current + " / " + _player.Health.Maximum;
            _player.GetComponent<WeaponController>().WeaponChanged += (weapon, magazine, reserve) => _weaponText.text = weapon + "   " + magazine + " / " + reserve;
        }
        public void SetMinimap(RenderTexture texture) => _minimap.texture = texture;
        public void SetObjective(string value) => _objectiveText.text = value;
        public void ShowOverlay(string value) { _overlay.SetActive(true); _overlayText.text = value; }
        public void HideOverlay() => _overlay.SetActive(false);
        private Text Label(string objectName, Vector2 position, TextAnchor anchor, Font font, int size)
        {
            GameObject result = new GameObject(objectName, typeof(RectTransform), typeof(Text)); result.transform.SetParent(transform, false); Text text = result.GetComponent<Text>(); text.font = font; text.fontSize = size; text.color = Color.white; text.alignment = anchor; RectTransform rect = text.rectTransform; rect.anchorMin = rect.anchorMax = anchor == TextAnchor.UpperLeft ? new Vector2(0, 1) : new Vector2(.5f, .5f); rect.pivot = anchor == TextAnchor.UpperLeft ? new Vector2(0, 1) : new Vector2(.5f, .5f); rect.anchoredPosition = position; rect.sizeDelta = new Vector2(600, 100); return text;
        }
    }
}
