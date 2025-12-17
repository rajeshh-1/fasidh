using System;
using UnityEngine;

namespace Core.UIScrollView
{
	// Token: 0x0200140C RID: 5132
	[Serializable]
	public class VerticalLayout : BaseVerticalLayout
	{
		// Token: 0x060092D7 RID: 37591 RVA: 0x00160678 File Offset: 0x0015E878
		public override void RebuildLayout()
		{
			this._itemInfoPool.Release(this._itemInfos);
			this._itemInfos.Clear();
			float num = -this._paddingTop;
			for (int i = 0; i < this._scrollView.DataSource.Count; i++)
			{
				ItemInfo itemInfo = this._itemInfoPool.Get();
				itemInfo.index = i;
				itemInfo.size = this._scrollView.GetItemSize(i);
				itemInfo.position.y = num;
				this._itemInfos.Add(itemInfo);
				num -= itemInfo.size.y + this._spacing;
			}
			num += this._spacing;
			num -= this._paddingBottom;
			this._scrollView.ScrollRect.content.SetHeight(-num);
		}

		// Token: 0x060092D8 RID: 37592 RVA: 0x00160740 File Offset: 0x0015E940
		public override void SetItemLayout(ScrollViewItem item)
		{
			if (item.Index == -1)
			{
				item.RT.SetAnchorPosY(2.1474836E+09f);
				return;
			}
			ItemInfo itemInfo = this._itemInfos[item.Index];
			item.RT.SetAnchorPosY(itemInfo.position.y + (item.RT.pivot.y - 1f) * itemInfo.size.y);
		}

		// Token: 0x040047AA RID: 18346
		[SerializeField]
		private float _paddingTop;

		// Token: 0x040047AB RID: 18347
		[SerializeField]
		private float _paddingBottom;

		// Token: 0x040047AC RID: 18348
		[SerializeField]
		private float _spacing;
	}
}
