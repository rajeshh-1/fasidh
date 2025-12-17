using System;
using System.Collections.Generic;
using UnityEngine;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000BD2 RID: 3026
	public class DirectPlayerScroller : BaseLoadingScroller
	{
		// Token: 0x06006D2D RID: 27949 RVA: 0x000E6D4E File Offset: 0x000E4F4E
		protected override void OnFillData<T>(List<T> listData)
		{
			this.suggestingList.Clear();
			this.suggestingList.AddRange(listData as List<DirectPlayerData>);
			this.scroller.ReloadData(false, false, null);
		}

		// Token: 0x06006D2E RID: 27950 RVA: 0x000E6D7A File Offset: 0x000E4F7A
		public override MonoBehaviour GetCellView(DynamicScroller scroller, int dataIndex)
		{
			HomeDirectPlayerEntry homeDirectPlayerEntry = scroller.GetCellView<ScrollerCellView>(this.prefabEntry, dataIndex) as HomeDirectPlayerEntry;
			homeDirectPlayerEntry.gameObject.SetActive(true);
			homeDirectPlayerEntry.SetInfo(dataIndex, this.suggestingList[dataIndex]);
			return homeDirectPlayerEntry;
		}

		// Token: 0x04002C56 RID: 11350
		private readonly List<DirectPlayerData> suggestingList = new List<DirectPlayerData>();
	}
}
