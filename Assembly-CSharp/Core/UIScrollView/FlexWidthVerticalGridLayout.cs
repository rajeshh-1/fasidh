using System;
using UnityEngine;

namespace Core.UIScrollView
{
	// Token: 0x02001403 RID: 5123
	[Serializable]
	public class FlexWidthVerticalGridLayout : BaseVerticalLayout
	{
		// Token: 0x060092C0 RID: 37568 RVA: 0x0015FE5C File Offset: 0x0015E05C
		public override void RebuildLayout()
		{
			this._itemInfoPool.Release(this._itemInfos);
			this._itemInfos.Clear();
			ValueTuple<int, float> numColumAndFlexibleWidth = this.GetNumColumAndFlexibleWidth();
			int item = numColumAndFlexibleWidth.Item1;
			float item2 = numColumAndFlexibleWidth.Item2;
			float num = this._paddingLeft;
			float num2 = -this._paddingTop + this._itemSize.y + this._spacing.y;
			Vector2 vector = new Vector2(item2, this._itemSize.y);
			for (int i = 0; i < this._scrollView.DataSource.Count; i++)
			{
				if (i % item == 0)
				{
					num = this._paddingLeft;
					num2 -= vector.y + this._spacing.y;
				}
				else
				{
					num += vector.x + this._spacing.x;
				}
				ItemInfo itemInfo = this._itemInfoPool.Get();
				itemInfo.index = i;
				itemInfo.size = vector;
				itemInfo.position.x = num;
				itemInfo.position.y = num2;
				this._itemInfos.Add(itemInfo);
			}
			this._scrollView.ScrollRect.content.SetHeight(-num2 + this._paddingBottom + this._itemSize.y);
		}

		// Token: 0x060092C1 RID: 37569 RVA: 0x0015FFA4 File Offset: 0x0015E1A4
		private ValueTuple<int, float> GetNumColumAndFlexibleWidth()
		{
			float num = this._scrollView.ViewportRect.size.x - this._paddingLeft - this._paddingRight;
			float num2 = this._itemSize.x + this._spacing.x;
			int num3 = Mathf.FloorToInt((num + this._spacing.x) / num2);
			float item = (num - (float)(num3 - 1) * this._spacing.x) / (float)num3;
			return new ValueTuple<int, float>(num3, item);
		}

		// Token: 0x04004786 RID: 18310
		[SerializeField]
		private float _paddingTop;

		// Token: 0x04004787 RID: 18311
		[SerializeField]
		private float _paddingBottom;

		// Token: 0x04004788 RID: 18312
		[SerializeField]
		private float _paddingLeft;

		// Token: 0x04004789 RID: 18313
		[SerializeField]
		private float _paddingRight;

		// Token: 0x0400478A RID: 18314
		[SerializeField]
		private Vector2 _spacing;

		// Token: 0x0400478B RID: 18315
		[SerializeField]
		private Vector2 _itemSize;
	}
}
