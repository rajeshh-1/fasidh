using System;
using Core;

namespace Axie
{
	// Token: 0x02000B13 RID: 2835
	public class AxieFilterByStatusView : IAxieFilterView
	{
		// Token: 0x06006964 RID: 26980 RVA: 0x000DAD88 File Offset: 0x000D8F88
		public AxieFilterByStatusView(ComponentLinker linker, DataFilter<AxieData> filter)
		{
			this._linker = linker;
			this._filter = filter;
		}

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x06006965 RID: 26981 RVA: 0x000DAD9E File Offset: 0x000D8F9E
		public StatefulToggle ToggleOwned
		{
			get
			{
				return this._linker.UnsafeGet<StatefulToggle>(0);
			}
		}

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x06006966 RID: 26982 RVA: 0x000DADAC File Offset: 0x000D8FAC
		public StatefulToggle ToggleDelegated
		{
			get
			{
				return this._linker.UnsafeGet<StatefulToggle>(1);
			}
		}

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x06006967 RID: 26983 RVA: 0x000DADBA File Offset: 0x000D8FBA
		public StatefulToggle ToggleMorphed
		{
			get
			{
				return this._linker.UnsafeGet<StatefulToggle>(2);
			}
		}

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x06006968 RID: 26984 RVA: 0x000DADC8 File Offset: 0x000D8FC8
		public StatefulToggle ToggleDelegating
		{
			get
			{
				return this._linker.UnsafeGet<StatefulToggle>(3);
			}
		}

		// Token: 0x06006969 RID: 26985 RVA: 0x000DADD8 File Offset: 0x000D8FD8
		public void Init()
		{
			this.ToggleOwned.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnOwnedChanged();
			});
			this.ToggleDelegated.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnDelegatedChanged();
			});
			this.ToggleMorphed.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnMorphChanged();
			});
			this.ToggleDelegating.onValueChanged.AddListener(delegate(bool _)
			{
				this.OnDelegatingChanged();
			});
		}

		// Token: 0x0600696A RID: 26986 RVA: 0x000DAE58 File Offset: 0x000D9058
		public void UpdateView()
		{
			AxieFilterByStatus ruleAndModify = this._filter.GetRuleAndModify<AxieFilterByStatus>();
			this.ToggleOwned.SetIsOnWithoutNotify(ruleAndModify.isOwned);
			this.ToggleDelegated.SetIsOnWithoutNotify(ruleAndModify.isDelegated);
			this.ToggleMorphed.SetIsOnWithoutNotify(ruleAndModify.isMorphed);
			this.ToggleDelegating.SetIsOnWithoutNotify(ruleAndModify.isDelegating);
			AxieFilterByDelegation axieFilterByDelegation = this._filter.EnsureRule<AxieFilterByDelegation>();
			if (axieFilterByDelegation != null)
			{
				this.ToggleDelegating.SetUsable(!axieFilterByDelegation.HideDelegating);
				this.ToggleDelegated.SetUsable(!axieFilterByDelegation.HideDelegated);
				if (axieFilterByDelegation.HideDelegating)
				{
					this.ToggleDelegating.SetIsOnWithoutNotify(false);
				}
				if (axieFilterByDelegation.HideDelegated)
				{
					this.ToggleDelegated.SetIsOnWithoutNotify(false);
				}
			}
		}

		// Token: 0x0600696B RID: 26987 RVA: 0x000DAF14 File Offset: 0x000D9114
		public void Clear()
		{
			this._filter.RemoveRule<AxieFilterByStatus>();
			this._filter.GetRuleAndModify<AxieFilterByStatus>();
		}

		// Token: 0x0600696C RID: 26988 RVA: 0x000DAF30 File Offset: 0x000D9130
		public bool IsDirty()
		{
			AxieFilterByStatus axieFilterByStatus = this._filter.EnsureRule<AxieFilterByStatus>();
			return !axieFilterByStatus.isOwned || !axieFilterByStatus.isDelegated || !axieFilterByStatus.isDelegating || !axieFilterByStatus.isMorphed;
		}

		// Token: 0x0600696D RID: 26989 RVA: 0x000DAF6C File Offset: 0x000D916C
		private void OnOwnedChanged()
		{
			this._filter.GetRuleAndModify<AxieFilterByStatus>().isOwned = this.ToggleOwned.isOn;
			this._filter.Apply();
		}

		// Token: 0x0600696E RID: 26990 RVA: 0x000DAF95 File Offset: 0x000D9195
		private void OnDelegatedChanged()
		{
			this._filter.GetRuleAndModify<AxieFilterByStatus>().isDelegated = this.ToggleDelegated.isOn;
			this._filter.Apply();
		}

		// Token: 0x0600696F RID: 26991 RVA: 0x000DAFBE File Offset: 0x000D91BE
		private void OnMorphChanged()
		{
			this._filter.GetRuleAndModify<AxieFilterByStatus>().isMorphed = this.ToggleMorphed.isOn;
			this._filter.Apply();
		}

		// Token: 0x06006970 RID: 26992 RVA: 0x000DAFE7 File Offset: 0x000D91E7
		private void OnDelegatingChanged()
		{
			this._filter.GetRuleAndModify<AxieFilterByStatus>().isDelegating = this.ToggleDelegating.isOn;
			this._filter.Apply();
		}

		// Token: 0x040029F2 RID: 10738
		private ComponentLinker _linker;

		// Token: 0x040029F3 RID: 10739
		private DataFilter<AxieData> _filter;
	}
}
