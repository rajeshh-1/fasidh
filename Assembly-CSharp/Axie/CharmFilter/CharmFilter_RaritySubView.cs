using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.CharmFilter
{
	// Token: 0x02001316 RID: 4886
	public class CharmFilter_RaritySubView : ICharmFilterSubView
	{
		// Token: 0x1700186E RID: 6254
		// (get) Token: 0x06008EAD RID: 36525 RVA: 0x001538F1 File Offset: 0x00151AF1
		public Toggle Toggle1
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x1700186F RID: 6255
		// (get) Token: 0x06008EAE RID: 36526 RVA: 0x001538FF File Offset: 0x00151AFF
		public Toggle Toggle2
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x17001870 RID: 6256
		// (get) Token: 0x06008EAF RID: 36527 RVA: 0x0015390D File Offset: 0x00151B0D
		public Toggle Toggle3
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(2);
			}
		}

		// Token: 0x17001871 RID: 6257
		// (get) Token: 0x06008EB0 RID: 36528 RVA: 0x0015391B File Offset: 0x00151B1B
		public Button BtnGroup
		{
			get
			{
				return this._linker.UnsafeGet<Button>(3);
			}
		}

		// Token: 0x06008EB1 RID: 36529 RVA: 0x0015392C File Offset: 0x00151B2C
		public CharmFilter_RaritySubView(ComponentLinker linker, DataFilter<CharmInfo> filter, Rarity rarity)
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

		// Token: 0x06008EB2 RID: 36530 RVA: 0x001539E8 File Offset: 0x00151BE8
		public void UpdateUI()
		{
			CharmFilterByRarityStars charmFilterByRarityStars = this._filter.EnsureRule<CharmFilterByRarityStars>();
			for (int i = 1; i <= 3; i++)
			{
				this._toggleDict[i].SetIsOnWithoutNotify(charmFilterByRarityStars.IsEnable(this._rarity, i));
			}
		}

		// Token: 0x06008EB3 RID: 36531 RVA: 0x00153A2C File Offset: 0x00151C2C
		private void OnToggleChange(int star)
		{
			CharmFilterByRarityStars ruleAndModify = this._filter.GetRuleAndModify<CharmFilterByRarityStars>();
			bool flag = !ruleAndModify.IsEnable(this._rarity, star);
			ruleAndModify.SetEnable(this._rarity, star, flag);
			this._filter.Apply();
			this._toggleDict[star].SetIsOnWithoutNotify(flag);
		}

		// Token: 0x06008EB4 RID: 36532 RVA: 0x00153A84 File Offset: 0x00151C84
		private void OnGroupClicked()
		{
			CharmFilterByRarityStars rule = this._filter.GetRuleAndModify<CharmFilterByRarityStars>();
			bool flag = Enumerable.Range(1, 3).Any((int star) => !rule.IsEnable(this._rarity, star));
			bool shouldOn = !flag;
			Enumerable.Range(1, 3).ForEach(delegate(int star)
			{
				rule.SetEnable(this._rarity, star, shouldOn);
			});
			this.UpdateUI();
		}

		// Token: 0x0400447D RID: 17533
		private ComponentLinker _linker;

		// Token: 0x0400447E RID: 17534
		private DataFilter<CharmInfo> _filter;

		// Token: 0x0400447F RID: 17535
		private Rarity _rarity;

		// Token: 0x04004480 RID: 17536
		private Dictionary<int, Toggle> _toggleDict;
	}
}
