using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D6C RID: 3436
	public class GauntletBuffPopup : BaseUIView
	{
		// Token: 0x06007687 RID: 30343 RVA: 0x00107A3C File Offset: 0x00105C3C
		public static void ShowPopup(string battleType = "")
		{
			UnitySingleton<UIManager>.instance.Show("PvP/GauntletBuffPopup", LayerType.Popup, ViewTransitionType.Active, null, battleType, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007688 RID: 30344 RVA: 0x00107A6C File Offset: 0x00105C6C
		private void Awake()
		{
			this._view.BtnClose.onClick.AddListener(delegate
			{
				this.Hide();
			});
			this._view.ScrollView.FuncItemType = ((int _) => "item");
			this._view.ScrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
			this._view.ScrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
		}

		// Token: 0x06007689 RID: 30345 RVA: 0x00107B04 File Offset: 0x00105D04
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			string text = initData as string;
			if (text != null)
			{
				this._battleType = text;
			}
			this._model.Init(this._battleType);
			this._view.ScrollView.DataSource = this._model.BuffInfos;
			this._view.ScrollView.Rebuild(RebuildType.All);
			this.UpdateDetail();
		}

		// Token: 0x0600768A RID: 30346 RVA: 0x00107B6C File Offset: 0x00105D6C
		private void OnItemDisplay(ScrollViewItem viewItem)
		{
			StatusInfo statusInfo = this._model.BuffInfos[viewItem.Index];
			ComponentLinker component = viewItem.GetComponent<ComponentLinker>();
			Button button = component.Get<Button>("Button");
			Image image = component.Get<Image>("Image");
			component.Get<TooltipSource>("Tooltip").staticText = statusInfo.id;
			button.interactable = (viewItem.Index != this._model.SelectedIndex);
			image.LoadSpriteAsync(statusInfo.image, null);
		}

		// Token: 0x0600768B RID: 30347 RVA: 0x00107BEC File Offset: 0x00105DEC
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			this._model.SelectedIndex = viewItem.Index;
			this._view.ScrollView.ReloadActiveItems();
			this.UpdateDetail();
		}

		// Token: 0x0600768C RID: 30348 RVA: 0x00107C18 File Offset: 0x00105E18
		private void UpdateDetail()
		{
			if (this._model.SelectedIndex >= 0 && this._model.SelectedIndex < this._model.BuffInfos.Count)
			{
				StatusInfo statusInfo = this._model.BuffInfos[this._model.SelectedIndex];
				this._view.ImgBuffDetail.LoadSpriteAsync(statusInfo.image, null);
				this._view.TextBuffDetailName.text = statusInfo.LName();
				this._view.TextBuffDetailDesc.text = statusInfo.LDesc().Replace("ffdd00", "BA4300");
			}
		}

		// Token: 0x040031DF RID: 12767
		[SerializeField]
		private GauntletBuffPopup.View _view;

		// Token: 0x040031E0 RID: 12768
		[SerializeField]
		private GauntletBuffPopup.Model _model;

		// Token: 0x040031E1 RID: 12769
		private string _battleType = "";

		// Token: 0x02000D6D RID: 3437
		[Serializable]
		private class View
		{
			// Token: 0x1700149C RID: 5276
			// (get) Token: 0x0600768F RID: 30351 RVA: 0x00107CD4 File Offset: 0x00105ED4
			public ScrollView ScrollView
			{
				get
				{
					return this._linker.UnsafeGet<ScrollView>(0);
				}
			}

			// Token: 0x1700149D RID: 5277
			// (get) Token: 0x06007690 RID: 30352 RVA: 0x00107CE2 File Offset: 0x00105EE2
			public Button BtnClose
			{
				get
				{
					return this._linker.UnsafeGet<Button>(1);
				}
			}

			// Token: 0x1700149E RID: 5278
			// (get) Token: 0x06007691 RID: 30353 RVA: 0x00107CF0 File Offset: 0x00105EF0
			public Image ImgBuffDetail
			{
				get
				{
					return this._linker.UnsafeGet<Image>(2);
				}
			}

			// Token: 0x1700149F RID: 5279
			// (get) Token: 0x06007692 RID: 30354 RVA: 0x00107CFE File Offset: 0x00105EFE
			public TextMeshProUGUI TextBuffDetailName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x170014A0 RID: 5280
			// (get) Token: 0x06007693 RID: 30355 RVA: 0x00107D0C File Offset: 0x00105F0C
			public TextMeshProUGUI TextBuffDetailDesc
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(4);
				}
			}

			// Token: 0x040031E2 RID: 12770
			[SerializeField]
			private ComponentLinker _linker;
		}

		// Token: 0x02000D6E RID: 3438
		[Serializable]
		private class Model
		{
			// Token: 0x170014A1 RID: 5281
			// (get) Token: 0x06007695 RID: 30357 RVA: 0x00107D1A File Offset: 0x00105F1A
			// (set) Token: 0x06007696 RID: 30358 RVA: 0x00107D22 File Offset: 0x00105F22
			public List<StatusInfo> BuffInfos { get; private set; }

			// Token: 0x06007697 RID: 30359 RVA: 0x00107D2C File Offset: 0x00105F2C
			public void Init(string battleType = "")
			{
				if (this._battleType == battleType && this.BuffInfos != null)
				{
					return;
				}
				this._battleType = battleType;
				this.BuffInfos = new List<StatusInfo>();
				List<string> list = new List<string>();
				GauntletConfigInfo gauntletConfigInfo;
				if (this._battleType == "gauntlet" && this.GetGauntletConfig(out gauntletConfigInfo))
				{
					list.AddRange(gauntletConfigInfo.buffPools);
				}
				DataSystem instance = Locator<DataSystem>.Instance;
				foreach (GauntletBuffInfo gauntletBuffInfo in instance.Get<GauntletBuffInfos>(null))
				{
					if (true & (battleType.IsNotOk() || gauntletBuffInfo.gameModes.Contains(battleType)) & gauntletBuffInfo.showWiki & (battleType != "gauntlet" || this.HasInPool(gauntletBuffInfo.pools, list)))
					{
						StatusInfo item = instance.Get<StatusInfos>(null).Get(gauntletBuffInfo.code);
						this.BuffInfos.Add(item);
					}
				}
			}

			// Token: 0x06007698 RID: 30360 RVA: 0x00107E38 File Offset: 0x00106038
			private bool GetGauntletConfig(out GauntletConfigInfo config)
			{
				GauntletConfigInfos source = Locators.DataSystem.Get<GauntletConfigInfos>(null);
				long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
				config2 = source.FirstOrDefault((GauntletConfigInfo config) => config.startTime <= currentTime && currentTime <= config.endTime);
				return config2 != null;
			}

			// Token: 0x06007699 RID: 30361 RVA: 0x00107E83 File Offset: 0x00106083
			private bool HasInPool(List<string> buffPools, List<string> configPools)
			{
				return buffPools == null || buffPools.Count == 0 || buffPools.Intersect(configPools).Any<string>();
			}

			// Token: 0x040031E4 RID: 12772
			[NonSerialized]
			public int SelectedIndex;

			// Token: 0x040031E5 RID: 12773
			private string _battleType = "";
		}
	}
}
