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
	// Token: 0x02000B6F RID: 2927
	public class AxieTakeCharmPopup : BaseUIView
	{
		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x06006BA9 RID: 27561 RVA: 0x000E26CE File Offset: 0x000E08CE
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x06006BAA RID: 27562 RVA: 0x000E26DC File Offset: 0x000E08DC
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(1);
			}
		}

		// Token: 0x06006BAB RID: 27563 RVA: 0x000E26EC File Offset: 0x000E08EC
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.ScrollView.FuncItemType = ((int _) => "cell");
			this.ScrollView.ActionItemCreate = new Action<ScrollViewItem>(this.OnItemCreated);
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this.ScrollView.DataSource = this._records;
		}

		// Token: 0x06006BAC RID: 27564 RVA: 0x000E2779 File Offset: 0x000E0979
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (AxieTakeCharmPopup.ViewData)initData;
			this.UpdateData();
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06006BAD RID: 27565 RVA: 0x000E27A0 File Offset: 0x000E09A0
		private void UpdateData()
		{
			List<AxieData> list = (from config in GameServerAPI.AxieConfigs.Items
			where config.HasCharm(this._viewData.charmInfo.Id)
			select GameServerAPI.AxiesData.Find(config.Id)).ToList<AxieData>();
			Array values = Enum.GetValues(typeof(PartType));
			foreach (AxieData axieData in list)
			{
				AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(axieData.Id);
				foreach (object obj in values)
				{
					PartType partType = (PartType)obj;
					if (axieConfig.HasCharm(this._viewData.charmInfo.Id, partType))
					{
						this._records.Add(new AxieTakeCharmPopup.Record(axieData, partType));
					}
				}
			}
			this._records.Sort((AxieTakeCharmPopup.Record r1, AxieTakeCharmPopup.Record r2) => r1.axie.name.CompareTo(r2.axie.name));
		}

		// Token: 0x06006BAE RID: 27566 RVA: 0x000E28EC File Offset: 0x000E0AEC
		private void OnItemCreated(ScrollViewItem viewItem)
		{
			new AxieTakeCharmPopup.RecordView(viewItem.GetComponent<ComponentLinker>()).BtnTake.AddClickListener(delegate
			{
				this.OnTakeClicked(viewItem);
			});
		}

		// Token: 0x06006BAF RID: 27567 RVA: 0x000E2934 File Offset: 0x000E0B34
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			AxieTakeCharmPopup.RecordView recordView = new AxieTakeCharmPopup.RecordView(viewItem.GetComponent<ComponentLinker>());
			AxieTakeCharmPopup.Record record = this._records[viewItem.Index];
			recordView.Avatar.Setup(record.axie);
			recordView.TextName.text = record.axie.Name() + " (" + record.partType.LName() + ")";
		}

		// Token: 0x06006BB0 RID: 27568 RVA: 0x000E29A0 File Offset: 0x000E0BA0
		private void OnTakeClicked(ScrollViewItem viewItem)
		{
			AxieTakeCharmPopup.<OnTakeClicked>d__12 <OnTakeClicked>d__;
			<OnTakeClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnTakeClicked>d__.<>4__this = this;
			<OnTakeClicked>d__.viewItem = viewItem;
			<OnTakeClicked>d__.<>1__state = -1;
			<OnTakeClicked>d__.<>t__builder.Start<AxieTakeCharmPopup.<OnTakeClicked>d__12>(ref <OnTakeClicked>d__);
		}

		// Token: 0x04002B51 RID: 11089
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002B52 RID: 11090
		private AxieTakeCharmPopup.ViewData _viewData;

		// Token: 0x04002B53 RID: 11091
		private List<AxieTakeCharmPopup.Record> _records = new List<AxieTakeCharmPopup.Record>();

		// Token: 0x02000B70 RID: 2928
		public class ViewData
		{
			// Token: 0x04002B54 RID: 11092
			public AxieData takeToAxie;

			// Token: 0x04002B55 RID: 11093
			public PartType takeToPartType;

			// Token: 0x04002B56 RID: 11094
			public CharmInfo charmInfo;

			// Token: 0x04002B57 RID: 11095
			public Action onTaken;
		}

		// Token: 0x02000B71 RID: 2929
		private class Record
		{
			// Token: 0x06006BB4 RID: 27572 RVA: 0x000E2A0A File Offset: 0x000E0C0A
			public Record(AxieData axie, PartType partType)
			{
				this.axie = axie;
				this.partType = partType;
			}

			// Token: 0x04002B58 RID: 11096
			public AxieData axie;

			// Token: 0x04002B59 RID: 11097
			public PartType partType;
		}

		// Token: 0x02000B72 RID: 2930
		private class RecordView
		{
			// Token: 0x1700126F RID: 4719
			// (get) Token: 0x06006BB5 RID: 27573 RVA: 0x000E2A20 File Offset: 0x000E0C20
			public AxieAvatarView Avatar
			{
				get
				{
					return this._linker.UnsafeGet<AxieAvatarView>(0);
				}
			}

			// Token: 0x17001270 RID: 4720
			// (get) Token: 0x06006BB6 RID: 27574 RVA: 0x000E2A2E File Offset: 0x000E0C2E
			public TextMeshProUGUI TextName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x17001271 RID: 4721
			// (get) Token: 0x06006BB7 RID: 27575 RVA: 0x000E2A3C File Offset: 0x000E0C3C
			public Button BtnTake
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x06006BB8 RID: 27576 RVA: 0x000E2A4A File Offset: 0x000E0C4A
			public RecordView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x04002B5A RID: 11098
			private ComponentLinker _linker;
		}
	}
}
