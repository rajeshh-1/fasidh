using System;
using Core;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B0E RID: 2830
	public class AxieFilterByEquipmentView : IAxieFilterView
	{
		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06006937 RID: 26935 RVA: 0x000DA73E File Offset: 0x000D893E
		public Toggle ToggleRune
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(0);
			}
		}

		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06006938 RID: 26936 RVA: 0x000DA74C File Offset: 0x000D894C
		public Toggle ToggleCharm
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(1);
			}
		}

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06006939 RID: 26937 RVA: 0x000DA75A File Offset: 0x000D895A
		public Toggle ToggleNone
		{
			get
			{
				return this._linker.UnsafeGet<Toggle>(2);
			}
		}

		// Token: 0x0600693A RID: 26938 RVA: 0x000DA768 File Offset: 0x000D8968
		public AxieFilterByEquipmentView(ComponentLinker linker, DataFilter<AxieData> filter)
		{
			this._linker = linker;
			this._filter = filter;
		}

		// Token: 0x0600693B RID: 26939 RVA: 0x000DA780 File Offset: 0x000D8980
		public void Init()
		{
			this.ToggleRune.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnHasRuneChanged();
			});
			this.ToggleCharm.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnHasCharmChanged();
			});
			this.ToggleNone.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnHasNoneChanged();
			});
		}

		// Token: 0x0600693C RID: 26940 RVA: 0x000DA7E4 File Offset: 0x000D89E4
		public void UpdateView()
		{
			AxieFilterByEquipment axieFilterByEquipment = this._filter.EnsureRule<AxieFilterByEquipment>();
			this.ToggleRune.SetIsOnWithoutNotify(axieFilterByEquipment.hasRune);
			this.ToggleCharm.SetIsOnWithoutNotify(axieFilterByEquipment.hasCharm);
			this.ToggleNone.SetIsOnWithoutNotify(axieFilterByEquipment.hasNone);
		}

		// Token: 0x0600693D RID: 26941 RVA: 0x000DA830 File Offset: 0x000D8A30
		private void OnHasRuneChanged()
		{
			this._filter.GetRuleAndModify<AxieFilterByEquipment>().hasRune = this.ToggleRune.isOn;
			this._filter.Apply();
		}

		// Token: 0x0600693E RID: 26942 RVA: 0x000DA859 File Offset: 0x000D8A59
		private void OnHasCharmChanged()
		{
			this._filter.GetRuleAndModify<AxieFilterByEquipment>().hasCharm = this.ToggleCharm.isOn;
			this._filter.Apply();
		}

		// Token: 0x0600693F RID: 26943 RVA: 0x000DA882 File Offset: 0x000D8A82
		private void OnHasNoneChanged()
		{
			this._filter.GetRuleAndModify<AxieFilterByEquipment>().hasNone = this.ToggleNone.isOn;
			this._filter.Apply();
		}

		// Token: 0x06006940 RID: 26944 RVA: 0x000DA8AB File Offset: 0x000D8AAB
		public void Clear()
		{
			this._filter.RemoveRule<AxieFilterByEquipment>();
			this._filter.GetRuleAndModify<AxieFilterByEquipment>();
		}

		// Token: 0x06006941 RID: 26945 RVA: 0x000DA8C4 File Offset: 0x000D8AC4
		public bool IsDirty()
		{
			AxieFilterByEquipment axieFilterByEquipment = this._filter.EnsureRule<AxieFilterByEquipment>();
			return !axieFilterByEquipment.hasCharm || !axieFilterByEquipment.hasNone || !axieFilterByEquipment.hasRune;
		}

		// Token: 0x040029E6 RID: 10726
		private readonly ComponentLinker _linker;

		// Token: 0x040029E7 RID: 10727
		private readonly DataFilter<AxieData> _filter;
	}
}
