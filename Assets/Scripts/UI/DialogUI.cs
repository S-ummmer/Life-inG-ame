using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace DreamFarm.UI
{
    /// <summary>
    /// 对话 UI 控制器
    /// </summary>
    public class DialogUI : MonoBehaviour
    {
        [Header("引用")]
        public GameObject dialogPanel;
        public Text speakerNameText;
        public Text dialogText;
        public Image speakerPortrait;

        [Header("设置")]
        public float textSpeed = 0.05f; // 每个字符的显示时间

        private bool _isTyping = false;
        private Coroutine _typingCoroutine;

        public void ShowDialog(string speakerName, string dialog, Sprite portrait = null)
        {
            dialogPanel.SetActive(true);

            if (speakerNameText != null)
            {
                speakerNameText.text = speakerName;
            }

            if (speakerPortrait != null && portrait != null)
            {
                speakerPortrait.sprite = portrait;
                speakerPortrait.gameObject.SetActive(true);
            }
            else if (speakerPortrait != null)
            {
                speakerPortrait.gameObject.SetActive(false);
            }

            // 打字机效果
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
            }
            _typingCoroutine = StartCoroutine(TypeText(dialog));
        }

        public void HideDialog()
        {
            dialogPanel.SetActive(false);
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
            }
        }

        private IEnumerator TypeText(string text)
        {
            _isTyping = true;
            dialogText.text = "";

            foreach (char c in text)
            {
                dialogText.text += c;
                yield return new WaitForSeconds(textSpeed);
            }

            _isTyping = false;
        }

        public void SkipTyping()
        {
            if (_isTyping && _typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _isTyping = false;
            }
        }
    }
}
