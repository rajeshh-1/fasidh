using System;
using Core;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.RuneFilter
{
	// Token: 0x02001303 RID: 4867
	public class RuneFilter_OwningSubView : IRuneFilterSubView
	{
		// Token: 0x1700185B RID: 6235
		// (get) Token: 0x06008E45 RID: 36421 RVA: 0x0015231D File Offset: 0x0015051D
		public Toggle ToggleOwned
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x1700185C RID: 6236
		// (get) Token: 0x06008E46 RID: 36422 RVA: 0x0015232B File Offset: 0x0015052B
		public Toggle ToggleUnowned
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x06008E47 RID: 36423 RVA: 0x0015233C File Offset: 0x0015053C
		public RuneFilter_OwningSubView(ComponentLinker linker, DataFilter<RuneInfo> filter)
		{
			this._linker = linker;
			this._filter = filter;
			this.ToggleOwned.onValueChanged.AddListener(new UnityAction<bool>(this.OnOwnedValueChanged));
			this.ToggleUnowned.onValueChanged.AddListener(new UnityAction<bool>(this.OnUnownedValueChanged));
			this.UpdateUI();
		}

		// Token: 0x06008E48 RID: 36424 RVA: 0x0015239B File Offset: 0x0015059B
		public void UpdateUI()
		{
			this.ToggleOwned.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByOwned>().include);
			this.ToggleUnowned.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByUnowned>().include);
		}

		// Token: 0x06008E49 RID: 36425 RVA: 0x001523D3 File Offset: 0x001505D3
		private void OnOwnedValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByOwned>().include = this.ToggleOwned.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E4A RID: 36426 RVA: 0x001523FC File Offset: 0x001505FC
		private void OnUnownedValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByUnowned>().include = this.ToggleUnowned.isOn;
			this._filter.Apply();
		}

		// Token: 0x0400444A RID: 17482
		private ComponentLinker _linker;

		// Token: 0x0400444B RID: 17483
		private DataFilter<RuneInfo> _filter;
	}
}
