using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.RuneFilter
{
	// Token: 0x02001304 RID: 4868
	public class RuneFilter_RaritySubView : IRuneFilterSubView
	{
		// Token: 0x1700185D RID: 6237
		// (get) Token: 0x06008E4B RID: 36427 RVA: 0x00152425 File Offset: 0x00150625
		public Toggle Toggle1
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x1700185E RID: 6238
		// (get) Token: 0x06008E4C RID: 36428 RVA: 0x00152433 File Offset: 0x00150633
		public Toggle Toggle2
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x1700185F RID: 6239
		// (get) Token: 0x06008E4D RID: 36429 RVA: 0x00152441 File Offset: 0x00150641
		public Toggle Toggle3
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(2);
			}
		}

		// Token: 0x17001860 RID: 6240
		// (get) Token: 0x06008E4E RID: 36430 RVA: 0x0015244F File Offset: 0x0015064F
		public Button BtnGroup
		{
			get
			{
				return this._linker.UnsafeGet<Button>(3);
			}
		}

		// Token: 0x06008E4F RID: 36431 RVA: 0x00152460 File Offset: 0x00150660
		public RuneFilter_RaritySubView(ComponentLinker linker, DataFilter<RuneInfo> filter, Rarity rarity)
		{
			this._linker = linker;
			this._filter = filter;
			this._rarity = rarity;
			this._toggleDict = new Dictionary<int, Toggle>
			{
				{
					1,
					this.Toggle1
				},
				{
					2,
					this.Toggle2
				},
				{
					3,
					this.Toggle3
				}
			};
			for (int i = 1; i <= 3; i++)
			{
				int index = i;
				this._toggleDict[i].onValueChanged.AddListener(delegate(bool _)
				{
					this.OnToggleChange(index);
				});
			}
			this.BtnGroup.AddClickListener(new UnityAction(this.OnGroupClicked));
			this.UpdateUI();
		}

		// Token: 0x06008E50 RID: 36432 RVA: 0x0015251C File Offset: 0x0015071C
		public void UpdateUI()
		{
			RuneFilterByRarityStars runeFilterByRarityStars = this._filter.EnsureRule<RuneFilterByRarityStars>();
			for (int i = 1; i <= 3; i++)
			{
				this._toggleDict[i].SetIsOnWithoutNotify(runeFilterByRarityStars.IsEnable(this._rarity, i));
			}
		}

		// Token: 0x06008E51 RID: 36433 RVA: 0x00152560 File Offset: 0x00150760
		private void OnToggleChange(int star)
		{
			RuneFilterByRarityStars ruleAndModify = this._filter.GetRuleAndModify<RuneFilterByRarityStars>();
			bool flag = !ruleAndModify.IsEnable(this._rarity, star);
			ruleAndModify.SetEnable(this._rarity, star, flag);
			this._filter.Apply();
			this._toggleDict[star].SetIsOnWithoutNotify(flag);
		}

		// Token: 0x06008E52 RID: 36434 RVA: 0x001525B8 File Offset: 0x001507B8
		private void OnGroupClicked()
		{
			RuneFilterByRarityStars rule = this._filter.GetRuleAndModify<RuneFilterByRarityStars>();
			bool flag = Enumerable.Range(1, 3).Any((int star) => !rule.IsEnable(this._rarity, star));
			bool shouldOn = !flag;
			Enumerable.Range(1, 3).ForEach(delegate(int star)
			{
				rule.SetEnable(this._rarity, star, shouldOn);
			});
			this.UpdateUI();
		}

		// Token: 0x0400444C RID: 17484
		private ComponentLinker _linker;

		// Token: 0x0400444D RID: 17485
		private DataFilter<RuneInfo> _filter;

		// Token: 0x0400444E RID: 17486
		private Rarity _rarity;

		// Token: 0x0400444F RID: 17487
		private Dictionary<int, Toggle> _toggleDict;
	}
}
