using System;
using Core;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.RuneFilter
{
	// Token: 0x02001302 RID: 4866
	public class RuneFilter_CraftingSubView : IRuneFilterSubView
	{
		// Token: 0x17001854 RID: 6228
		// (get) Token: 0x06008E35 RID: 36405 RVA: 0x00151FE5 File Offset: 0x001501E5
		public Toggle ToggleCraftable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x17001855 RID: 6229
		// (get) Token: 0x06008E36 RID: 36406 RVA: 0x00151FF3 File Offset: 0x001501F3
		public Toggle ToggleUncraftable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x17001856 RID: 6230
		// (get) Token: 0x06008E37 RID: 36407 RVA: 0x00152001 File Offset: 0x00150201
		public Toggle ToggleDisenchantable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(2);
			}
		}

		// Token: 0x17001857 RID: 6231
		// (get) Token: 0x06008E38 RID: 36408 RVA: 0x0015200F File Offset: 0x0015020F
		public Toggle ToggleUndisenchantable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(3);
			}
		}

		// Token: 0x17001858 RID: 6232
		// (get) Token: 0x06008E39 RID: 36409 RVA: 0x0015201D File Offset: 0x0015021D
		public Toggle ToggleReadyToUpgrade
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(4);
			}
		}

		// Token: 0x17001859 RID: 6233
		// (get) Token: 0x06008E3A RID: 36410 RVA: 0x0015202B File Offset: 0x0015022B
		public Toggle ToggleUpgradable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(5);
			}
		}

		// Token: 0x1700185A RID: 6234
		// (get) Token: 0x06008E3B RID: 36411 RVA: 0x00152039 File Offset: 0x00150239
		public Toggle ToggleNotUpgradable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(6);
			}
		}

		// Token: 0x06008E3C RID: 36412 RVA: 0x00152048 File Offset: 0x00150248
		public RuneFilter_CraftingSubView(ComponentLinker linker, DataFilter<RuneInfo> filter)
		{
			this._linker = linker;
			this._filter = filter;
			this.ToggleCraftable.onValueChanged.AddListener(new UnityAction<bool>(this.OnCraftableValueChanged));
			this.ToggleUncraftable.onValueChanged.AddListener(new UnityAction<bool>(this.OnUncraftableValueChanged));
			this.ToggleDisenchantable.onValueChanged.AddListener(new UnityAction<bool>(this.OnDisenchantableValueChanged));
			this.ToggleUndisenchantable.onValueChanged.AddListener(new UnityAction<bool>(this.OnUndisenchantableValueChanged));
			this.ToggleReadyToUpgrade.onValueChanged.AddListener(new UnityAction<bool>(this.OnReadyToUpgradeValueChanged));
			this.ToggleUpgradable.onValueChanged.AddListener(new UnityAction<bool>(this.OnUpgradableValueChanged));
			this.ToggleNotUpgradable.onValueChanged.AddListener(new UnityAction<bool>(this.OnNotUpgradableValueChanged));
			this.UpdateUI();
		}

		// Token: 0x06008E3D RID: 36413 RVA: 0x00152134 File Offset: 0x00150334
		public void UpdateUI()
		{
			this.ToggleCraftable.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByCraftable>().include);
			this.ToggleUncraftable.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByUncraftable>().include);
			this.ToggleDisenchantable.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByDisenchantable>().include);
			this.ToggleUndisenchantable.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByUndisenchantable>().include);
			this.ToggleReadyToUpgrade.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByUpgradable>().readyToUpgrade);
			this.ToggleUpgradable.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByUpgradable>().upgradable);
			this.ToggleNotUpgradable.SetIsOnWithoutNotify(this._filter.EnsureRule<RuneFilterByUpgradable>().notUpgradable);
		}

		// Token: 0x06008E3E RID: 36414 RVA: 0x001521FE File Offset: 0x001503FE
		private void OnCraftableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByCraftable>().include = this.ToggleCraftable.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E3F RID: 36415 RVA: 0x00152227 File Offset: 0x00150427
		private void OnUncraftableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByUncraftable>().include = this.ToggleUncraftable.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E40 RID: 36416 RVA: 0x00152250 File Offset: 0x00150450
		private void OnDisenchantableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByDisenchantable>().include = this.ToggleDisenchantable.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E41 RID: 36417 RVA: 0x00152279 File Offset: 0x00150479
		private void OnUndisenchantableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByUndisenchantable>().include = this.ToggleUndisenchantable.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E42 RID: 36418 RVA: 0x001522A2 File Offset: 0x001504A2
		private void OnReadyToUpgradeValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByUpgradable>().readyToUpgrade = this.ToggleReadyToUpgrade.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E43 RID: 36419 RVA: 0x001522CB File Offset: 0x001504CB
		private void OnUpgradableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByUpgradable>().upgradable = this.ToggleUpgradable.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E44 RID: 36420 RVA: 0x001522F4 File Offset: 0x001504F4
		private void OnNotUpgradableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<RuneFilterByUpgradable>().notUpgradable = this.ToggleNotUpgradable.isOn;
			this._filter.Apply();
		}

		// Token: 0x04004448 RID: 17480
		private ComponentLinker _linker;

		// Token: 0x04004449 RID: 17481
		private DataFilter<RuneInfo> _filter;
	}
}
