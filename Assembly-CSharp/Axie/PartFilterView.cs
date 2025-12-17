using System;
using System.Collections;
using System.Collections.Generic;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000B21 RID: 2849
	public class PartFilterView : BaseUIView
	{
		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x060069D5 RID: 27093 RVA: 0x000DC072 File Offset: 0x000DA272
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x060069D6 RID: 27094 RVA: 0x000DC080 File Offset: 0x000DA280
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(1);
			}
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x060069D7 RID: 27095 RVA: 0x000DC08E File Offset: 0x000DA28E
		public RectTransform TFParts
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(2);
			}
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x060069D8 RID: 27096 RVA: 0x000DC09C File Offset: 0x000DA29C
		public ComponentLinker PrefabPart
		{
			get
			{
				return this._linker.UnsafeGet<ComponentLinker>(3);
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x060069D9 RID: 27097 RVA: 0x000DC0AA File Offset: 0x000DA2AA
		public TMP_InputField InputSearch
		{
			get
			{
				return this._linker.UnsafeGet<TMP_InputField>(4);
			}
		}

		// Token: 0x060069DA RID: 27098 RVA: 0x000DC0B8 File Offset: 0x000DA2B8
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (PartFilterView.ViewData)initData;
			this.InitData();
			this.InitUI();
			if (this._viewData.allowPartType == PartType.None)
			{
				this.OnPartSelected(PartType.Eyes);
				return;
			}
			this.OnPartSelected(this._viewData.allowPartType);
		}

		// Token: 0x060069DB RID: 27099 RVA: 0x000DC10C File Offset: 0x000DA30C
		private void InitUI()
		{
			this.BtnClose.onClick.AddListener(new UnityAction(base.HideAndDestroy));
			this.InputSearch.onValueChanged.AddListener(delegate(string _)
			{
				this.OnSearchChanged();
			});
			this.ScrollView.FuncItemType = ((int _) => "card");
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this.ScrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
			this.ScrollView.DataSource = this._filter.FilteredItems;
			using (IEnumerator enumerator = Enum.GetValues(typeof(PartType)).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PartType part = (PartType)enumerator.Current;
					if (part != PartType.None && (this._viewData.allowPartType == PartType.None || this._viewData.allowPartType == part))
					{
						PartFilterView.PartToggle partToggle = new PartFilterView.PartToggle(UnityEngine.Object.Instantiate<ComponentLinker>(this.PrefabPart, this.TFParts));
						partToggle.Image.sprite = part.GetGoldenSprite();
						partToggle.Text.text = part.LName();
						partToggle.Toggle.onValueChanged.AddListener(delegate(bool _)
						{
							this.OnPartSelected(part);
						});
						this._partToggles[part] = partToggle;
					}
				}
			}
			this.PrefabPart.gameObject.SetActive(false);
		}

		// Token: 0x060069DC RID: 27100 RVA: 0x000DC2D4 File Offset: 0x000DA4D4
		private void InitData()
		{
			CardInfos cardInfos = Locator<DataSystem>.Instance.Get<CardInfos>(null);
			this._filter.GetRuleAndModify<CardFilterByType>().isNft = this._viewData.isNft;
			this._filter.GetRuleAndModify<CardFilterByType>().isStarter = this._viewData.isStarter;
			this._filter.SetItems(cardInfos.Items, true);
		}

		// Token: 0x060069DD RID: 27101 RVA: 0x000DC338 File Offset: 0x000DA538
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			CardView component = viewItem.GetComponent<CardView>();
			int index = viewItem.Index;
			CardInfo cardInfo = this._filter.Get(index);
			component.SetCardInfo(cardInfo, null);
		}

		// Token: 0x060069DE RID: 27102 RVA: 0x000DC368 File Offset: 0x000DA568
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			if (this._viewData.onSelected == null)
			{
				return;
			}
			CardInfo obj = this._filter.Get(viewItem.Index);
			this._viewData.onSelected(obj);
			base.HideAndDestroy();
		}

		// Token: 0x060069DF RID: 27103 RVA: 0x000DC3AC File Offset: 0x000DA5AC
		private void OnSearchChanged()
		{
			this._filter.GetRuleAndModify<CardFilterByKeyword>().keyword = this.InputSearch.text;
			this._filter.Apply();
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x060069E0 RID: 27104 RVA: 0x000DC3E4 File Offset: 0x000DA5E4
		private void OnPartSelected(PartType part)
		{
			foreach (KeyValuePair<PartType, PartFilterView.PartToggle> keyValuePair in this._partToggles)
			{
				bool flag = keyValuePair.Key == part;
				keyValuePair.Value.Toggle.SetIsOnWithoutNotify(flag);
				keyValuePair.Value.Toggle.interactable = !flag;
			}
			this._filter.GetRuleAndModify<CardFilterByPartType>().partType = part;
			this._filter.Apply();
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x04002A1F RID: 10783
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002A20 RID: 10784
		private readonly DataFilter<CardInfo> _filter = new DataFilter<CardInfo>();

		// Token: 0x04002A21 RID: 10785
		private PartFilterView.ViewData _viewData;

		// Token: 0x04002A22 RID: 10786
		private Dictionary<PartType, PartFilterView.PartToggle> _partToggles = new Dictionary<PartType, PartFilterView.PartToggle>();

		// Token: 0x02000B22 RID: 2850
		public class ViewData
		{
			// Token: 0x04002A23 RID: 10787
			public Action<CardInfo> onSelected;

			// Token: 0x04002A24 RID: 10788
			public PartType allowPartType = PartType.None;

			// Token: 0x04002A25 RID: 10789
			public bool isNft = true;

			// Token: 0x04002A26 RID: 10790
			public bool isStarter = true;
		}

		// Token: 0x02000B23 RID: 2851
		private class PartToggle
		{
			// Token: 0x1700122E RID: 4654
			// (get) Token: 0x060069E4 RID: 27108 RVA: 0x000DC4CF File Offset: 0x000DA6CF
			public Toggle Toggle
			{
				get
				{
					return this._linker.UnsafeGet<Toggle>(0);
				}
			}

			// Token: 0x1700122F RID: 4655
			// (get) Token: 0x060069E5 RID: 27109 RVA: 0x000DC4DD File Offset: 0x000DA6DD
			public Image Image
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x17001230 RID: 4656
			// (get) Token: 0x060069E6 RID: 27110 RVA: 0x000DC4EB File Offset: 0x000DA6EB
			public TextMeshProUGUI Text
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x060069E7 RID: 27111 RVA: 0x000DC4F9 File Offset: 0x000DA6F9
			public PartToggle(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x04002A27 RID: 10791
			private ComponentLinker _linker;
		}
	}
}
