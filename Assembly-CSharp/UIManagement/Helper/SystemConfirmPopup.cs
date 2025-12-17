using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIManagement.Helper
{
	// Token: 0x020001E3 RID: 483
	public class SystemConfirmPopup : BaseUIView
	{
		// Token: 0x06000C0B RID: 3083 RVA: 0x00022804 File Offset: 0x00020A04
		public void Show(string title, string message, bool closable, string confirm, string cancel, UnityAction<bool> cb)
		{
			base.gameObject.SetActive(true);
			this.titleText.text = title;
			this.messageText.text = message;
			this.confirmText.text = confirm;
			this.cancelText.text = cancel;
			this.confirmCallback = cb;
			this.cancelText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(cancel));
			this.confirmText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(confirm));
			if (this.buttonClose)
			{
				this.buttonClose.gameObject.SetActive(closable);
			}
			base.StartCoroutine(this.RebuildLayout());
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x000228CA File Offset: 0x00020ACA
		protected IEnumerator RebuildLayout()
		{
			yield return new WaitForEndOfFrame();
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.messageText.rectTransform);
			yield return new WaitForEndOfFrame();
			LayoutGroup[] componentsInParent = this.messageText.GetComponentsInParent<LayoutGroup>();
			for (int i = 0; i < componentsInParent.Length; i++)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)componentsInParent[i].transform);
			}
			this.OnRebuildedLayout();
			yield break;
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x000228D9 File Offset: 0x00020AD9
		public virtual void OnOKButtonClicked()
		{
			UnityAction<bool> unityAction = this.confirmCallback;
			if (unityAction != null)
			{
				unityAction(true);
			}
			this.Hide();
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x000228F3 File Offset: 0x00020AF3
		public virtual void OnCancelButtonClicked()
		{
			UnityAction<bool> unityAction = this.confirmCallback;
			if (unityAction != null)
			{
				unityAction(false);
			}
			this.Hide();
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnRebuildedLayout()
		{
		}

		// Token: 0x04000749 RID: 1865
		[SerializeField]
		protected TextMeshProUGUI titleText;

		// Token: 0x0400074A RID: 1866
		[SerializeField]
		protected TextMeshProUGUI messageText;

		// Token: 0x0400074B RID: 1867
		[SerializeField]
		protected TextMeshProUGUI confirmText;

		// Token: 0x0400074C RID: 1868
		[SerializeField]
		protected TextMeshProUGUI cancelText;

		// Token: 0x0400074D RID: 1869
		[SerializeField]
		protected Button buttonClose;

		// Token: 0x0400074E RID: 1870
		private UnityAction<bool> confirmCallback;
	}
}
