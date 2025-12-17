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
	// Token: 0x02000C2F RID: 3119
	public class AxieTakeRunePopup : BaseUIView
	{
		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x06006F46 RID: 28486 RVA: 0x000EF654 File Offset: 0x000ED854
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x06006F47 RID: 28487 RVA: 0x000EF662 File Offset: 0x000ED862
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(1);
			}
		}

		// Token: 0x06006F48 RID: 28488 RVA: 0x000EF670 File Offset: 0x000ED870
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.ScrollView.FuncItemType = ((int _) => "cell");
			this.ScrollView.ActionItemCreate = new Action<ScrollViewItem>(this.OnItemCreated);
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this.ScrollView.DataSource = this._axieDataList;
		}

		// Token: 0x06006F49 RID: 28489 RVA: 0x000EF700 File Offset: 0x000ED900
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (AxieTakeRunePopup.ViewData)initData;
			this._axieDataList = (from config in GameServerAPI.AxieConfigs.Items
			where config.runes.Contains(this._viewData.runeInfo.Id)
			select GameServerAPI.AxiesData.Find(config.Id) into data
			where data != null
			select data).ToList<AxieData>();
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06006F4A RID: 28490 RVA: 0x000EF79C File Offset: 0x000ED99C
		private void OnItemCreated(ScrollViewItem viewItem)
		{
			new AxieTakeRunePopup.Record(viewItem.GetComponent<ComponentLinker>()).BtnTake.AddClickListener(delegate
			{
				this.OnTakeClicked(viewItem);
			});
		}

		// Token: 0x06006F4B RID: 28491 RVA: 0x000EF7E4 File Offset: 0x000ED9E4
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			AxieTakeRunePopup.Record record = new AxieTakeRunePopup.Record(viewItem.GetComponent<ComponentLinker>());
			AxieData axieData = this._axieDataList[viewItem.Index];
			record.Avatar.Setup(axieData);
			record.TextName.text = axieData.Name();
		}

		// Token: 0x06006F4C RID: 28492 RVA: 0x000EF82C File Offset: 0x000EDA2C
		private void OnTakeClicked(ScrollViewItem viewItem)
		{
			AxieTakeRunePopup.<OnTakeClicked>d__11 <OnTakeClicked>d__;
			<OnTakeClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnTakeClicked>d__.<>4__this = this;
			<OnTakeClicked>d__.viewItem = viewItem;
			<OnTakeClicked>d__.<>1__state = -1;
			<OnTakeClicked>d__.<>t__builder.Start<AxieTakeRunePopup.<OnTakeClicked>d__11>(ref <OnTakeClicked>d__);
		}

		// Token: 0x04002DEA RID: 11754
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002DEB RID: 11755
		private AxieTakeRunePopup.ViewData _viewData;

		// Token: 0x04002DEC RID: 11756
		private List<AxieData> _axieDataList;

		// Token: 0x02000C30 RID: 3120
		public class ViewData
		{
			// Token: 0x04002DED RID: 11757
			public AxieData takeToAxie;

			// Token: 0x04002DEE RID: 11758
			public RuneInfo runeInfo;

			// Token: 0x04002DEF RID: 11759
			public Action onTaken;
		}

		// Token: 0x02000C31 RID: 3121
		private class Record
		{
			// Token: 0x170012D0 RID: 4816
			// (get) Token: 0x06006F50 RID: 28496 RVA: 0x000EF888 File Offset: 0x000EDA88
			public AxieAvatarView Avatar
			{
				get
				{
					return this._linker.UnsafeGet<AxieAvatarView>(0);
				}
			}

			// Token: 0x170012D1 RID: 4817
			// (get) Token: 0x06006F51 RID: 28497 RVA: 0x000EF896 File Offset: 0x000EDA96
			public TextMeshProUGUI TextName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x170012D2 RID: 4818
			// (get) Token: 0x06006F52 RID: 28498 RVA: 0x000EF8A4 File Offset: 0x000EDAA4
			public Button BtnTake
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x06006F53 RID: 28499 RVA: 0x000EF8B2 File Offset: 0x000EDAB2
			public Record(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x04002DF0 RID: 11760
			private ComponentLinker _linker;
		}
	}
}
