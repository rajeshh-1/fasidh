using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001205 RID: 4613
	[RequireComponent(typeof(Toggle), typeof(UIGrayScale), typeof(CanvasGroup))]
	public class StatefulToggle : MonoBehaviour
	{
		// Token: 0x0600892C RID: 35116 RVA: 0x00140138 File Offset: 0x0013E338
		private void OnValidate()
		{
			if (this._toggle == null)
			{
				this._toggle = base.GetComponent<Toggle>();
			}
			if (this._grayscale == null)
			{
				this._grayscale = base.GetComponent<UIGrayScale>();
			}
			if (this._canvasGroup == null)
			{
				this._canvasGroup = base.GetComponent<CanvasGroup>();
			}
		}

		// Token: 0x170017B0 RID: 6064
		// (get) Token: 0x0600892D RID: 35117 RVA: 0x00140193 File Offset: 0x0013E393
		public Toggle Toggle
		{
			get
			{
				return this._toggle;
			}
		}

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x0600892E RID: 35118 RVA: 0x0014019B File Offset: 0x0013E39B
		public bool isOn
		{
			get
			{
				return this._toggle.isOn;
			}
		}

		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x0600892F RID: 35119 RVA: 0x001401A8 File Offset: 0x0013E3A8
		public Toggle.ToggleEvent onValueChanged
		{
			get
			{
				return this._toggle.onValueChanged;
			}
		}

		// Token: 0x06008930 RID: 35120 RVA: 0x001401B5 File Offset: 0x0013E3B5
		public void SetIsOnWithoutNotify(bool isOn)
		{
			this._toggle.SetIsOnWithoutNotify(isOn);
		}

		// Token: 0x06008931 RID: 35121 RVA: 0x001401C3 File Offset: 0x0013E3C3
		public void SetUsable(bool usable)
		{
			this._grayscale.SetGrayscaleForce((float)(usable ? 0 : 1));
			this._canvasGroup.interactable = usable;
			this._canvasGroup.blocksRaycasts = usable;
		}

		// Token: 0x04004107 RID: 16647
		[SerializeField]
		private Toggle _toggle;

		// Token: 0x04004108 RID: 16648
		[SerializeField]
		private UIGrayScale _grayscale;

		// Token: 0x04004109 RID: 16649
		[SerializeField]
		private CanvasGroup _canvasGroup;
	}
}
