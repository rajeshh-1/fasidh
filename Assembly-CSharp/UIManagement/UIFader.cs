using System;
using UIManagement.Helper;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIManagement
{
	// Token: 0x020001D2 RID: 466
	public class UIFader : MonoBehaviour
	{
		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00020FC7 File Offset: 0x0001F1C7
		public bool IsShowing
		{
			get
			{
				return this.imgFader.gameObject.activeInHierarchy;
			}
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00020FDC File Offset: 0x0001F1DC
		private void Start()
		{
			if (!this.enableBlur)
			{
				this.imgFader.color = this.color;
			}
			base.GetComponent<RectTransform>().sizeDelta = new Vector2((float)Screen.width, (float)Screen.height) * 1.1f;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00021028 File Offset: 0x0001F228
		private void Show()
		{
			bool flag = this.color.a > 0f;
			this.imgFader.gameObject.SetActive(flag);
			this.nonDrawingGraphic.gameObject.SetActive(!flag);
			Action<bool> onFaderChange = this.OnFaderChange;
			if (onFaderChange == null)
			{
				return;
			}
			onFaderChange(flag);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00021080 File Offset: 0x0001F280
		public void SetAlpha(float alpha)
		{
			this.color = this.imgFader.color;
			this.color.a = alpha;
			if (!this.enableBlur)
			{
				this.imgFader.color = this.color;
			}
			this.imgFader.gameObject.SetActive(alpha > 0f);
			this.nonDrawingGraphic.gameObject.SetActive(this.color.a <= 0f);
			Action<bool> onFaderChange = this.OnFaderChange;
			if (onFaderChange == null)
			{
				return;
			}
			onFaderChange(alpha > 0f);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00021118 File Offset: 0x0001F318
		private void Hide()
		{
			this.imgFader.gameObject.SetActive(false);
			this.nonDrawingGraphic.gameObject.SetActive(false);
			Action<bool> onFaderChange = this.OnFaderChange;
			if (onFaderChange == null)
			{
				return;
			}
			onFaderChange(false);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00021150 File Offset: 0x0001F350
		public void ProcceedFaderButton(bool tapToClose, UnityAction onTapFader)
		{
			if (tapToClose)
			{
				if (this.faderButton == null)
				{
					this.faderButton = this.imgFader.gameObject.AddComponent<Button>();
					this.faderButton.transition = Selectable.Transition.None;
				}
				this.faderButton.interactable = true;
				this.faderButton.onClick.AddListener(onTapFader);
				return;
			}
			if (this.faderButton != null)
			{
				this.faderButton.interactable = false;
				this.faderButton.onClick.RemoveListener(onTapFader);
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x000211D9 File Offset: 0x0001F3D9
		public void SetActive(bool isActive)
		{
			if (isActive)
			{
				this.Show();
				return;
			}
			this.Hide();
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x000211EB File Offset: 0x0001F3EB
		// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x000211F8 File Offset: 0x0001F3F8
		public bool raycastTarget
		{
			get
			{
				return this.nonDrawingGraphic.raycastTarget;
			}
			set
			{
				this.nonDrawingGraphic.raycastTarget = value;
			}
		}

		// Token: 0x04000718 RID: 1816
		private Button faderButton;

		// Token: 0x04000719 RID: 1817
		private Color color = new Color(0f, 0f, 0f, 0.5f);

		// Token: 0x0400071A RID: 1818
		public Image imgFader;

		// Token: 0x0400071B RID: 1819
		public NonDrawingGraphic nonDrawingGraphic;

		// Token: 0x0400071C RID: 1820
		public Action<bool> OnFaderChange;

		// Token: 0x0400071D RID: 1821
		public bool enableBlur;
	}
}
