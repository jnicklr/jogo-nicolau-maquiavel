using System.Collections;
using TMPro;
using UnityEngine;
using ThePrince.Kingdom;

namespace ThePrince.UI
{
    /// <summary>
    /// Uma linha do painel do principado: nome da variável + valor atual,
    /// com flash verde/vermelho quando o valor muda.
    /// </summary>
    public class VariableRowUI : MonoBehaviour
    {
        public KingdomVariable variable;
        public TMP_Text labelText;
        public TMP_Text valueText;
        public Color normalColor = Color.white;
        public Color increaseColor = new Color(0.49f, 0.80f, 0.45f);
        public Color decreaseColor = new Color(0.85f, 0.39f, 0.42f);
        public float flashDuration = 0.8f;

        private Coroutine _flashRoutine;

        public void SetValueImmediate(int value)
        {
            valueText.text = value.ToString();
            valueText.color = normalColor;
        }

        public void SetValue(int oldValue, int newValue)
        {
            valueText.text = newValue.ToString();

            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
                _flashRoutine = null;
            }

            if (!gameObject.activeInHierarchy)
            {
                valueText.color = normalColor;
                return;
            }

            Color flashColor = newValue >= oldValue ? increaseColor : decreaseColor;
            _flashRoutine = StartCoroutine(FlashRoutine(flashColor));
        }

        private IEnumerator FlashRoutine(Color flashColor)
        {
            valueText.color = flashColor;
            yield return new WaitForSeconds(flashDuration * 0.5f);

            float elapsed = 0f;
            float fadeTime = flashDuration * 0.5f;
            while (elapsed < fadeTime)
            {
                elapsed += Time.deltaTime;
                valueText.color = Color.Lerp(flashColor, normalColor, elapsed / fadeTime);
                yield return null;
            }

            valueText.color = normalColor;
            _flashRoutine = null;
        }
    }
}
