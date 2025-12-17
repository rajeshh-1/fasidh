using System;
using Core;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B06 RID: 2822
	public class AxieFilterByAxieTypeView : IAxieFilterView
	{
		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x060068FD RID: 26877 RVA: 0x000D9A86 File Offset: 0x000D7C86
		public Toggle ToggleStarter
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x060068FE RID: 26878 RVA: 0x000D9A94 File Offset: 0x000D7C94
		public Toggle ToggleRonin
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x060068FF RID: 26879 RVA: 0x000D9AA2 File Offset: 0x000D7CA2
		public AxieFilterByAxieTypeView(ComponentLinker linker, DataFilter<AxieData> filter)
		{
			this._linker = linker;
			this._filter = filter;
		}

		// Token: 0x06006900 RID: 26880 RVA: 0x000D9AB8 File Offset: 0x000D7CB8
		public void Init()
		{
			this.ToggleStarter.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnToggleStarterChanged();
			});
			this.ToggleRonin.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnToggleRoninAxieChanged();
			});
		}

		// Token: 0x06006901 RID: 26881 RVA: 0x000D9AF4 File Offset: 0x000D7CF4
		public void UpdateView()
		{
			AxieFilterByType axieFilterByType = this._filter.EnsureRule<AxieFilterByType>();
			this.ToggleStarter.SetIsOnWithoutNotify(axieFilterByType.axieTypes.Contains(AxieType.starter));
			this.ToggleRonin.SetIsOnWithoutNotify(axieFilterByType.axieTypes.Contains(AxieType.ronin));
		}

		// Token: 0x06006902 RID: 26882 RVA: 0x000D9B3B File Offset: 0x000D7D3B
		private void OnToggleStarterChanged()
		{
			if (!this.ToggleStarter.isOn && !this.ToggleRonin.isOn)
			{
				this.ToggleRonin.SetIsOnWithoutNotify(true);
			}
			this.UpdateDataFilter();
		}

		// Token: 0x06006903 RID: 26883 RVA: 0x000D9B69 File Offset: 0x000D7D69
		private void OnToggleRoninAxieChanged()
		{
			if (!this.ToggleStarter.isOn && !this.ToggleRonin.isOn)
			{
				this.ToggleStarter.SetIsOnWithoutNotify(true);
			}
			this.UpdateDataFilter();
		}

		// Token: 0x06006904 RID: 26884 RVA: 0x000D9B98 File Offset: 0x000D7D98
		private void UpdateDataFilter()
		{
			AxieFilterByType ruleAndModify = this._filter.GetRuleAndModify<AxieFilterByType>();
			ruleAndModify.axieTypes.Clear();
			if (this.ToggleStarter.isOn)
			{
				ruleAndModify.axieTypes.Add(AxieType.starter);
			}
			if (this.ToggleRonin.isOn)
			{
				ruleAndModify.axieTypes.Add(AxieType.ronin);
			}
			this._filter.Apply();
		}

		// Token: 0x06006905 RID: 26885 RVA: 0x000D9BFC File Offset: 0x000D7DFC
		public void Clear()
		{
			this._filter.RemoveRule<AxieFilterByType>();
			this._filter.GetRuleAndModify<AxieFilterByType>();
		}

		// Token: 0x06006906 RID: 26886 RVA: 0x000D9C15 File Offset: 0x000D7E15
		public bool IsDirty()
		{
			return this._filter.EnsureRule<AxieFilterByType>().axieTypes.Count != 2;
		}

		// Token: 0x040029D3 RID: 10707
		private readonly ComponentLinker _linker;

		// Token: 0x040029D4 RID: 10708
		private readonly DataFilter<AxieData> _filter;
	}
}
