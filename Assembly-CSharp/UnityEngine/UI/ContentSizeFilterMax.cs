using System;

namespace UnityEngine.UI
{
	// Token: 0x020000B6 RID: 182
	[RequireComponent(typeof(RectTransform))]
	[ExecuteAlways]
	public class ContentSizeFilterMax : ContentSizeFitter
	{
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0000F6F0 File Offset: 0x0000D8F0
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0000F6F8 File Offset: 0x0000D8F8
		public float maxWidth
		{
			get
			{
				return this.m_MaxWidth;
			}
			set
			{
				this.m_MaxWidth = value;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0000F701 File Offset: 0x0000D901
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0000F709 File Offset: 0x0000D909
		public float maxHeight
		{
			get
			{
				return this.m_MaxHeight;
			}
			set
			{
				this.m_MaxHeight = value;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0000F712 File Offset: 0x0000D912
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0000F71A File Offset: 0x0000D91A
		public float minWidth
		{
			get
			{
				return this.m_MinWidth;
			}
			set
			{
				this.m_MinWidth = value;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0000F723 File Offset: 0x0000D923
		public RectTransform rectTransform
		{
			get
			{
				if (this.m_Rect == null)
				{
					this.m_Rect = base.GetComponent<RectTransform>();
				}
				return this.m_Rect;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0000F745 File Offset: 0x0000D945
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x0000F74D File Offset: 0x0000D94D
		public bool ReachToMaxHeight { get; private set; }

		// Token: 0x060005BC RID: 1468 RVA: 0x0000F758 File Offset: 0x0000D958
		public override void SetLayoutHorizontal()
		{
			base.SetLayoutHorizontal();
			if (this.maxWidth > 0f || this.minWidth > 0f)
			{
				if (base.horizontalFit == ContentSizeFitter.FitMode.MinSize)
				{
					float size = Mathf.Min(LayoutUtility.GetMinSize(this.m_Rect, 0), this.maxWidth);
					this.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
					return;
				}
				if (base.horizontalFit == ContentSizeFitter.FitMode.PreferredSize)
				{
					if (this.maxWidth > 0f)
					{
						float size2 = Mathf.Min(LayoutUtility.GetPreferredSize(this.m_Rect, 0), this.maxWidth);
						this.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size2);
						return;
					}
					if (this.minWidth > 0f)
					{
						float size3 = Mathf.Max(LayoutUtility.GetPreferredSize(this.m_Rect, 0), this.minWidth);
						this.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size3);
					}
				}
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0000F828 File Offset: 0x0000DA28
		public override void SetLayoutVertical()
		{
			base.SetLayoutVertical();
			if (this.maxHeight > 0f)
			{
				if (base.verticalFit == ContentSizeFitter.FitMode.MinSize)
				{
					float num = Mathf.Min(LayoutUtility.GetMinSize(this.m_Rect, 1), this.maxHeight);
					this.ReachToMaxHeight = (num >= this.maxHeight);
					this.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
					return;
				}
				float num2 = Mathf.Min(LayoutUtility.GetPreferredSize(this.m_Rect, 1), this.maxHeight);
				this.ReachToMaxHeight = (num2 >= this.maxHeight);
				this.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
			}
		}

		// Token: 0x0400031C RID: 796
		[SerializeField]
		private float m_MaxWidth = -1f;

		// Token: 0x0400031D RID: 797
		[SerializeField]
		private float m_MaxHeight = -1f;

		// Token: 0x0400031E RID: 798
		[SerializeField]
		private float m_MinWidth = -1f;

		// Token: 0x0400031F RID: 799
		[SerializeField]
		private RectTransform m_Rect;
	}
}
