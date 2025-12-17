using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200093F RID: 2367
	[RequireComponent(typeof(Toggle))]
	public class ToggleSlider : MonoBehaviour
	{
		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06006265 RID: 25189 RVA: 0x000C1884 File Offset: 0x000BFA84
		// (set) Token: 0x06006266 RID: 25190 RVA: 0x000C188C File Offset: 0x000BFA8C
		public UnityAction<bool> onValueChanged { get; set; }

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06006267 RID: 25191 RVA: 0x000C1895 File Offset: 0x000BFA95
		// (set) Token: 0x06006268 RID: 25192 RVA: 0x000C18A2 File Offset: 0x000BFAA2
		public bool isOn
		{
			get
			{
				return this.uiToggle.isOn;
			}
			set
			{
				this.uiToggle.isOn = value;
			}
		}

		// Token: 0x06006269 RID: 25193 RVA: 0x000C18B0 File Offset: 0x000BFAB0
		private void Awake()
		{
			Vector2 sizeDelta = this.toggleRect.sizeDelta;
			Vector2 sizeDelta2 = this.switchRect.sizeDelta;
			this.m_leftPos = -sizeDelta.x / 2f + sizeDelta2.x / 2f;
			this.m_rightPos = Mathf.Abs(this.m_leftPos);
			this.SyncValue();
		}

		// Token: 0x0600626A RID: 25194 RVA: 0x000C190C File Offset: 0x000BFB0C
		private void Update()
		{
			if (this.lastValue == this.uiToggle.isOn)
			{
				return;
			}
			this.SyncValue();
			UnityAction<bool> onValueChanged = this.onValueChanged;
			if (onValueChanged == null)
			{
				return;
			}
			onValueChanged(this.lastValue);
		}

		// Token: 0x0600626B RID: 25195 RVA: 0x000C1940 File Offset: 0x000BFB40
		private void SyncValue()
		{
			this.lastValue = this.uiToggle.isOn;
			foreach (Image image in this.highlights)
			{
				image.enabled = this.uiToggle.isOn;
			}
			this.PlaySwitchAnim();
		}

		// Token: 0x0600626C RID: 25196 RVA: 0x000C19B4 File Offset: 0x000BFBB4
		private void PlaySwitchAnim()
		{
			this.switchRect.DOComplete(false);
			this.switchRect.DOLocalMoveX(this.isOn ? this.m_rightPos : this.m_leftPos, 0.3f, false);
		}

		// Token: 0x040022E1 RID: 8929
		[SerializeField]
		private List<Image> highlights;

		// Token: 0x040022E2 RID: 8930
		private bool lastValue;

		// Token: 0x040022E3 RID: 8931
		[SerializeField]
		private Toggle uiToggle;

		// Token: 0x040022E4 RID: 8932
		[SerializeField]
		private RectTransform toggleRect;

		// Token: 0x040022E5 RID: 8933
		[SerializeField]
		private RectTransform switchRect;

		// Token: 0x040022E6 RID: 8934
		private const float switchTime = 0.3f;

		// Token: 0x040022E7 RID: 8935
		private float m_rightPos;

		// Token: 0x040022E8 RID: 8936
		private float m_leftPos;
	}
}
