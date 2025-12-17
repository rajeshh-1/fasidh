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
	// Token: 0x02000B76 RID: 2934
	public class AxieUnequipCharmPopup : BaseUIView
	{
		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x06006BC2 RID: 27586 RVA: 0x000E2C8A File Offset: 0x000E0E8A
		public Button BtnClose
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06006BC3 RID: 27587 RVA: 0x000E2C98 File Offset: 0x000E0E98
		public ScrollView ScrollView
		{
			get
			{
				return this._linker.UnsafeGet<ScrollView>(1);
			}
		}

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x06006BC4 RID: 27588 RVA: 0x000E2CA6 File Offset: 0x000E0EA6
		public Button BtnUnequipAll
		{
			get
			{
				return this._linker.UnsafeGet<Button>(2);
			}
		}

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06006BC5 RID: 27589 RVA: 0x000E2CB4 File Offset: 0x000E0EB4
		public TextMeshProUGUI TextTitle
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(3);
			}
		}

		// Token: 0x06006BC6 RID: 27590 RVA: 0x000E2CC4 File Offset: 0x000E0EC4
		private void Awake()
		{
			this.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.BtnUnequipAll.AddClickListener(new UnityAction(this.OnUnEquipAllClicked));
			this.ScrollView.FuncItemType = ((int _) => "cell");
			this.ScrollView.ActionItemCreate = new Action<ScrollViewItem>(this.OnItemCreated);
			this.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplayed);
			this.ScrollView.DataSource = this._records;
		}

		// Token: 0x06006BC7 RID: 27591 RVA: 0x000E2D68 File Offset: 0x000E0F68
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (AxieUnequipCharmPopup.ViewData)initData;
			this.TextTitle.text = I2L.unequip_item_from_equipped_axie.Replace("{name}", this._viewData.charmInfo.Item().LName());
			this.UpdateData();
			this.ScrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06006BC8 RID: 27592 RVA: 0x000E2DCC File Offset: 0x000E0FCC
		private void UpdateData()
		{
			List<AxieData> list = (from config in GameServerAPI.AxieConfigs.Items
			where config.HasCharm(this._viewData.charmInfo.Id)
			select GameServerAPI.AxiesData.Find(config.Id) into data
			where data != null
			select data).ToList<AxieData>();
			Array values = Enum.GetValues(typeof(PartType));
			foreach (AxieData axieData in list)
			{
				AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(axieData.Id);
				foreach (object obj in values)
				{
					PartType partType = (PartType)obj;
					if (axieConfig.HasCharm(this._viewData.charmInfo.Id, partType))
					{
						this._records.Add(new AxieUnequipCharmPopup.Record(axieData, partType));
					}
				}
			}
			this._records.Sort((AxieUnequipCharmPopup.Record r1, AxieUnequipCharmPopup.Record r2) => r1.axie.name.CompareTo(r2.axie.name));
		}

		// Token: 0x06006BC9 RID: 27593 RVA: 0x000E2F3C File Offset: 0x000E113C
		private void OnItemCreated(ScrollViewItem viewItem)
		{
			new AxieUnequipCharmPopup.RecordView(viewItem.GetComponent<ComponentLinker>()).BtnUnequip.AddClickListener(delegate
			{
				this.OnUnequipClicked(viewItem);
			});
		}

		// Token: 0x06006BCA RID: 27594 RVA: 0x000E2F84 File Offset: 0x000E1184
		private void OnItemDisplayed(ScrollViewItem viewItem)
		{
			AxieUnequipCharmPopup.RecordView recordView = new AxieUnequipCharmPopup.RecordView(viewItem.GetComponent<ComponentLinker>());
			AxieUnequipCharmPopup.Record record = this._records[viewItem.Index];
			recordView.Avatar.Setup(record.axie);
			recordView.TextName.text = record.axie.Name() + " (" + record.partType.LName() + ")";
		}

		// Token: 0x06006BCB RID: 27595 RVA: 0x000E2FF0 File Offset: 0x000E11F0
		private void OnUnEquipAllClicked()
		{
			AxieUnequipCharmPopup.<OnUnEquipAllClicked>d__16 <OnUnEquipAllClicked>d__;
			<OnUnEquipAllClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnUnEquipAllClicked>d__.<>4__this = this;
			<OnUnEquipAllClicked>d__.<>1__state = -1;
			<OnUnEquipAllClicked>d__.<>t__builder.Start<AxieUnequipCharmPopup.<OnUnEquipAllClicked>d__16>(ref <OnUnEquipAllClicked>d__);
		}

		// Token: 0x06006BCC RID: 27596 RVA: 0x000E3028 File Offset: 0x000E1228
		private void OnUnequipClicked(ScrollViewItem viewItem)
		{
			AxieUnequipCharmPopup.<OnUnequipClicked>d__17 <OnUnequipClicked>d__;
			<OnUnequipClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnUnequipClicked>d__.<>4__this = this;
			<OnUnequipClicked>d__.viewItem = viewItem;
			<OnUnequipClicked>d__.<>1__state = -1;
			<OnUnequipClicked>d__.<>t__builder.Start<AxieUnequipCharmPopup.<OnUnequipClicked>d__17>(ref <OnUnequipClicked>d__);
		}

		// Token: 0x04002B67 RID: 11111
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002B68 RID: 11112
		private AxieUnequipCharmPopup.ViewData _viewData;

		// Token: 0x04002B69 RID: 11113
		private List<AxieUnequipCharmPopup.Record> _records = new List<AxieUnequipCharmPopup.Record>();

		// Token: 0x02000B77 RID: 2935
		public class ViewData
		{
			// Token: 0x04002B6A RID: 11114
			public CharmInfo charmInfo;
		}

		// Token: 0x02000B78 RID: 2936
		private class Record
		{
			// Token: 0x06006BD0 RID: 27600 RVA: 0x000E3092 File Offset: 0x000E1292
			public Record(AxieData axie, PartType partType)
			{
				this.axie = axie;
				this.partType = partType;
			}

			// Token: 0x04002B6B RID: 11115
			public AxieData axie;

			// Token: 0x04002B6C RID: 11116
			public PartType partType;
		}

		// Token: 0x02000B79 RID: 2937
		private class RecordView
		{
			// Token: 0x17001276 RID: 4726
			// (get) Token: 0x06006BD1 RID: 27601 RVA: 0x000E30A8 File Offset: 0x000E12A8
			public AxieAvatarView Avatar
			{
				get
				{
					return this._linker.UnsafeGet<AxieAvatarView>(0);
				}
			}

			// Token: 0x17001277 RID: 4727
			// (get) Token: 0x06006BD2 RID: 27602 RVA: 0x000E30B6 File Offset: 0x000E12B6
			public TextMeshProUGUI TextName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x17001278 RID: 4728
			// (get) Token: 0x06006BD3 RID: 27603 RVA: 0x000E30C4 File Offset: 0x000E12C4
			public Button BtnUnequip
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x06006BD4 RID: 27604 RVA: 0x000E30D2 File Offset: 0x000E12D2
			public RecordView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x04002B6D RID: 11117
			private ComponentLinker _linker;
		}
	}
}
