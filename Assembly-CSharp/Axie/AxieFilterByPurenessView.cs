using System;
using Core;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B12 RID: 2834
	public class AxieFilterByPurenessView : IAxieFilterView
	{
		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x0600695A RID: 26970 RVA: 0x000DAC21 File Offset: 0x000D8E21
		public Button BtnPrev
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x0600695B RID: 26971 RVA: 0x000DAC2F File Offset: 0x000D8E2F
		public Button BtnNext
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x0600695C RID: 26972 RVA: 0x000DAC3D File Offset: 0x000D8E3D
		public TextMeshProUGUI Text
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(2);
			}
		}

		// Token: 0x0600695D RID: 26973 RVA: 0x000DAC4B File Offset: 0x000D8E4B
		public AxieFilterByPurenessView(ComponentLinker linker, DataFilter<AxieData> filter)
		{
			this._linker = linker;
			this._filter = filter;
		}

		// Token: 0x0600695E RID: 26974 RVA: 0x000DAC61 File Offset: 0x000D8E61
		public void Init()
		{
			this.BtnPrev.onClick.AddListener(new UnityAction(this.OnPurenessPrevClicked));
			this.BtnNext.onClick.AddListener(new UnityAction(this.OnPurenessNextClicked));
		}

		// Token: 0x0600695F RID: 26975 RVA: 0x000DAC9C File Offset: 0x000D8E9C
		public void UpdateView()
		{
			AxieFilterByPureness axieFilterByPureness = this._filter.EnsureRule<AxieFilterByPureness>();
			this.Text.text = ((axieFilterByPureness.value == 0) ? I2L.all : axieFilterByPureness.value.ToString());
			this.BtnPrev.interactable = (axieFilterByPureness.value > 0);
			this.BtnNext.interactable = (axieFilterByPureness.value < 7);
		}

		// Token: 0x06006960 RID: 26976 RVA: 0x000DAD02 File Offset: 0x000D8F02
		private void OnPurenessPrevClicked()
		{
			this._filter.GetRuleAndModify<AxieFilterByPureness>().value--;
			this.UpdateView();
			this._filter.Apply();
		}

		// Token: 0x06006961 RID: 26977 RVA: 0x000DAD2E File Offset: 0x000D8F2E
		private void OnPurenessNextClicked()
		{
			this._filter.GetRuleAndModify<AxieFilterByPureness>().value++;
			this.UpdateView();
			this._filter.Apply();
		}

		// Token: 0x06006962 RID: 26978 RVA: 0x000DAD5A File Offset: 0x000D8F5A
		public void Clear()
		{
			this._filter.RemoveRule<AxieFilterByPureness>();
			this._filter.GetRuleAndModify<AxieFilterByPureness>();
		}

		// Token: 0x06006963 RID: 26979 RVA: 0x000DAD73 File Offset: 0x000D8F73
		public bool IsDirty()
		{
			return this._filter.EnsureRule<AxieFilterByPureness>().value > 0;
		}

		// Token: 0x040029EF RID: 10735
		private const int kMaxPureness = 7;

		// Token: 0x040029F0 RID: 10736
		private readonly ComponentLinker _linker;

		// Token: 0x040029F1 RID: 10737
		private readonly DataFilter<AxieData> _filter;
	}
}
