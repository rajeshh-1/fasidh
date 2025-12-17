using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Core
{
	// Token: 0x020013EA RID: 5098
	public class ScrollViewItem : UIBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x06009252 RID: 37458 RVA: 0x0015E7C6 File Offset: 0x0015C9C6
		public RectTransform RT
		{
			get
			{
				if (this._rt == null)
				{
					this._rt = base.GetComponent<RectTransform>();
				}
				return this._rt;
			}
		}

		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x06009253 RID: 37459 RVA: 0x0015E7E8 File Offset: 0x0015C9E8
		// (set) Token: 0x06009254 RID: 37460 RVA: 0x0015E7F0 File Offset: 0x0015C9F0
		public string TypeId { get; set; }

		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x06009255 RID: 37461 RVA: 0x0015E7F9 File Offset: 0x0015C9F9
		// (set) Token: 0x06009256 RID: 37462 RVA: 0x0015E801 File Offset: 0x0015CA01
		public int Index { get; set; } = -1;

		// Token: 0x06009257 RID: 37463 RVA: 0x0015E80A File Offset: 0x0015CA0A
		public void OnPointerClick(PointerEventData eventData)
		{
			Action<ScrollViewItem> onClick = this.OnClick;
			if (onClick == null)
			{
				return;
			}
			onClick(this);
		}

		// Token: 0x04004734 RID: 18228
		private RectTransform _rt;

		// Token: 0x04004735 RID: 18229
		public Action<ScrollViewItem> OnClick;
	}
}
