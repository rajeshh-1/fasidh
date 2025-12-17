using System;
using Core;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.CharmFilter
{
	// Token: 0x02001315 RID: 4885
	public class CharmFilter_OwningSubView : ICharmFilterSubView
	{
		// Token: 0x1700186C RID: 6252
		// (get) Token: 0x06008EA7 RID: 36519 RVA: 0x001537EB File Offset: 0x001519EB
		public Toggle ToggleOwned
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x1700186D RID: 6253
		// (get) Token: 0x06008EA8 RID: 36520 RVA: 0x001537F9 File Offset: 0x001519F9
		public Toggle ToggleUnowned
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x06008EA9 RID: 36521 RVA: 0x00153808 File Offset: 0x00151A08
		public CharmFilter_OwningSubView(ComponentLinker linker, DataFilter<CharmInfo> filter)
		{
			this._linker = linker;
			this._filter = filter;
			this.ToggleOwned.onValueChanged.AddListener(new UnityAction<bool>(this.OnOwnedValueChanged));
			this.ToggleUnowned.onValueChanged.AddListener(new UnityAction<bool>(this.OnUnownedValueChanged));
			this.UpdateUI();
		}

		// Token: 0x06008EAA RID: 36522 RVA: 0x00153867 File Offset: 0x00151A67
		public void UpdateUI()
		{
			this.ToggleOwned.SetIsOnWithoutNotify(this._filter.EnsureRule<CharmFilterByOwned>().include);
			this.ToggleUnowned.SetIsOnWithoutNotify(this._filter.EnsureRule<CharmFilterByUnowned>().include);
		}

		// Token: 0x06008EAB RID: 36523 RVA: 0x0015389F File Offset: 0x00151A9F
		private void OnOwnedValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<CharmFilterByOwned>().include = this.ToggleOwned.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008EAC RID: 36524 RVA: 0x001538C8 File Offset: 0x00151AC8
		private void OnUnownedValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<CharmFilterByUnowned>().include = this.ToggleUnowned.isOn;
			this._filter.Apply();
		}

		// Token: 0x0400447B RID: 17531
		private ComponentLinker _linker;

		// Token: 0x0400447C RID: 17532
		private DataFilter<CharmInfo> _filter;
	}
}
