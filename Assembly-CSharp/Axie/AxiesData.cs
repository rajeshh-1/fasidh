using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000F32 RID: 3890
	public class AxiesData : UserResponseData<AxieData>
	{
		// Token: 0x06007CD6 RID: 31958 RVA: 0x00116606 File Offset: 0x00114806
		public void SortAxieList()
		{
			if (ClientData.CommonData == null)
			{
				return;
			}
			List<AxieData> items = this._items;
			if (items == null)
			{
				return;
			}
			items.Sort(delegate(AxieData axie1, AxieData axie2)
			{
				bool flag = ClientData.CommonData.IsFavoriteAxie(axie1.id);
				bool flag2 = ClientData.CommonData.IsFavoriteAxie(axie2.id);
				if (flag && !flag2)
				{
					return -1;
				}
				if (!flag && flag2)
				{
					return 1;
				}
				int num = AxiesData.compareAxieType(axie1, axie2);
				if (num == 0)
				{
					num = AxiesData.compareId(axie1, axie2);
				}
				return num;
			});
		}

		// Token: 0x06007CD7 RID: 31959 RVA: 0x00116640 File Offset: 0x00114840
		public AxieData FindRoninById(long id)
		{
			return this._items.FirstOrDefault((AxieData item) => item.IsRonin() && item.id == id);
		}

		// Token: 0x06007CD8 RID: 31960 RVA: 0x00116674 File Offset: 0x00114874
		public bool HasAnyCollectibleAxie()
		{
			if (this._items == null)
			{
				return false;
			}
			AxieFilterByCollectible axieFilterByCollectible = new AxieFilterByCollectible();
			foreach (AxieData item in this._items)
			{
				if (axieFilterByCollectible.IsMatch(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040037A5 RID: 14245
		private static readonly Func<AxieData, AxieData, int> compareAxieType = (AxieData a, AxieData b) => b.axieType.CompareTo(a.axieType);

		// Token: 0x040037A6 RID: 14246
		private static readonly Func<AxieData, AxieData, int> compareId = (AxieData a, AxieData b) => b.id.CompareTo(a.id);
	}
}
