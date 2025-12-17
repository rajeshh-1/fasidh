using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020010AD RID: 4269
	public class TooltipSource : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x06008304 RID: 33540 RVA: 0x0012D81A File Offset: 0x0012BA1A
		// (set) Token: 0x06008305 RID: 33541 RVA: 0x0012D822 File Offset: 0x0012BA22
		public RectTransform RectTransform { get; set; }

		// Token: 0x06008306 RID: 33542 RVA: 0x0012D82B File Offset: 0x0012BA2B
		private void Awake()
		{
			this.RectTransform = (RectTransform)base.transform;
		}

		// Token: 0x06008307 RID: 33543 RVA: 0x0012D83E File Offset: 0x0012BA3E
		private void OnDisable()
		{
			this.Hide();
		}

		// Token: 0x06008308 RID: 33544 RVA: 0x0012D846 File Offset: 0x0012BA46
		private void OnDestroy()
		{
			this.OnDisable();
		}

		// Token: 0x06008309 RID: 33545 RVA: 0x0012D84E File Offset: 0x0012BA4E
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.Show();
		}

		// Token: 0x0600830A RID: 33546 RVA: 0x0012D856 File Offset: 0x0012BA56
		public void OnPointerExit(PointerEventData eventData)
		{
			if (!this.autoSentEvent)
			{
				return;
			}
			this.Hide();
		}

		// Token: 0x0600830B RID: 33547 RVA: 0x0012D867 File Offset: 0x0012BA67
		private void Show()
		{
			if (!this.autoSentEvent)
			{
				return;
			}
			if (this.view != null)
			{
				this.view.ShowTooltip(this);
				return;
			}
			TooltipView instance = TooltipView.getInstance();
			if (instance == null)
			{
				return;
			}
			instance.ShowTooltip(this);
		}

		// Token: 0x0600830C RID: 33548 RVA: 0x0012D8A0 File Offset: 0x0012BAA0
		private void Hide()
		{
			if (this.view != null)
			{
				this.view.HideTooltip();
				return;
			}
			TooltipView instance = TooltipView.getInstance();
			if (instance != null)
			{
				if (instance.CurrentSource == this)
				{
					instance.HideTooltip();
					return;
				}
				instance.RemoveSourceAndHideIfNeed(this);
			}
		}

		// Token: 0x04003C99 RID: 15513
		public bool autoSentEvent = true;

		// Token: 0x04003C9A RID: 15514
		public TooltipView view;

		// Token: 0x04003C9B RID: 15515
		public TooltipType type;

		// Token: 0x04003C9C RID: 15516
		public string additionType;

		// Token: 0x04003C9D RID: 15517
		public string staticText;

		// Token: 0x04003C9E RID: 15518
		public Vector3 offset = new Vector2(0f, 0f);

		// Token: 0x04003C9F RID: 15519
		public float width = 190f;

		// Token: 0x04003CA0 RID: 15520
		public TooltipSide side = TooltipSide.Left;

		// Token: 0x04003CA1 RID: 15521
		public TooltipOrder order;

		// Token: 0x04003CA2 RID: 15522
		public bool prefferedSingleColumn = true;

		// Token: 0x04003CA3 RID: 15523
		public float cardScale = 1f;
	}
}
