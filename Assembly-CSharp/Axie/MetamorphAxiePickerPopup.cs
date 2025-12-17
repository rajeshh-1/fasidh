using System;
using System.Collections.Generic;
using Core;
using Core.UIScrollView;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D08 RID: 3336
	public class MetamorphAxiePickerPopup : BaseUIView
	{
		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x0600744D RID: 29773 RVA: 0x001016E6 File Offset: 0x000FF8E6
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x0600744E RID: 29774 RVA: 0x001016F4 File Offset: 0x000FF8F4
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(1);
			}
		}

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x0600744F RID: 29775 RVA: 0x00101702 File Offset: 0x000FF902
		public TMP_InputField InputSearch
		{
			get
			{
				return this._linker.UnsafeGet<TMP_InputField>(2);
			}
		}

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x06007450 RID: 29776 RVA: 0x00101710 File Offset: 0x000FF910
		public TextMeshProUGUI TextTotal
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(3);
			}
		}

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x06007451 RID: 29777 RVA: 0x0010171E File Offset: 0x000FF91E
		public TextMeshProUGUI TextInfo
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(4);
			}
		}

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06007452 RID: 29778 RVA: 0x0010172C File Offset: 0x000FF92C
		public Button BtnMarketplace
		{
			get
			{
				return this._linker.UnsafeGet<Button>(5);
			}
		}

		// Token: 0x06007453 RID: 29779 RVA: 0x0010173C File Offset: 0x000FF93C
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.BtnMarketplace.AddClickListener(new UnityAction(this.OpenMarketplace));
			this.InputSearch.onValueChanged.AddListener(new UnityAction<string>(this.OnInputSearchChanged));
			this.ScrollView.FuncItemType = ((int _) => "axie");
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
			this.ScrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
			this.ScrollView.DataSource = this._viewData.filter.FilteredItems;
		}

		// Token: 0x06007454 RID: 29780 RVA: 0x00101806 File Offset: 0x000FFA06
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (MetamorphAxiePickerPopup.ViewData)initData;
			this._hasCollectible = (this._viewData.filter.Count > 0);
			this.CheckShowNoCollectibleAxies();
			this.RebuildScrollView();
		}

		// Token: 0x06007455 RID: 29781 RVA: 0x00101840 File Offset: 0x000FFA40
		private void OnItemDisplay(ScrollViewItem viewItem)
		{
			AxieData axieData = this._viewData.filter.FilteredItems[viewItem.Index];
			AxieCellView component = viewItem.GetComponent<AxieCellView>();
			component.Setup(axieData);
			MonoBehaviourPool monoBehaviourPool = component.GetComponent<ComponentLinker>().Get<MonoBehaviourPool>("CollectiblePool");
			if (monoBehaviourPool == null)
			{
				return;
			}
			this.SetupTags(axieData, monoBehaviourPool);
		}

		// Token: 0x06007456 RID: 29782 RVA: 0x00101898 File Offset: 0x000FFA98
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			AxieData obj = this._viewData.filter.FilteredItems[viewItem.Index];
			base.HideAndDestroy();
			Action<AxieData> onSelectAxie = this._viewData.onSelectAxie;
			if (onSelectAxie == null)
			{
				return;
			}
			onSelectAxie(obj);
		}

		// Token: 0x06007457 RID: 29783 RVA: 0x001018DD File Offset: 0x000FFADD
		private void OnInputSearchChanged(string value)
		{
			this._viewData.filter.GetRuleAndModify<AxieFilterByKeyword>().keyword = value.Trim();
			this._viewData.filter.Apply();
			this.RebuildScrollView();
		}

		// Token: 0x06007458 RID: 29784 RVA: 0x00101914 File Offset: 0x000FFB14
		private void RebuildScrollView()
		{
			this.TextTotal.text = I2L.SafeGet("metamorph_select_axie_total", null, null).Replace("{num}", this._viewData.filter.Count.ToString());
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06007459 RID: 29785 RVA: 0x00101968 File Offset: 0x000FFB68
		private void CheckShowNoCollectibleAxies()
		{
			bool active = !this._hasCollectible && !string.IsNullOrEmpty(HttpConstants.Current.metamorph.axieMarketplaceUrl);
			this.TextInfo.gameObject.SetActive(!this._hasCollectible);
			this.BtnMarketplace.gameObject.SetActive(active);
		}

		// Token: 0x0600745A RID: 29786 RVA: 0x001019C2 File Offset: 0x000FFBC2
		private void OpenMarketplace()
		{
			Application.OpenURL(HttpConstants.Current.metamorph.axieMarketplaceUrl);
		}

		// Token: 0x0600745B RID: 29787 RVA: 0x001019D8 File Offset: 0x000FFBD8
		private void SetupTags(AxieData axieData, MonoBehaviourPool pool)
		{
			pool.Clear();
			List<string> allTags = axieData.GetAllTags();
			AssetDB instance = Locator<AssetDB>.Instance;
			foreach (string tag in allTags)
			{
				string tagSpriteName = Utils.GetTagSpriteName(tag, true);
				if (instance.Exist(tagSpriteName))
				{
					Image image = pool.Get<Image>();
					Sprite sprite = instance.Get<Sprite>(tagSpriteName);
					image.sprite = sprite;
				}
			}
		}

		// Token: 0x040030E9 RID: 12521
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040030EA RID: 12522
		private MetamorphAxiePickerPopup.ViewData _viewData;

		// Token: 0x040030EB RID: 12523
		private bool _hasCollectible;

		// Token: 0x02000D09 RID: 3337
		public class ViewData
		{
			// Token: 0x040030EC RID: 12524
			public DataFilter<AxieData> filter = new DataFilter<AxieData>();

			// Token: 0x040030ED RID: 12525
			[JsonIgnore]
			public Action<AxieData> onSelectAxie;
		}
	}
}
