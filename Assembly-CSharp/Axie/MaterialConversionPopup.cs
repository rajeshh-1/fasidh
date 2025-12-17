using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CE4 RID: 3300
	public class MaterialConversionPopup : BaseUIView
	{
		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x0600733D RID: 29501 RVA: 0x000FD903 File Offset: 0x000FBB03
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x0600733E RID: 29502 RVA: 0x000FD911 File Offset: 0x000FBB11
		public Button BtnConvert
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x0600733F RID: 29503 RVA: 0x000FD91F File Offset: 0x000FBB1F
		public Button BtnGoToShop
		{
			get
			{
				return this._linker.UnsafeGet<Button>(2);
			}
		}

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x06007340 RID: 29504 RVA: 0x000FD92D File Offset: 0x000FBB2D
		public TextMeshProUGUI TextInfo
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(3);
			}
		}

		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06007341 RID: 29505 RVA: 0x000FD93B File Offset: 0x000FBB3B
		public MonoBehaviourPool PoolConvertItem
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(4);
			}
		}

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06007342 RID: 29506 RVA: 0x000FD949 File Offset: 0x000FBB49
		public MonoBehaviourPool PoolBankroll
		{
			get
			{
				return this._linker.UnsafeGet<MonoBehaviourPool>(5);
			}
		}

		// Token: 0x06007343 RID: 29507 RVA: 0x000FD958 File Offset: 0x000FBB58
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.BtnConvert.AddClickListener(new UnityAction(this.OnConvertClicked));
			this.BtnGoToShop.AddClickListener(new UnityAction(this.OnGoToShopClicked));
		}

		// Token: 0x06007344 RID: 29508 RVA: 0x000FD9AA File Offset: 0x000FBBAA
		private void Start()
		{
			this.UpdateBankroll();
			this.UpdateConvertItems();
		}

		// Token: 0x06007345 RID: 29509 RVA: 0x000FD9B8 File Offset: 0x000FBBB8
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (MaterialConversionPopup.ViewData)initData;
		}

		// Token: 0x06007346 RID: 29510 RVA: 0x000FD9D0 File Offset: 0x000FBBD0
		private void UpdateConvertItems()
		{
			ItemInfo info = Locators.DataSystem.Get<ItemInfos>(null).Get(this._viewData.boxId);
			this.PoolConvertItem.Clear();
			foreach (ItemQuantity itemQuantity in this._viewData.toItems)
			{
				MaterialConversionPopup.ConvertItemView convertItemView = new MaterialConversionPopup.ConvertItemView(this.PoolConvertItem.Get<ComponentLinker>());
				ItemInfo itemInfo = itemQuantity.Item();
				convertItemView.ImgBox.sprite = info.GetSprite();
				convertItemView.TextBoxQuantity.text = itemQuantity.quantity.ToString();
				convertItemView.ImgItem.sprite = itemInfo.GetSprite();
				convertItemView.TextItemQuantity.text = itemQuantity.quantity.ToString();
				TooltipSource tooltipSource;
				if (convertItemView.ImgBox.TryGetComponent<TooltipSource>(out tooltipSource))
				{
					tooltipSource.staticText = this._viewData.boxId;
				}
				TooltipSource tooltipSource2;
				if (convertItemView.ImgItem.TryGetComponent<TooltipSource>(out tooltipSource2))
				{
					tooltipSource2.staticText = itemInfo.id;
				}
			}
		}

		// Token: 0x06007347 RID: 29511 RVA: 0x000FDAF0 File Offset: 0x000FBCF0
		private void UpdateBankroll()
		{
			List<string> list = new List<string>();
			list.Add(this._viewData.boxId);
			list.AddRange(from item in this._viewData.toItems
			select item.itemId);
			this.PoolBankroll.Clear();
			foreach (string itemId in list)
			{
				new BankrollView(this.PoolBankroll.Get<ComponentLinker>(), itemId);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.PoolBankroll.Root as RectTransform);
		}

		// Token: 0x06007348 RID: 29512 RVA: 0x000FDBB4 File Offset: 0x000FBDB4
		private void OnConvertClicked()
		{
			MaterialConversionPopup.<OnConvertClicked>d__19 <OnConvertClicked>d__;
			<OnConvertClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnConvertClicked>d__.<>4__this = this;
			<OnConvertClicked>d__.<>1__state = -1;
			<OnConvertClicked>d__.<>t__builder.Start<MaterialConversionPopup.<OnConvertClicked>d__19>(ref <OnConvertClicked>d__);
		}

		// Token: 0x06007349 RID: 29513 RVA: 0x000FDBEC File Offset: 0x000FBDEC
		private FluxAction[] BuildActions()
		{
			int maxOpenSelectionQuantity = HttpConstants.Current.common.maxOpenSelectionQuantity;
			List<List<ValueTuple<string, int>>> list5 = new List<List<ValueTuple<string, int>>>
			{
				new List<ValueTuple<string, int>>()
			};
			List<ItemQuantity> list2 = this._viewData.toItems.Clone();
			int i = 0;
			while (i < list2.Count)
			{
				List<List<ValueTuple<string, int>>> list3 = list5;
				List<ValueTuple<string, int>> list4 = list3[list3.Count - 1];
				ItemQuantity itemQuantity = list2[i];
				int num = maxOpenSelectionQuantity - list4.Sum(([TupleElementNames(new string[]
				{
					"itemId",
					"quantity"
				})] ValueTuple<string, int> item) => item.Item2);
				if (num > itemQuantity.quantity)
				{
					list4.Add(new ValueTuple<string, int>(itemQuantity.itemId, itemQuantity.quantity));
					i++;
				}
				else
				{
					list4.Add(new ValueTuple<string, int>(itemQuantity.itemId, num));
					itemQuantity.quantity -= num;
					list5.Add(new List<ValueTuple<string, int>>());
				}
			}
			return (from list in list5
			select FluxActions.ClaimSelectionPack(this._viewData.boxId, list)).ToArray<FluxAction>();
		}

		// Token: 0x0600734A RID: 29514 RVA: 0x000FDCF3 File Offset: 0x000FBEF3
		private void OnGoToShopClicked()
		{
			base.HideAndDestroy();
			Main.GoToFeaturePath(HttpConstants.Current.metamorph.openMaterialShopPath);
		}

		// Token: 0x0400306E RID: 12398
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400306F RID: 12399
		private MaterialConversionPopup.ViewData _viewData;

		// Token: 0x02000CE5 RID: 3301
		public class ViewData
		{
			// Token: 0x04003070 RID: 12400
			public string boxId;

			// Token: 0x04003071 RID: 12401
			public List<ItemQuantity> toItems = new List<ItemQuantity>();
		}

		// Token: 0x02000CE6 RID: 3302
		private class ConvertItemView
		{
			// Token: 0x1700139E RID: 5022
			// (get) Token: 0x0600734E RID: 29518 RVA: 0x000FDD35 File Offset: 0x000FBF35
			public Image ImgBox
			{
				get
				{
					return this._linker.UnsafeGet<Image>(0);
				}
			}

			// Token: 0x1700139F RID: 5023
			// (get) Token: 0x0600734F RID: 29519 RVA: 0x000FDD43 File Offset: 0x000FBF43
			public TextMeshProUGUI TextBoxQuantity
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x170013A0 RID: 5024
			// (get) Token: 0x06007350 RID: 29520 RVA: 0x000FDD51 File Offset: 0x000FBF51
			public Image ImgItem
			{
				get
				{
					return this._linker.UnsafeGet<Image>(2);
				}
			}

			// Token: 0x170013A1 RID: 5025
			// (get) Token: 0x06007351 RID: 29521 RVA: 0x000FDD5F File Offset: 0x000FBF5F
			public TextMeshProUGUI TextItemQuantity
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x06007352 RID: 29522 RVA: 0x000FDD6D File Offset: 0x000FBF6D
			public ConvertItemView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x04003072 RID: 12402
			private ComponentLinker _linker;
		}
	}
}
