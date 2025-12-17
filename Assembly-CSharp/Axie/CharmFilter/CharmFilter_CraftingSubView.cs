using System;
using Core;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.CharmFilter
{
	// Token: 0x02001312 RID: 4882
	public class CharmFilter_CraftingSubView : ICharmFilterSubView
	{
		// Token: 0x17001864 RID: 6244
		// (get) Token: 0x06008E94 RID: 36500 RVA: 0x00153416 File Offset: 0x00151616
		public Toggle ToggleCraftable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x17001865 RID: 6245
		// (get) Token: 0x06008E95 RID: 36501 RVA: 0x00153424 File Offset: 0x00151624
		public Toggle ToggleUncraftable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x17001866 RID: 6246
		// (get) Token: 0x06008E96 RID: 36502 RVA: 0x00153432 File Offset: 0x00151632
		public Toggle ToggleDisenchantable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(2);
			}
		}

		// Token: 0x17001867 RID: 6247
		// (get) Token: 0x06008E97 RID: 36503 RVA: 0x00153440 File Offset: 0x00151640
		public Toggle ToggleUndisenchantable
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(3);
			}
		}

		// Token: 0x06008E98 RID: 36504 RVA: 0x00153450 File Offset: 0x00151650
		public CharmFilter_CraftingSubView(ComponentLinker linker, DataFilter<CharmInfo> filter)
		{
			this._linker = linker;
			this._filter = filter;
			this.ToggleCraftable.onValueChanged.AddListener(new UnityAction<bool>(this.OnCraftableValueChanged));
			this.ToggleUncraftable.onValueChanged.AddListener(new UnityAction<bool>(this.OnUncraftableValueChanged));
			this.ToggleDisenchantable.onValueChanged.AddListener(new UnityAction<bool>(this.OnDisenchantableValueChanged));
			this.ToggleUndisenchantable.onValueChanged.AddListener(new UnityAction<bool>(this.OnUndisenchantableValueChanged));
			this.UpdateUI();
		}

		// Token: 0x06008E99 RID: 36505 RVA: 0x001534E8 File Offset: 0x001516E8
		public void UpdateUI()
		{
			this.ToggleCraftable.SetIsOnWithoutNotify(this._filter.EnsureRule<CharmFilterByCraftable>().include);
			this.ToggleUncraftable.SetIsOnWithoutNotify(this._filter.EnsureRule<CharmFilterByUncraftable>().include);
			this.ToggleDisenchantable.SetIsOnWithoutNotify(this._filter.EnsureRule<CharmFilterByDisenchantable>().include);
			this.ToggleUndisenchantable.SetIsOnWithoutNotify(this._filter.EnsureRule<CharmFilterByUndisenchantable>().include);
		}

		// Token: 0x06008E9A RID: 36506 RVA: 0x00153561 File Offset: 0x00151761
		private void OnCraftableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<CharmFilterByCraftable>().include = this.ToggleCraftable.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E9B RID: 36507 RVA: 0x0015358A File Offset: 0x0015178A
		private void OnUncraftableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<CharmFilterByUncraftable>().include = this.ToggleUncraftable.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E9C RID: 36508 RVA: 0x001535B3 File Offset: 0x001517B3
		private void OnDisenchantableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<CharmFilterByDisenchantable>().include = this.ToggleDisenchantable.isOn;
			this._filter.Apply();
		}

		// Token: 0x06008E9D RID: 36509 RVA: 0x001535DC File Offset: 0x001517DC
		private void OnUndisenchantableValueChanged(bool _)
		{
			this._filter.GetRuleAndModify<CharmFilterByUndisenchantable>().include = this.ToggleUndisenchantable.isOn;
			this._filter.Apply();
		}

		// Token: 0x04004474 RID: 17524
		private ComponentLinker _linker;

		// Token: 0x04004475 RID: 17525
		private DataFilter<CharmInfo> _filter;
	}
}
