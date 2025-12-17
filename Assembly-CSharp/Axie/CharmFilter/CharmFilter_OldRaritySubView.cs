using System;
using System.Collections.Generic;
using Core;
using UnityEngine.UI;

namespace Axie.CharmFilter
{
	// Token: 0x02001313 RID: 4883
	public class CharmFilter_OldRaritySubView : ICharmFilterSubView
	{
		// Token: 0x17001868 RID: 6248
		// (get) Token: 0x06008E9E RID: 36510 RVA: 0x00153605 File Offset: 0x00151805
		public Toggle ToggleCommon
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x17001869 RID: 6249
		// (get) Token: 0x06008E9F RID: 36511 RVA: 0x00153613 File Offset: 0x00151813
		public Toggle ToggleRare
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x1700186A RID: 6250
		// (get) Token: 0x06008EA0 RID: 36512 RVA: 0x00153621 File Offset: 0x00151821
		public Toggle ToggleEpic
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(2);
			}
		}

		// Token: 0x1700186B RID: 6251
		// (get) Token: 0x06008EA1 RID: 36513 RVA: 0x0015362F File Offset: 0x0015182F
		public Toggle ToggleMystic
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(3);
			}
		}

		// Token: 0x06008EA2 RID: 36514 RVA: 0x00153640 File Offset: 0x00151840
		public CharmFilter_OldRaritySubView(ComponentLinker linker, DataFilter<CharmInfo> filter)
		{
			this._linker = linker;
			this._filter = filter;
			this._toggleDict = new Dictionary<Rarity, Toggle>
			{
				{
					Rarity.Common,
					this.ToggleCommon
				},
				{
					Rarity.Rare,
					this.ToggleRare
				},
				{
					Rarity.Epic,
					this.ToggleEpic
				},
				{
					Rarity.Mystic,
					this.ToggleMystic
				}
			};
			foreach (KeyValuePair<Rarity, Toggle> keyValuePair in this._toggleDict)
			{
				Rarity rarity2;
				Toggle toggle;
				keyValuePair.Deconstruct(out rarity2, out toggle);
				Rarity rarity = rarity2;
				toggle.onValueChanged.AddListener(delegate(bool _)
				{
					this.OnToggleChange(rarity);
				});
			}
			this.UpdateUI();
		}

		// Token: 0x06008EA3 RID: 36515 RVA: 0x0015371C File Offset: 0x0015191C
		public void UpdateUI()
		{
			CharmFilterByRarities charmFilterByRarities = this._filter.EnsureRule<CharmFilterByRarities>();
			foreach (KeyValuePair<Rarity, Toggle> keyValuePair in this._toggleDict)
			{
				Rarity rarity;
				Toggle toggle;
				keyValuePair.Deconstruct(out rarity, out toggle);
				Rarity rarity2 = rarity;
				toggle.SetIsOnWithoutNotify(charmFilterByRarities.IsEnable(rarity2));
			}
		}

		// Token: 0x06008EA4 RID: 36516 RVA: 0x00153790 File Offset: 0x00151990
		private void OnToggleChange(Rarity rarity)
		{
			CharmFilterByRarities ruleAndModify = this._filter.GetRuleAndModify<CharmFilterByRarities>();
			bool flag = !ruleAndModify.IsEnable(rarity);
			ruleAndModify.SetEnable(rarity, flag);
			this._filter.Apply();
			this._toggleDict[rarity].SetIsOnWithoutNotify(flag);
		}

		// Token: 0x04004476 RID: 17526
		private ComponentLinker _linker;

		// Token: 0x04004477 RID: 17527
		private DataFilter<CharmInfo> _filter;

		// Token: 0x04004478 RID: 17528
		private Dictionary<Rarity, Toggle> _toggleDict;
	}
}
