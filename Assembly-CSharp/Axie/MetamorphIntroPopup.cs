using System;
using System.Linq;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D19 RID: 3353
	public class MetamorphIntroPopup : BaseUIView
	{
		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x060074AC RID: 29868 RVA: 0x00102A76 File Offset: 0x00100C76
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x060074AD RID: 29869 RVA: 0x00102A84 File Offset: 0x00100C84
		public Button BtnGuide
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x060074AE RID: 29870 RVA: 0x00102A92 File Offset: 0x00100C92
		public Button BtnMorph
		{
			get
			{
				return this._linker.UnsafeGet<Button>(2);
			}
		}

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x060074AF RID: 29871 RVA: 0x00102AA0 File Offset: 0x00100CA0
		public Button BtnUpdate
		{
			get
			{
				return this._linker.UnsafeGet<Button>(3);
			}
		}

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x060074B0 RID: 29872 RVA: 0x00102AAE File Offset: 0x00100CAE
		public Image ImgNoti
		{
			get
			{
				return this._linker.UnsafeGet<Image>(4);
			}
		}

		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x060074B1 RID: 29873 RVA: 0x00102ABC File Offset: 0x00100CBC
		public RectTransform TfWarningDevolve
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(5);
			}
		}

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x060074B2 RID: 29874 RVA: 0x00102ACA File Offset: 0x00100CCA
		public TextMeshProUGUI TxtWarningDevolve
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(6);
			}
		}

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x060074B3 RID: 29875 RVA: 0x00102AD8 File Offset: 0x00100CD8
		public TextMeshProUGUI TxtDesc
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(7);
			}
		}

		// Token: 0x060074B4 RID: 29876 RVA: 0x00102AE8 File Offset: 0x00100CE8
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.BtnGuide.AddClickListener(new UnityAction(this.OnGuideClicked));
			this.BtnMorph.AddClickListener(new UnityAction(this.OnMorphClicked));
			this.BtnUpdate.AddClickListener(new UnityAction(this.OnMorphClicked));
			this.ImgNoti.gameObject.SetActive(GameServerAPI.AxiesData.ShouldShowRedDot());
			this._filter.EnsureRule<AxieFilterByCollectible>();
			this._filter.EnsureRule<AxieFilterByMorphable>();
			this._filter.SetItems(GameServerAPI.AxiesData.Items, true);
			this._filter.SetItems((from axie in this._filter.FilteredItems
			orderby axie.IsExceedMaxMorph() descending
			select axie).ToList<AxieData>().AsReadOnly(), true);
			int num = this._filter.FilteredItems.Count((AxieData axie) => axie.IsExceedMaxMorph());
			this.BtnMorph.SafeActive(num == 0);
			this.TxtDesc.SafeActive(num == 0);
			this.BtnUpdate.SafeActive(num > 0);
			this.TfWarningDevolve.SafeActive(num > 0);
			this.TxtWarningDevolve.text = I2L.SafeGet("metamorph_intro_warning_devolve", null, null).Replace("{num}", num.ToString());
		}

		// Token: 0x060074B5 RID: 29877 RVA: 0x00102C74 File Offset: 0x00100E74
		private void OnGuideClicked()
		{
			UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Morph", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060074B6 RID: 29878 RVA: 0x00102CA4 File Offset: 0x00100EA4
		private void OnMorphClicked()
		{
			base.HideAndDestroy();
			UnitySingleton<UIManager>.instance.Show("Metamorph/MetamorphAxiePicker", LayerType.Popup, ViewTransitionType.Active, null, new MetamorphAxiePickerPopup.ViewData
			{
				filter = this._filter,
				onSelectAxie = new Action<AxieData>(this.OnAxieSelected)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060074B7 RID: 29879 RVA: 0x00102CF9 File Offset: 0x00100EF9
		private void OnAxieSelected(AxieData axieData)
		{
			UnitySingleton<UIManager>.instance.ShowPanel("Metamorph/MetamorphDetail", new MetamorphDetailView.ViewData
			{
				axieData = axieData
			}, null, null);
		}

		// Token: 0x04003119 RID: 12569
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400311A RID: 12570
		private DataFilter<AxieData> _filter = new DataFilter<AxieData>();
	}
}
