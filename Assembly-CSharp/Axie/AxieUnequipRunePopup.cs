using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C35 RID: 3125
	public class AxieUnequipRunePopup : BaseUIView
	{
		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x06006F5D RID: 28509 RVA: 0x000EFAAA File Offset: 0x000EDCAA
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x06006F5E RID: 28510 RVA: 0x000EFAB8 File Offset: 0x000EDCB8
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(1);
			}
		}

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x06006F5F RID: 28511 RVA: 0x000EFAC6 File Offset: 0x000EDCC6
		public Button BtnUnequipAll
		{
			get
			{
				return this._linker.UnsafeGet<Button>(2);
			}
		}

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x06006F60 RID: 28512 RVA: 0x000EFAD4 File Offset: 0x000EDCD4
		public TextMeshProUGUI TextTitle
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(3);
			}
		}

		// Token: 0x06006F61 RID: 28513 RVA: 0x000EFAE4 File Offset: 0x000EDCE4
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.BtnUnequipAll.AddClickListener(new UnityAction(this.OnUnEquipAllClicked));
			this.ScrollView.FuncItemType = ((int _) => "cell");
			this.ScrollView.ActionItemCreate = new Action<ScrollViewItem>(this.OnItemCreated);
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this.ScrollView.DataSource = this._axieDataList;
		}

		// Token: 0x06006F62 RID: 28514 RVA: 0x000EFB88 File Offset: 0x000EDD88
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (AxieUnequipRunePopup.ViewData)initData;
			this.TextTitle.text = I2L.unequip_item_from_equipped_axie.Replace("{name}", this._viewData.runeInfo.Item().LName());
			this._axieDataList = (from config in GameServerAPI.AxieConfigs.Items
			where config.runes.Contains(this._viewData.runeInfo.Id)
			select GameServerAPI.AxiesData.Find(config.Id) into data
			where data != null
			select data).ToList<AxieData>();
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06006F63 RID: 28515 RVA: 0x000EFC54 File Offset: 0x000EDE54
		private void OnItemCreated(ScrollViewItem viewItem)
		{
			new AxieUnequipRunePopup.Record(viewItem.GetComponent<ComponentLinker>()).BtnUnequip.AddClickListener(delegate
			{
				this.OnUnequipClicked(viewItem);
			});
		}

		// Token: 0x06006F64 RID: 28516 RVA: 0x000EFC9C File Offset: 0x000EDE9C
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			AxieUnequipRunePopup.Record record = new AxieUnequipRunePopup.Record(viewItem.GetComponent<ComponentLinker>());
			AxieData axieData = this._axieDataList[viewItem.Index];
			record.Avatar.Setup(axieData);
			record.TextName.text = axieData.Name();
		}

		// Token: 0x06006F65 RID: 28517 RVA: 0x000EFCE4 File Offset: 0x000EDEE4
		private void OnUnEquipAllClicked()
		{
			AxieUnequipRunePopup.<OnUnEquipAllClicked>d__15 <OnUnEquipAllClicked>d__;
			<OnUnEquipAllClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnUnEquipAllClicked>d__.<>4__this = this;
			<OnUnEquipAllClicked>d__.<>1__state = -1;
			<OnUnEquipAllClicked>d__.<>t__builder.Start<AxieUnequipRunePopup.<OnUnEquipAllClicked>d__15>(ref <OnUnEquipAllClicked>d__);
		}

		// Token: 0x06006F66 RID: 28518 RVA: 0x000EFD1C File Offset: 0x000EDF1C
		private void OnUnequipClicked(ScrollViewItem viewItem)
		{
			AxieUnequipRunePopup.<OnUnequipClicked>d__16 <OnUnequipClicked>d__;
			<OnUnequipClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnUnequipClicked>d__.<>4__this = this;
			<OnUnequipClicked>d__.viewItem = viewItem;
			<OnUnequipClicked>d__.<>1__state = -1;
			<OnUnequipClicked>d__.<>t__builder.Start<AxieUnequipRunePopup.<OnUnequipClicked>d__16>(ref <OnUnequipClicked>d__);
		}

		// Token: 0x04002DFD RID: 11773
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002DFE RID: 11774
		private AxieUnequipRunePopup.ViewData _viewData;

		// Token: 0x04002DFF RID: 11775
		private List<AxieData> _axieDataList;

		// Token: 0x02000C36 RID: 3126
		public class ViewData
		{
			// Token: 0x04002E00 RID: 11776
			public RuneInfo runeInfo;
		}

		// Token: 0x02000C37 RID: 3127
		private class Record
		{
			// Token: 0x170012D7 RID: 4823
			// (get) Token: 0x06006F6A RID: 28522 RVA: 0x000EFD78 File Offset: 0x000EDF78
			public AxieAvatarView Avatar
			{
				get
				{
					return this._linker.UnsafeGet<AxieAvatarView>(0);
				}
			}

			// Token: 0x170012D8 RID: 4824
			// (get) Token: 0x06006F6B RID: 28523 RVA: 0x000EFD86 File Offset: 0x000EDF86
			public TextMeshProUGUI TextName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x170012D9 RID: 4825
			// (get) Token: 0x06006F6C RID: 28524 RVA: 0x000EFD94 File Offset: 0x000EDF94
			public Button BtnUnequip
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x06006F6D RID: 28525 RVA: 0x000EFDA2 File Offset: 0x000EDFA2
			public Record(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x04002E01 RID: 11777
			private ComponentLinker _linker;
		}
	}
}
