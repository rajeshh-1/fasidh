using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Core.UIScrollView
{
	// Token: 0x02001402 RID: 5122
	public abstract class BaseVerticalLayout : IContentLayout
	{
		// Token: 0x170018E1 RID: 6369
		// (get) Token: 0x060092B8 RID: 37560 RVA: 0x0015FB9C File Offset: 0x0015DD9C
		public List<ItemInfo> ItemInfos
		{
			get
			{
				return this._itemInfos;
			}
		}

		// Token: 0x060092B9 RID: 37561 RVA: 0x0015FBA4 File Offset: 0x0015DDA4
		public virtual void Init(ScrollView scrollView)
		{
			this._scrollView = scrollView;
		}

		// Token: 0x060092BA RID: 37562 RVA: 0x0015FBB0 File Offset: 0x0015DDB0
		public void FocusOnItem(int index, bool animation)
		{
			ScrollRect scrollRect = this._scrollView.ScrollRect;
			Vector2 size = scrollRect.viewport.rect.size;
			ItemInfo itemInfo = this._itemInfos[index];
			float num = itemInfo.position.y - itemInfo.size.y / 2f + size.y / 2f;
			num = Mathf.Max(-num, 0f);
			float num2 = scrollRect.content.rect.size.y - size.y / 2f;
			scrollRect.verticalNormalizedPosition = 1f - num / num2;
		}

		// Token: 0x060092BB RID: 37563 RVA: 0x0015FC58 File Offset: 0x0015DE58
		public virtual Range GetVisibleItems(Rect viewRect)
		{
			if (this._itemInfos.Count == 0)
			{
				return Range.kInvalid;
			}
			float num = viewRect.yMax + this._extendViewportTop;
			float num2 = viewRect.yMin - this._extendViewportBottom;
			int i = 0;
			int num3 = this._itemInfos.Count - 1;
			int num4 = 0;
			while (i < num3)
			{
				num4 = (i + num3) / 2;
				ItemInfo itemInfo = this._itemInfos[num4];
				if (itemInfo.Top < num2)
				{
					num3 = num4 - 1;
				}
				else
				{
					if (itemInfo.Bottom <= num)
					{
						break;
					}
					i = num4 + 1;
				}
			}
			if (i == num3)
			{
				num4 = i;
			}
			if (this.IsInsideViewport(num4, num, num2))
			{
				num3 = (i = num4);
				int num5 = num4 - 1;
				while (num5 >= 0 && this.IsInsideViewport(num5, num, num2))
				{
					i = num5;
					num5--;
				}
				int num6 = num4 + 1;
				while (num6 < this._itemInfos.Count && this.IsInsideViewport(num6, num, num2))
				{
					num3 = num6;
					num6++;
				}
				return Range.FromTo(i, num3);
			}
			return Range.kInvalid;
		}

		// Token: 0x060092BC RID: 37564 RVA: 0x0015FD58 File Offset: 0x0015DF58
		protected virtual bool IsInsideViewport(int index, float viewportTop, float viewportBottom)
		{
			ItemInfo itemInfo = this._itemInfos[index];
			return itemInfo.Bottom <= viewportTop && itemInfo.Top >= viewportBottom;
		}

		// Token: 0x060092BD RID: 37565
		public abstract void RebuildLayout();

		// Token: 0x060092BE RID: 37566 RVA: 0x0015FD88 File Offset: 0x0015DF88
		public virtual void SetItemLayout(ScrollViewItem item)
		{
			if (item.Index == -1)
			{
				item.RT.SetAnchorPosY(2.1474836E+09f);
				return;
			}
			ItemInfo itemInfo = this._itemInfos[item.Index];
			item.RT.SetAnchorPosX(itemInfo.position.x + item.RT.pivot.x * itemInfo.size.x);
			item.RT.SetAnchorPosY(itemInfo.position.y + (item.RT.pivot.y - 1f) * itemInfo.size.y);
			item.RT.sizeDelta = itemInfo.size;
		}

		// Token: 0x04004781 RID: 18305
		[SerializeField]
		protected float _extendViewportTop;

		// Token: 0x04004782 RID: 18306
		[SerializeField]
		protected float _extendViewportBottom;

		// Token: 0x04004783 RID: 18307
		protected ScrollView _scrollView;

		// Token: 0x04004784 RID: 18308
		protected List<ItemInfo> _itemInfos = new List<ItemInfo>();

		// Token: 0x04004785 RID: 18309
		protected SimplePool<ItemInfo> _itemInfoPool = new SimplePool<ItemInfo>();
	}
}
