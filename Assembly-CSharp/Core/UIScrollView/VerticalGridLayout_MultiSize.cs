using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.UIScrollView
{
	// Token: 0x0200140A RID: 5130
	[Serializable]
	public class VerticalGridLayout_MultiSize : BaseVerticalLayout
	{
		// Token: 0x060092D2 RID: 37586 RVA: 0x001602AC File Offset: 0x0015E4AC
		public override void RebuildLayout()
		{
			this._itemInfoPool.Release(this._itemInfos);
			this._itemInfos.Clear();
			List<List<ItemInfo>> list = new List<List<ItemInfo>>();
			List<ItemInfo> list2 = new List<ItemInfo>();
			float num = this._paddingLeft;
			float num2 = -this._paddingTop;
			list.Add(list2);
			for (int i = 0; i < this._scrollView.DataSource.Count; i++)
			{
				ItemInfo itemInfo = this._itemInfoPool.Get();
				itemInfo.index = i;
				itemInfo.size = this._scrollView.GetItemSize(i);
				this._itemInfos.Add(itemInfo);
				float x = this._scrollView.ViewportRect.size.x;
				if (this.EnoughSpaceOnTheRight(x, num, itemInfo.size))
				{
					itemInfo.position.x = num;
					itemInfo.position.y = num2;
					num += itemInfo.size.x + this._spacing.x;
				}
				else
				{
					num = this._paddingLeft;
					num2 -= itemInfo.size.y + this._spacing.y;
					itemInfo.position.x = num;
					itemInfo.position.y = num2;
					num += itemInfo.size.x + this._spacing.x;
					list2 = new List<ItemInfo>();
					list.Add(list2);
				}
				list2.Add(itemInfo);
			}
			num2 = -this._paddingTop;
			for (int j = 0; j < list.Count; j++)
			{
				float num3 = 0f;
				list2 = list[j];
				num = this._paddingLeft;
				for (int k = 0; k < list2.Count; k++)
				{
					ItemInfo itemInfo2 = list2[k];
					itemInfo2.position.x = num;
					itemInfo2.position.y = num2;
					num += itemInfo2.size.x + this._spacing.x;
					num3 = Mathf.Max(num3, itemInfo2.size.y);
				}
				num2 -= num3 + this._spacing.y;
			}
			this._scrollView.ScrollRect.content.SetHeight(-num2 + this._paddingBottom);
		}

		// Token: 0x060092D3 RID: 37587 RVA: 0x001604F5 File Offset: 0x0015E6F5
		private bool EnoughSpaceOnTheRight(float viewportWidth, float posX, Vector2 size)
		{
			return viewportWidth - posX - size.x - this._spacing.x - this._paddingRight > 0f;
		}

		// Token: 0x040047A0 RID: 18336
		[SerializeField]
		private float _paddingTop;

		// Token: 0x040047A1 RID: 18337
		[SerializeField]
		private float _paddingBottom;

		// Token: 0x040047A2 RID: 18338
		[SerializeField]
		private float _paddingLeft;

		// Token: 0x040047A3 RID: 18339
		[SerializeField]
		private float _paddingRight;

		// Token: 0x040047A4 RID: 18340
		[SerializeField]
		private Vector2 _spacing;
	}
}
