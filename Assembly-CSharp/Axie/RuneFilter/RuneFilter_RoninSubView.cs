using System;
using Core;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.RuneFilter
{
	// Token: 0x02001307 RID: 4871
	public class RuneFilter_RoninSubView : IRuneFilterSubView
	{
		// Token: 0x17001861 RID: 6241
		// (get) Token: 0x06008E58 RID: 36440 RVA: 0x00152674 File Offset: 0x00150874
		public Toggle ToggleRonin
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x17001862 RID: 6242
		// (get) Token: 0x06008E59 RID: 36441 RVA: 0x00152682 File Offset: 0x00150882
		public Toggle ToggleSeal
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x06008E5A RID: 36442 RVA: 0x00152690 File Offset: 0x00150890
		public RuneFilter_RoninSubView(ComponentLinker linker, DataFilter<RuneInfo> filter)
		{
			this._linker = linker;
			this._filter = filter;
			this.ToggleRonin.onValueChanged.AddListener(new UnityAction<bool>(this.OnRoninValueChanged));
			this.ToggleSeal.onValueChanged.AddListener(new UnityAction<bool>(this.OnSealValueChanged));
			this.UpdateUI();
		}

		// Token: 0x06008E5B RID: 36443 RVA: 0x001526EF File Offset: 0x001508EF
		public void UpdateUI()
		{
			this.ToggleRonin.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByRonin>().include);
			this.ToggleSeal.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterBySeal>().include);
		}

		// Token: 0x06008E5C RID: 36444 RVA: 0x00152727 File Offset: 0x00150927
		private void OnRoninValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByRonin>().include = this.ToggleRonin.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E5D RID: 36445 RVA: 0x00152750 File Offset: 0x00150950
		private void OnSealValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterBySeal>().include = this.ToggleSeal.isOn;
			this._filter.Apply();
		}

		// Token: 0x04004455 RID: 17493
		private ComponentLinker _linker;

		// Token: 0x04004456 RID: 17494
		private DataFilter<RuneInfo> _filter;
	}
}
