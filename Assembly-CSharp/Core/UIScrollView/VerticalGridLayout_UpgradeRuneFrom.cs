using System;
using UnityEngine;

namespace Core.UIScrollView
{
	// Token: 0x0200140B RID: 5131
	[Serializable]
	public class VerticalGridLayout_UpgradeRuneFrom : BaseVerticalLayout
	{
		// Token: 0x060092D5 RID: 37589 RVA: 0x0016051C File Offset: 0x0015E71C
		public override void RebuildLayout()
		{
			this._itemInfoPool.Release(this._itemInfos);
			this._itemInfos.Clear();
			int num = Mathf.Min(this._scrollView.DataSource.Count, this._numColumn);
			ref Vector2 size = this._scrollView.ViewportRect.size;
			float num2 = (float)num * this._itemSize.x + (float)(num - 1) * this._spacing.x;
			float num3 = (size.x - num2) / 2f;
			float num4 = num3;
			float num5 = -this._paddingTop + this._itemSize.y + this._spacing.y;
			for (int i = 0; i < this._scrollView.DataSource.Count; i++)
			{
				if (i % num == 0)
				{
					num4 = num3;
					num5 -= this._itemSize.y + this._spacing.y;
				}
				else
				{
					num4 += this._itemSize.x + this._spacing.x;
				}
				ItemInfo itemInfo = this._itemInfoPool.Get();
				itemInfo.index = i;
				itemInfo.size = this._itemSize;
				itemInfo.position.x = num4;
				itemInfo.position.y = num5;
				this._itemInfos.Add(itemInfo);
			}
		}

		// Token: 0x040047A5 RID: 18341
		[SerializeField]
		private float _paddingTop;

		// Token: 0x040047A6 RID: 18342
		[SerializeField]
		private float _paddingBottom;

		// Token: 0x040047A7 RID: 18343
		[SerializeField]
		private Vector2 _spacing;

		// Token: 0x040047A8 RID: 18344
		[SerializeField]
		private Vector2 _itemSize;

		// Token: 0x040047A9 RID: 18345
		[SerializeField]
		private int _numColumn;
	}
}
