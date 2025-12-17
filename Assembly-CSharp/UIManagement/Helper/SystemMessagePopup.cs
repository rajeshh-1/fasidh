using System;
using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIManagement.Helper
{
	// Token: 0x020001E6 RID: 486
	public class SystemMessagePopup : BaseUIView
	{
		// Token: 0x06000C1C RID: 3100 RVA: 0x00022AC4 File Offset: 0x00020CC4
		public void Show(string header, string message, bool closable, string confirm, Texture2D texture2D, UnityAction cb)
		{
			base.gameObject.SetActive(true);
			this.headerText.text = header;
			this.messageText.text = message;
			this.confirmText.text = confirm;
			if (this.buttonOk != null)
			{
				this.buttonOk.gameObject.SetActive(true);
			}
			if (this.buttonClose != null)
			{
				this.buttonClose.gameObject.SetActive(closable);
			}
			if (this.rawImage)
			{
				this.rawImage.gameObject.SetActive(texture2D != null);
				if (texture2D != null)
				{
					this.rawImage.texture = texture2D;
					AspectRatioFitter component = this.rawImage.GetComponent<AspectRatioFitter>();
					component.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
					component.aspectRatio = (float)texture2D.width / (float)texture2D.height;
				}
			}
			this.buttonCallback = cb;
			this.RebuildLayout();
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00022BB4 File Offset: 0x00020DB4
		public void Show(string header, string message, bool closable, string confirm, UnityAction cb)
		{
			base.gameObject.SetActive(true);
			this.headerText.text = header;
			this.messageText.text = message;
			this.confirmText.text = confirm;
			if (this.buttonOk != null)
			{
				this.buttonOk.gameObject.SetActive(true);
			}
			if (this.buttonClose != null)
			{
				this.buttonClose.gameObject.SetActive(closable);
			}
			if (this.rawImage)
			{
				this.rawImage.gameObject.SetActive(false);
			}
			this.buttonCallback = cb;
			this.RebuildLayout();
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00022C5C File Offset: 0x00020E5C
		public void Show(string header, string message, bool closable, UnityAction cb)
		{
			base.gameObject.SetActive(true);
			this.headerText.text = header;
			this.messageText.text = message;
			this.confirmText.SafeText(I2L.ok);
			if (this.buttonOk != null)
			{
				this.buttonOk.gameObject.SetActive(true);
			}
			if (this.buttonClose != null)
			{
				this.buttonClose.gameObject.SetActive(closable);
			}
			if (this.rawImage)
			{
				this.rawImage.gameObject.SetActive(false);
			}
			this.buttonCallback = cb;
			this.RebuildLayout();
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00022D08 File Offset: 0x00020F08
		public void ShowNotice(string header, string message, bool showButtonOk, UnityAction cb)
		{
			base.gameObject.SetActive(true);
			this.headerText.text = header;
			this.messageText.text = message;
			this.confirmText.SafeText(I2L.ok);
			if (this.buttonOk != null)
			{
				this.buttonOk.gameObject.SetActive(showButtonOk);
			}
			if (this.buttonClose != null)
			{
				this.buttonClose.gameObject.SetActive(true);
			}
			if (this.rawImage)
			{
				this.rawImage.gameObject.SetActive(false);
			}
			this.buttonCallback = cb;
			this.RebuildLayout();
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00022DB3 File Offset: 0x00020FB3
		private void RebuildLayout()
		{
			if (this.messageText != null)
			{
				base.StartCoroutine(this.<RebuildLayout>g__Rebuild|11_0());
			}
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00022DD0 File Offset: 0x00020FD0
		public void OnOKButtonClicked()
		{
			if (this.buttonCallback != null)
			{
				this.buttonCallback();
				this.buttonCallback = null;
			}
			this.Hide();
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnRebuildedLayout()
		{
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00022DF2 File Offset: 0x00020FF2
		[CompilerGenerated]
		private IEnumerator <RebuildLayout>g__Rebuild|11_0()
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

		// Token: 0x04000757 RID: 1879
		[SerializeField]
		protected TextMeshProUGUI headerText;

		// Token: 0x04000758 RID: 1880
		[SerializeField]
		protected TextMeshProUGUI messageText;

		// Token: 0x04000759 RID: 1881
		[SerializeField]
		protected TextMeshProUGUI confirmText;

		// Token: 0x0400075A RID: 1882
		[SerializeField]
		protected RawImage rawImage;

		// Token: 0x0400075B RID: 1883
		[SerializeField]
		protected Button buttonClose;

		// Token: 0x0400075C RID: 1884
		[SerializeField]
		protected Button buttonOk;

		// Token: 0x0400075D RID: 1885
		private UnityAction buttonCallback;
	}
}
