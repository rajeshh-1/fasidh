using System;
using System.Collections.Generic;
using Axie;
using Core;
using UIManagement;
using UnityEngine;

namespace Home.RoguelikePVE
{
	// Token: 0x02000129 RID: 297
	public class RoguelikeStatistics : BaseUIView
	{
		// Token: 0x06000856 RID: 2134 RVA: 0x00016FA1 File Offset: 0x000151A1
		private void Awake()
		{
			this.View.templateLine.SafeActive(false);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00016FB4 File Offset: 0x000151B4
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			List<Tuple<string, int>> list = new List<Tuple<string, int>>
			{
				new Tuple<string, int>("roguelike_statistics_total_turn", 24),
				new Tuple<string, int>("roguelike_statistics_highest_stage", 2),
				new Tuple<string, int>("roguelike_statistics_total_dmg", 3224),
				new Tuple<string, int>("roguelike_statistics_dmg", 3224),
				new Tuple<string, int>("roguelike_statistics_dmg_received", 1533)
			};
			this._items.DestroyChildren<StatisticsLineItem>();
			for (int i = 0; i < list.Count; i++)
			{
				StatisticsLineItem statisticsLineItem = this.View.templateLine.CreateInstance(this.View.templateLine.transform.parent, false, true);
				Tuple<string, int> tuple = list[i];
				statisticsLineItem.View.txtCaption.SafeText(I2L.SafeGet(tuple.Item1, null, null));
				statisticsLineItem.View.txtValue.SafeText(tuple.Item2);
				this._items.Add(statisticsLineItem);
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x000170C3 File Offset: 0x000152C3
		public RoguelikeStatistics.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RoguelikeStatistics.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x040004D0 RID: 1232
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040004D1 RID: 1233
		private List<StatisticsLineItem> _items = new List<StatisticsLineItem>();

		// Token: 0x040004D2 RID: 1234
		private RoguelikeStatistics.LinkerView _view;

		// Token: 0x0200012A RID: 298
		[Serializable]
		public class LinkerView
		{
			// Token: 0x0600085A RID: 2138 RVA: 0x000170F7 File Offset: 0x000152F7
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170003AE RID: 942
			// (get) Token: 0x0600085B RID: 2139 RVA: 0x00017106 File Offset: 0x00015306
			public StatisticsLineItem templateLine
			{
				get
				{
					return this._linker.UnsafeGet<StatisticsLineItem>(0);
				}
			}

			// Token: 0x040004D3 RID: 1235
			private ComponentLinker _linker;
		}
	}
}
