using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Core.UIScrollView
{
	// Token: 0x02001408 RID: 5128
	[Serializable]
	public class VerticalGridLayout : BaseVerticalLayout
	{
		// Token: 0x060092CD RID: 37581 RVA: 0x00160050 File Offset: 0x0015E250
		public override void RebuildLayout()
		{
			this._itemInfoPool.Release(this._itemInfos);
			this._itemInfos.Clear();
			ValueTuple<int, float, float> columSpacingPadding = this.GetColumSpacingPadding();
			int item = columSpacingPadding.Item1;
			float item2 = columSpacingPadding.Item2;
			float item3 = columSpacingPadding.Item3;
			float num = item3;
			float num2 = -this._paddingTop + this._itemSize.y + this._spacing.y;
			for (int i = 0; i < this._scrollView.DataSource.Count; i++)
			{
				if (i % item == 0)
				{
					num = item3;
					num2 -= this._itemSize.y + this._spacing.y;
				}
				else
				{
					num += this._itemSize.x + item2;
				}
				ItemInfo itemInfo = this._itemInfoPool.Get();
				itemInfo.index = i;
				itemInfo.size = this._itemSize;
				itemInfo.position.x = num;
				itemInfo.position.y = num2;
				this._itemInfos.Add(itemInfo);
			}
			this._scrollView.ScrollRect.content.SetHeight(-num2 + this._paddingBottom + this._itemSize.y);
		}

		// Token: 0x060092CE RID: 37582 RVA: 0x00160187 File Offset: 0x0015E387
		[return: TupleElementNames(new string[]
		{
			"column",
			"spacing",
			"paddingLeft"
		})]
		private ValueTuple<int, float, float> GetColumSpacingPadding()
		{
			if (this._alignment == VerticalGridLayout.Alignment.Center)
			{
				return this.GetColumSpacingPadding_Center();
			}
			return this.GetColumSpacingPadding_Justify();
		}

		// Token: 0x060092CF RID: 37583 RVA: 0x001601A0 File Offset: 0x0015E3A0
		[return: TupleElementNames(new string[]
		{
			"column",
			"spacing",
			"paddingLeft"
		})]
		private ValueTuple<int, float, float> GetColumSpacingPadding_Center()
		{
			float num = this._scrollView.ViewportRect.size.x - this._paddingLeft - this._paddingRight;
			float num2 = this._itemSize.x + this._spacing.x;
			int num3 = Mathf.FloorToInt((num + this._spacing.x) / num2);
			float num4 = num - num2 * (float)num3;
			float item = this._paddingLeft + num4 * 0.5f;
			return new ValueTuple<int, float, float>(num3, this._spacing.x, item);
		}

		// Token: 0x060092D0 RID: 37584 RVA: 0x00160228 File Offset: 0x0015E428
		[return: TupleElementNames(new string[]
		{
			"column",
			"spacing",
			"paddingLeft"
		})]
		private ValueTuple<int, float, float> GetColumSpacingPadding_Justify()
		{
			float num = this._scrollView.ViewportRect.size.x - this._paddingLeft - this._paddingRight;
			float num2 = this._itemSize.x + this._spacing.x;
			int num3 = Mathf.FloorToInt((num + this._spacing.x) / num2);
			float item = (num - (float)num3 * this._itemSize.x) / (float)(num3 - 1);
			return new ValueTuple<int, float, float>(num3, item, this._paddingLeft);
		}

		// Token: 0x04004796 RID: 18326
		[SerializeField]
		private float _paddingTop;

		// Token: 0x04004797 RID: 18327
		[SerializeField]
		private float _paddingBottom;

		// Token: 0x04004798 RID: 18328
		[SerializeField]
		private float _paddingLeft;

		// Token: 0x04004799 RID: 18329
		[SerializeField]
		private float _paddingRight;

		// Token: 0x0400479A RID: 18330
		[SerializeField]
		private Vector2 _spacing;

		// Token: 0x0400479B RID: 18331
		[SerializeField]
		private Vector2 _itemSize;

		// Token: 0x0400479C RID: 18332
		[SerializeField]
		private VerticalGridLayout.Alignment _alignment;

		// Token: 0x02001409 RID: 5129
		public enum Alignment
		{
			// Token: 0x0400479E RID: 18334
			Justify,
			// Token: 0x0400479F RID: 18335
			Center
		}
	}
}
