using System;
using Core;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.CharmFilter
{
	// Token: 0x02001319 RID: 4889
	public class CharmFilter_RoninSubView : ICharmFilterSubView
	{
		// Token: 0x17001872 RID: 6258
		// (get) Token: 0x06008EBA RID: 36538 RVA: 0x00153B40 File Offset: 0x00151D40
		public Toggle ToggleRonin
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x17001873 RID: 6259
		// (get) Token: 0x06008EBB RID: 36539 RVA: 0x00153B4E File Offset: 0x00151D4E
		public Toggle ToggleSeal
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x06008EBC RID: 36540 RVA: 0x00153B5C File Offset: 0x00151D5C
		public CharmFilter_RoninSubView(ComponentLinker linker, DataFilter<CharmInfo> filter)
		{
			this._linker = linker;
			this._filter = filter;
			this.ToggleRonin.onValueChanged.AddListener(new UnityAction<bool>(this.OnRoninValueChanged));
			this.ToggleSeal.onValueChanged.AddListener(new UnityAction<bool>(this.OnSealValueChanged));
			this.UpdateUI();
		}

		// Token: 0x06008EBD RID: 36541 RVA: 0x00153BBB File Offset: 0x00151DBB
		public void UpdateUI()
		{
			this.ToggleRonin.SetIsOnWithoutNotify(this._filter.EnsureRule<CharmFilterByRonin>().include);
			this.ToggleSeal.SetIsOnWithoutNotify(this._filter.EnsureRule<CharmFilterBySeal>().include);
		}

		// Token: 0x06008EBE RID: 36542 RVA: 0x00153BF3 File Offset: 0x00151DF3
		private void OnRoninValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<CharmFilterByRonin>().include = this.ToggleRonin.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008EBF RID: 36543 RVA: 0x00153C1C File Offset: 0x00151E1C
		private void OnSealValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<CharmFilterBySeal>().include = this.ToggleSeal.isOn;
			this._filter.Apply();
		}

		// Token: 0x04004486 RID: 17542
		private ComponentLinker _linker;

		// Token: 0x04004487 RID: 17543
		private DataFilter<CharmInfo> _filter;
	}
}
