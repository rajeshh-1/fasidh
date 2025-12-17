using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D7B RID: 3451
	public class GauntletView : BaseUIView
	{
		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x060076DC RID: 30428 RVA: 0x001087C4 File Offset: 0x001069C4
		// (set) Token: 0x060076DD RID: 30429 RVA: 0x001087CC File Offset: 0x001069CC
		private int BuffSelectedIndex { get; set; }

		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x060076DE RID: 30430 RVA: 0x001087D5 File Offset: 0x001069D5
		private List<StatusInfo> BuffInfos { get; } = new List<StatusInfo>();

		// Token: 0x060076DF RID: 30431 RVA: 0x001087E0 File Offset: 0x001069E0
		private void Awake()
		{
			this.View.BtnClose.onClick.AddListener(delegate
			{
				this.Hide();
			});
			this.View.BtnInfo.onClick.AddListener(new UnityAction(this.OnInfoClicked));
			this.View.BtnBuyTicket.onClick.AddListener(new UnityAction(this.OnBuyTicketClicked));
			this.View.BtnPlay.onClick.AddListener(new UnityAction(this.OnPlayClicked));
			this.View.BtnLoadouts.gameObject.SetActive(false);
			this._poolNodeView = new MonoPool<GauntletNodeView>(() => UnityEngine.Object.Instantiate<GauntletNodeView>(this.View.PrefabNode, this.View.TfProgress));
			this._poolNodeSpace = new MonoPool<LayoutElement>(() => UnityEngine.Object.Instantiate<LayoutElement>(this.View.PrefabNodeSpace, this.View.TfProgress));
			this.View.PrefabNode.gameObject.SetActive(false);
			this.View.PrefabNodeSpace.gameObject.SetActive(false);
			AssetDB instance = Locator<AssetDB>.Instance;
			Gauntlet gauntlet = HttpConstants.Current.gauntlet;
			if (gauntlet.bgPrefab)
			{
				this.View.ImgBG.enabled = false;
				UnityEngine.Object.Instantiate<GameObject>(instance.Get<GameObject>(gauntlet.bgAddress), this.View.ImgBG.transform, false);
				return;
			}
			this.View.ImgBG.sprite = instance.Get<Sprite>(gauntlet.bgAddress);
		}

		// Token: 0x060076E0 RID: 30432 RVA: 0x0010894C File Offset: 0x00106B4C
		protected override void OnBeforeShow(object initData)
		{
			GauntletView.<OnBeforeShow>d__21 <OnBeforeShow>d__;
			<OnBeforeShow>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnBeforeShow>d__.<>4__this = this;
			<OnBeforeShow>d__.initData = initData;
			<OnBeforeShow>d__.<>1__state = -1;
			<OnBeforeShow>d__.<>t__builder.Start<GauntletView.<OnBeforeShow>d__21>(ref <OnBeforeShow>d__);
		}

		// Token: 0x060076E1 RID: 30433 RVA: 0x0010898C File Offset: 0x00106B8C
		private void HideAllUI()
		{
			this.View.TfProgress.gameObject.SetActive(false);
			this.View.TfPlay.gameObject.SetActive(false);
			this.View.TfBuyTicket.gameObject.SetActive(false);
			this.View.TextRunCount.gameObject.SetActive(false);
			this.View.TxtBattleCount.SafeActive(false);
		}

		// Token: 0x060076E2 RID: 30434 RVA: 0x00108A04 File Offset: 0x00106C04
		private void CheckAndShowSessionEnd()
		{
			string lastGauntletSessionId = ClientData.CommonData.lastGauntletSessionId;
			if (lastGauntletSessionId.IsOk())
			{
				PlayerStats.GauntletData gauntletData = this._model.GauntletData;
				if (!(((gauntletData != null) ? gauntletData.sessionId : null) == lastGauntletSessionId))
				{
					ClientData.CommonData.lastGauntletSessionId = string.Empty;
					ClientData.Save(null);
					UnitySingleton<UIManager>.instance.Show("PVP/GauntletSessionEndedPopup", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
					return;
				}
			}
		}

		// Token: 0x060076E3 RID: 30435 RVA: 0x00108A7C File Offset: 0x00106C7C
		private void InitTabTitle()
		{
			Color colorOn = new Color(1f, 1f, 1f, 1f);
			Color colorOff = new Color(0.5f, 0.5f, 0.5f, 1f);
			float alphaOn = 0.9f;
			float alphaOff = 0.6f;
			GauntletView.TitleView titleProgress = GauntletView.TitleView.Bind(this.View.LinkerProgress);
			GauntletView.TitleView titleBuffs = GauntletView.TitleView.Bind(this.View.LinkerBuffs);
			titleProgress.Button.SetClickListener(delegate
			{
				base.<InitTabTitle>g__SetSelected|2(titleProgress, true);
				base.<InitTabTitle>g__SetSelected|2(titleBuffs, false);
				this.View.ProgressContent.SafeActive(true);
				this.View.BuffContent.SafeActive(false);
			});
			titleBuffs.Button.SetClickListener(delegate
			{
				base.<InitTabTitle>g__SetSelected|2(titleProgress, false);
				base.<InitTabTitle>g__SetSelected|2(titleBuffs, true);
				this.View.ProgressContent.SafeActive(false);
				this.View.BuffContent.SafeActive(true);
				this.OnBuffClicked();
			});
		}

		// Token: 0x060076E4 RID: 30436 RVA: 0x00108B50 File Offset: 0x00106D50
		private void InitLosingNodes()
		{
			PlayerStats.GauntletData gauntletData = this._model.GauntletData;
			GauntletConfigInfo gauntletConfig = this._model.GauntletConfig;
			List<int> list = new List<int>();
			if (gauntletData != null)
			{
				float num = (float)gauntletData.totalLose * gauntletConfig.losePointPerLoseMatch + (float)gauntletData.totalDraw * gauntletConfig.losePointPerDrawMatch;
				int num2 = Mathf.FloorToInt(num);
				float num3 = num - (float)num2;
				for (int i = 0; i < num2; i++)
				{
					list.Add(1);
				}
				if (num3 > 0f)
				{
					list.Add(0);
				}
			}
			for (int j = list.Count; j < 2; j++)
			{
				list.Add(-1);
			}
			Utils.ShowCachedViews<int, Image>(this.View.LosingNode, list, this._losingNodeViews, delegate(Image view, int val)
			{
				GauntletView.NodeType type = GauntletView.NodeType.LoseNone;
				if (val == 1)
				{
					type = GauntletView.NodeType.Lose;
				}
				if (val == 0)
				{
					type = GauntletView.NodeType.Draw;
				}
				view.SafeSprite(this.GetNodeSprite(type));
			});
		}

		// Token: 0x060076E5 RID: 30437 RVA: 0x00108C10 File Offset: 0x00106E10
		private void InitBuffs()
		{
			List<string> list = new List<string>();
			GauntletConfigInfo gauntletConfigInfo;
			if (GauntletView.<InitBuffs>g__GetGauntletConfig|26_0(out gauntletConfigInfo))
			{
				list.AddRange(gauntletConfigInfo.buffPools);
			}
			DataSystem instance = Locator<DataSystem>.Instance;
			DataList<GauntletBuffInfo> dataList = instance.Get<GauntletBuffInfos>(null);
			string text = "gauntlet";
			this.BuffInfos.Clear();
			foreach (GauntletBuffInfo gauntletBuffInfo in dataList)
			{
				if (true & (text.IsNotOk() || gauntletBuffInfo.gameModes.Contains(text)) & gauntletBuffInfo.showWiki & (text != "gauntlet" || GauntletView.<InitBuffs>g__HasInPool|26_1(gauntletBuffInfo.pools, list)))
				{
					StatusInfo item = instance.Get<StatusInfos>(null).Get(gauntletBuffInfo.code);
					this.BuffInfos.Add(item);
				}
			}
		}

		// Token: 0x060076E6 RID: 30438 RVA: 0x00108CF4 File Offset: 0x00106EF4
		private void InitScrollViewBuffs()
		{
			this.View.ScrollViewBuff.FuncItemType = ((int _) => "item");
			this.View.ScrollViewBuff.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
			this.View.ScrollViewBuff.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
			this.View.ScrollViewBuff.DataSource = this.BuffInfos;
			this.View.ScrollViewBuff.Rebuild(RebuildType.All);
			this.UpdateBuffDetail();
		}

		// Token: 0x060076E7 RID: 30439 RVA: 0x00108D95 File Offset: 0x00106F95
		private void UpdateTeam()
		{
			this.View.TeamView.Init(null, 1.25f, true, true);
		}

		// Token: 0x060076E8 RID: 30440 RVA: 0x00108DB0 File Offset: 0x00106FB0
		private void CheckPlayable()
		{
			bool flag = TimestampUtils.InPeriod(this._model.GauntletConfig.startTime, this._model.GauntletConfig.endTime);
			bool flag2 = GameServerAPI.PlayerStats.stamina.remaining >= this._model.GauntletConfig.entryStaminaCost;
			this.View.BtnPlay.interactable = flag;
			this.View.BtnBuyTicket.interactable = (flag && flag2);
			this.View.IncomingNotice.SafeActive(!flag);
			this.View.BottomButtons.SafeActive(flag);
			this.View.TxtTime.transform.parent.SafeActive(flag);
			this.View.TeamView.SafeActive(flag);
			if (!flag)
			{
				long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
				long seconds = this._model.GauntletConfig.startTime - num;
				this.View.TxtIncoming.SafeText(I2L.SafeGet("gauntlet_incoming_text", "", null).Replace("{time}", seconds.GetDayHourFormat(false)));
			}
		}

		// Token: 0x060076E9 RID: 30441 RVA: 0x00108ED4 File Offset: 0x001070D4
		private void UpdatePlayButtons()
		{
			PlayerStats.GauntletData gauntletData = this._model.GauntletData;
			this.View.TfPlay.gameObject.SetActive(gauntletData != null);
			this.View.TfBuyTicket.gameObject.SetActive(gauntletData == null);
			if (gauntletData == null)
			{
				ItemInfo itemInfo;
				Locator<DataSystem>.Instance.Get<ItemInfos>(null).TryGet(this._model.GauntletConfig.currency, out itemInfo);
				if (itemInfo != null)
				{
					this.View.ImgTicketPrice.LoadSpriteAsync(itemInfo.image, null);
				}
				PlayerStats.Stamina stamina = GameServerAPI.PlayerStats.stamina;
				string text = Utils.FormatQuantity(this._model.GauntletConfig.entryStaminaCost, stamina.remaining >= this._model.GauntletConfig.entryStaminaCost);
				this.View.ImgTicketPrice.gameObject.SetActive(itemInfo != null);
				this.View.TextTicketPrice.text = this._model.GauntletConfig.entryFeeQuantity.ToString();
				this.View.TxtEntry.text = I2L.SafeGet("gauntlet_button_entry", "", null).Replace("{number}", text ?? "");
			}
		}

		// Token: 0x060076EA RID: 30442 RVA: 0x00109010 File Offset: 0x00107210
		private void UpdateProgress()
		{
			this.View.TfProgress.gameObject.SetActive(true);
			this._poolNodeView.ReleaseActiveItems();
			this._poolNodeSpace.ReleaseActiveItems();
			int winPoint = this._model.GauntletConfig.winPoint;
			for (int i = 1; i <= winPoint; i++)
			{
				GauntletNodeView gauntletNodeView = this._poolNodeView.Get();
				gauntletNodeView.transform.SetAsLastSibling();
				GauntletView.NodeType nodeType = this._model.GetNodeType(i);
				Sprite nodeSprite = this.GetNodeSprite(nodeType);
				gauntletNodeView.SetNodeSprite(nodeSprite);
				gauntletNodeView.SetReward(this._model.GetRewards(i));
				gauntletNodeView.RewardBG.SafeSprite((nodeType == GauntletView.NodeType.Win) ? this._rewardBGClaimed : this._rewardBG);
				gauntletNodeView.RewardPointer.SafeSprite((nodeType == GauntletView.NodeType.Win) ? this._rewardPointerClaimed : this._rewardPointer);
				if (i != winPoint)
				{
					this._poolNodeSpace.Get().transform.SetAsLastSibling();
				}
			}
		}

		// Token: 0x060076EB RID: 30443 RVA: 0x00109104 File Offset: 0x00107304
		private void UpdateGauntletTime()
		{
			long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			if (this._model.GauntletConfig.startTime <= num)
			{
				long seconds = this._model.GauntletConfig.endTime - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
				this.View.TxtTime.text = I2L.SafeGet("gauntlet_time_end", null, null).Replace("{time}", seconds.GetDayHourFormat(false));
				return;
			}
			long seconds2 = this._model.GauntletConfig.startTime - num;
			this.View.TxtTime.text = I2L.SafeGet("gauntlet_time_start", null, null).Replace("{time}", seconds2.GetDayHourFormat(false));
		}

		// Token: 0x060076EC RID: 30444 RVA: 0x001091C0 File Offset: 0x001073C0
		private void UpdateSession()
		{
			PlayerStats.GauntletData gauntletData = this._model.GauntletData;
			this.View.TextRunCount.gameObject.SetActive(gauntletData != null);
			this.View.TxtBattleCount.SafeActive(gauntletData != null);
			if (gauntletData == null)
			{
				return;
			}
			int num;
			ClientData.CommonData.gauntletSessionCount.TryGetValue(this._model.GauntletConfig.id, out num);
			this.View.TextRunCount.text = I2L.SafeGet("gauntlet_session", null, null).Replace("{num}", num.ToString());
			this.View.TxtBattleCount.text = I2L.SafeGet("gauntlet_battle_count", "", null).Replace("{num}", this._model.GauntletData.totalBattle.ToString());
		}

		// Token: 0x060076ED RID: 30445 RVA: 0x00109298 File Offset: 0x00107498
		private void UpdateBuffRedDot()
		{
			this.View.ImgBuffNoti.gameObject.SetActive(!ClientData.CommonData.hasViewedGauntletBuff);
		}

		// Token: 0x060076EE RID: 30446 RVA: 0x001092BC File Offset: 0x001074BC
		private void UpdateBankroll()
		{
			GauntletView.<UpdateBankroll>d__35 <UpdateBankroll>d__;
			<UpdateBankroll>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<UpdateBankroll>d__.<>4__this = this;
			<UpdateBankroll>d__.<>1__state = -1;
			<UpdateBankroll>d__.<>t__builder.Start<GauntletView.<UpdateBankroll>d__35>(ref <UpdateBankroll>d__);
		}

		// Token: 0x060076EF RID: 30447 RVA: 0x001092F4 File Offset: 0x001074F4
		private void AddStaminaBankRoll()
		{
			PlayerStats.Stamina stamina = GameServerAPI.PlayerStats.stamina;
			BankrollView bankrollView = new BankrollView(this.View.PoolBankroll.Get<ComponentLinker>(), "");
			bankrollView.Image.LoadSpriteAsync("icons/icon_stamina", null);
			bankrollView.Text.text = string.Format("{0}/{1}", stamina.remaining, stamina.total);
			bankrollView.Tooltip.staticText = string.Empty;
		}

		// Token: 0x060076F0 RID: 30448 RVA: 0x00109374 File Offset: 0x00107574
		private Sprite GetNodeSprite(GauntletView.NodeType type)
		{
			GauntletView.NodeSprite nodeSprite = this._nodeSprites.Find((GauntletView.NodeSprite config) => config.type == type);
			if (nodeSprite == null)
			{
				return null;
			}
			return nodeSprite.sprite;
		}

		// Token: 0x060076F1 RID: 30449 RVA: 0x001093B0 File Offset: 0x001075B0
		private void OnBuffClicked()
		{
			if (!ClientData.CommonData.hasViewedGauntletBuff)
			{
				ClientData.CommonData.hasViewedGauntletBuff = true;
				ClientData.Save(null);
				this.UpdateBuffRedDot();
			}
		}

		// Token: 0x060076F2 RID: 30450 RVA: 0x001093D8 File Offset: 0x001075D8
		private void OnBuyTicketClicked()
		{
			UnitySingleton<UIManager>.instance.Show("PVP/BuyGauntletTicketPopup", LayerType.Popup, ViewTransitionType.Active, null, new BuyGauntletTicketPopup.ViewData
			{
				textTitle = "gauntlet_popup_buy_ticket_title",
				gauntletConfig = this._model.GauntletConfig,
				onConfirm = new Action(this.BuyTicket)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060076F3 RID: 30451 RVA: 0x00109438 File Offset: 0x00107638
		private void BuyTicket()
		{
			GauntletView.<BuyTicket>d__40 <BuyTicket>d__;
			<BuyTicket>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<BuyTicket>d__.<>4__this = this;
			<BuyTicket>d__.<>1__state = -1;
			<BuyTicket>d__.<>t__builder.Start<GauntletView.<BuyTicket>d__40>(ref <BuyTicket>d__);
		}

		// Token: 0x060076F4 RID: 30452 RVA: 0x0010946F File Offset: 0x0010766F
		private void OnPlayClicked()
		{
			GameMode gauntletGameMode = this._model.GauntletGameMode;
			MatchMaker.QueueMode(gauntletGameMode, 12, null);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal(gauntletGameMode.analyticEvent, "lobby_arena"));
		}

		// Token: 0x060076F5 RID: 30453 RVA: 0x0010949C File Offset: 0x0010769C
		private void OnInfoClicked()
		{
			GauntletConfigInfo gauntletConfig = this._model.GauntletConfig;
			string newValue = (gauntletConfig.losePointPerDrawMatch == 0.5f) ? "<sprite name=\"gauntlet#node_draw\">" : "<sprite name=\"gauntlet#node_lose\">";
			string content = I2L.SafeGet("gauntlet_info_desc", null, null).Replace("{stamina}", gauntletConfig.consumeStaminaPerMatch.ToString()).Replace("{choose_time}", this._model.BuffInfo.chooseBuffTime.ToString()).Replace("{num_lose}", this._model.GauntletConfig.losePoint.ToString()).Replace("{lose_point}", "<sprite name=\"gauntlet#node_lose\">").Replace("{draw_point}", newValue);
			UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Gauntlet", LayerType.Popup, ViewTransitionType.Active, null, new GauntletGuidePopup.ViewData
			{
				content = content
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060076F6 RID: 30454 RVA: 0x00109574 File Offset: 0x00107774
		private void OnItemDisplay(ScrollViewItem viewItem)
		{
			StatusInfo statusInfo = this.BuffInfos[viewItem.Index];
			ComponentLinker component = viewItem.GetComponent<ComponentLinker>();
			Button button = component.Get<Button>("Button");
			Image image = component.Get<Image>("Image");
			component.Get<TooltipSource>("Tooltip").staticText = statusInfo.id;
			button.interactable = (viewItem.Index != this.BuffSelectedIndex);
			image.LoadSpriteAsync(statusInfo.image, null);
		}

		// Token: 0x060076F7 RID: 30455 RVA: 0x001095EA File Offset: 0x001077EA
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			this.BuffSelectedIndex = viewItem.Index;
			this.View.ScrollViewBuff.ReloadActiveItems();
			this.UpdateBuffDetail();
		}

		// Token: 0x060076F8 RID: 30456 RVA: 0x00109610 File Offset: 0x00107810
		private void UpdateBuffDetail()
		{
			if (this.BuffSelectedIndex >= 0 && this.BuffSelectedIndex < this.BuffInfos.Count)
			{
				StatusInfo statusInfo = this.BuffInfos[this.BuffSelectedIndex];
				this.View.ImgBuffDetail.LoadSpriteAsync(statusInfo.image, null);
				this.View.TextBuffDetailName.text = statusInfo.LName();
				this.View.TextBuffDetailDesc.text = statusInfo.LDesc().Replace("ffdd00", "BA4300");
			}
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x060076F9 RID: 30457 RVA: 0x0010969D File Offset: 0x0010789D
		public GauntletView.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new GauntletView.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x06007700 RID: 30464 RVA: 0x00109740 File Offset: 0x00107940
		[CompilerGenerated]
		internal static bool <InitBuffs>g__GetGauntletConfig|26_0(out GauntletConfigInfo config)
		{
			GauntletConfigInfos source = Locators.DataSystem.Get<GauntletConfigInfos>(null);
			config2 = source.FirstOrDefault((GauntletConfigInfo config) => TimestampUtils.InPeriod((config.preopenTime > 0L) ? config.preopenTime : config.startTime, config.endTime));
			return config2 != null;
		}

		// Token: 0x06007701 RID: 30465 RVA: 0x00109785 File Offset: 0x00107985
		[CompilerGenerated]
		internal static bool <InitBuffs>g__HasInPool|26_1(List<string> buffPools, List<string> configPools)
		{
			return buffPools == null || buffPools.Count == 0 || buffPools.Intersect(configPools).Any<string>();
		}

		// Token: 0x040031F7 RID: 12791
		public static bool NeedToRefetchRerollItemQuantity;

		// Token: 0x040031F8 RID: 12792
		public const string kSpriteNodeDraw = "<sprite name=\"gauntlet#node_draw\">";

		// Token: 0x040031F9 RID: 12793
		public const string kSpriteNodeLose = "<sprite name=\"gauntlet#node_lose\">";

		// Token: 0x040031FA RID: 12794
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x040031FB RID: 12795
		[SerializeField]
		private GauntletView.Model _model;

		// Token: 0x040031FC RID: 12796
		[SerializeField]
		private List<GauntletView.NodeSprite> _nodeSprites;

		// Token: 0x040031FD RID: 12797
		[SerializeField]
		private Sprite _rewardBG;

		// Token: 0x040031FE RID: 12798
		[SerializeField]
		private Sprite _rewardPointer;

		// Token: 0x040031FF RID: 12799
		[SerializeField]
		private Sprite _rewardBGClaimed;

		// Token: 0x04003200 RID: 12800
		[SerializeField]
		private Sprite _rewardPointerClaimed;

		// Token: 0x04003201 RID: 12801
		private MonoPool<GauntletNodeView> _poolNodeView;

		// Token: 0x04003202 RID: 12802
		private MonoPool<LayoutElement> _poolNodeSpace;

		// Token: 0x04003203 RID: 12803
		private List<Image> _losingNodeViews = new List<Image>();

		// Token: 0x04003206 RID: 12806
		private GauntletView.LinkerView _view;

		// Token: 0x02000D7C RID: 3452
		private class UpdateItemData
		{
			// Token: 0x04003207 RID: 12807
			public string currency;

			// Token: 0x04003208 RID: 12808
			public int quantity;
		}

		// Token: 0x02000D7D RID: 3453
		private enum NodeType
		{
			// Token: 0x0400320A RID: 12810
			Default,
			// Token: 0x0400320B RID: 12811
			Current,
			// Token: 0x0400320C RID: 12812
			Win,
			// Token: 0x0400320D RID: 12813
			Draw,
			// Token: 0x0400320E RID: 12814
			Lose,
			// Token: 0x0400320F RID: 12815
			LoseNone
		}

		// Token: 0x02000D7E RID: 3454
		[Serializable]
		private class NodeSprite
		{
			// Token: 0x04003210 RID: 12816
			public GauntletView.NodeType type;

			// Token: 0x04003211 RID: 12817
			public Sprite sprite;
		}

		// Token: 0x02000D7F RID: 3455
		private class TitleView
		{
			// Token: 0x06007704 RID: 30468 RVA: 0x001097A0 File Offset: 0x001079A0
			public TitleView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x06007705 RID: 30469 RVA: 0x001097AF File Offset: 0x001079AF
			public static GauntletView.TitleView Bind(ComponentLinker linker)
			{
				return new GauntletView.TitleView(linker);
			}

			// Token: 0x170014BD RID: 5309
			// (get) Token: 0x06007706 RID: 30470 RVA: 0x001097B7 File Offset: 0x001079B7
			public TMP_Text TxtTitle
			{
				get
				{
					return this._linker.Get<TMP_Text>("TxtTitle");
				}
			}

			// Token: 0x170014BE RID: 5310
			// (get) Token: 0x06007707 RID: 30471 RVA: 0x001097C9 File Offset: 0x001079C9
			public Image ImgNotification
			{
				get
				{
					return this._linker.Get<Image>("ImgNotification");
				}
			}

			// Token: 0x170014BF RID: 5311
			// (get) Token: 0x06007708 RID: 30472 RVA: 0x001097DB File Offset: 0x001079DB
			public Image ImgHighlight
			{
				get
				{
					return this._linker.Get<Image>("ImgHighlight");
				}
			}

			// Token: 0x170014C0 RID: 5312
			// (get) Token: 0x06007709 RID: 30473 RVA: 0x001097ED File Offset: 0x001079ED
			public Image ImgPattern
			{
				get
				{
					return this._linker.Get<Image>("ImgPattern");
				}
			}

			// Token: 0x170014C1 RID: 5313
			// (get) Token: 0x0600770A RID: 30474 RVA: 0x001097FF File Offset: 0x001079FF
			public Button Button
			{
				get
				{
					return this._linker.Get<Button>("Button");
				}
			}

			// Token: 0x04003212 RID: 12818
			private ComponentLinker _linker;
		}

		// Token: 0x02000D80 RID: 3456
		[Serializable]
		private class Model
		{
			// Token: 0x170014C2 RID: 5314
			// (get) Token: 0x0600770B RID: 30475 RVA: 0x00109811 File Offset: 0x00107A11
			public PlayerStats.GauntletData GauntletData
			{
				get
				{
					return GameServerAPI.PlayerStats.gauntletData;
				}
			}

			// Token: 0x170014C3 RID: 5315
			// (get) Token: 0x0600770C RID: 30476 RVA: 0x0010981D File Offset: 0x00107A1D
			public GameMode GauntletGameMode
			{
				get
				{
					return HttpConstants.Current.gameModeDictV2["gauntlet"];
				}
			}

			// Token: 0x170014C4 RID: 5316
			// (get) Token: 0x0600770D RID: 30477 RVA: 0x00109833 File Offset: 0x00107A33
			public int CurrentTeamId
			{
				get
				{
					return ClientData.CommonData.CurrentTeam;
				}
			}

			// Token: 0x170014C5 RID: 5317
			// (get) Token: 0x0600770E RID: 30478 RVA: 0x0010983F File Offset: 0x00107A3F
			// (set) Token: 0x0600770F RID: 30479 RVA: 0x00109847 File Offset: 0x00107A47
			public GauntletConfigInfo GauntletConfig { get; private set; }

			// Token: 0x170014C6 RID: 5318
			// (get) Token: 0x06007710 RID: 30480 RVA: 0x00109850 File Offset: 0x00107A50
			// (set) Token: 0x06007711 RID: 30481 RVA: 0x00109858 File Offset: 0x00107A58
			public List<GauntletRewardInfo> GauntletRewards { get; private set; }

			// Token: 0x170014C7 RID: 5319
			// (get) Token: 0x06007712 RID: 30482 RVA: 0x00109861 File Offset: 0x00107A61
			// (set) Token: 0x06007713 RID: 30483 RVA: 0x00109869 File Offset: 0x00107A69
			public GameModeBuffInfo BuffInfo { get; private set; }

			// Token: 0x170014C8 RID: 5320
			// (get) Token: 0x06007714 RID: 30484 RVA: 0x000A825B File Offset: 0x000A645B
			private DataSystem DataSystem
			{
				get
				{
					return Locator<DataSystem>.Instance;
				}
			}

			// Token: 0x06007715 RID: 30485 RVA: 0x00109872 File Offset: 0x00107A72
			public void Init()
			{
				this.InitGauntletConfig();
				this.InitGauntletRewards();
			}

			// Token: 0x06007716 RID: 30486 RVA: 0x00109880 File Offset: 0x00107A80
			private void InitGauntletConfig()
			{
				this.BuffInfo = this.DataSystem.Get<GameModeBuffInfos>(null).Get("gauntlet");
				GauntletConfigInfos source = this.DataSystem.Get<GauntletConfigInfos>(null);
				this.GauntletConfig = source.FirstOrDefault((GauntletConfigInfo config) => TimestampUtils.InPeriod((config.preopenTime > 0L) ? config.preopenTime : config.startTime, config.endTime));
			}

			// Token: 0x06007717 RID: 30487 RVA: 0x001098E4 File Offset: 0x00107AE4
			private void InitGauntletRewards()
			{
				DataList<GauntletRewardInfo> dataList = this.DataSystem.Get<GauntletRewardInfos>(null);
				string gauntletId = this.GauntletConfig.gauntletId;
				this.GauntletRewards = new List<GauntletRewardInfo>();
				foreach (GauntletRewardInfo gauntletRewardInfo in dataList)
				{
					if (gauntletRewardInfo.gauntletId == gauntletId)
					{
						this.GauntletRewards.Add(gauntletRewardInfo);
					}
				}
			}

			// Token: 0x06007718 RID: 30488 RVA: 0x00109964 File Offset: 0x00107B64
			public bool CanBuyTicket()
			{
				if (!this.GauntletConfig.currency.IsOk())
				{
					return true;
				}
				UserItem userItem = GameServerAPI.UserItems.Find(this.GauntletConfig.currency);
				return userItem == null || userItem.quantity >= this.GauntletConfig.entryFeeQuantity;
			}

			// Token: 0x06007719 RID: 30489 RVA: 0x001099B8 File Offset: 0x00107BB8
			public long GetRemainSessionTime()
			{
				long startTime = this.GauntletData.startTime;
				long sessionLifetime = this.GauntletConfig.sessionLifetime;
				long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - startTime;
				return sessionLifetime - num;
			}

			// Token: 0x0600771A RID: 30490 RVA: 0x001099F0 File Offset: 0x00107BF0
			public List<GauntletRewardInfo> GetRewards(int node)
			{
				return this.GauntletRewards.FindAll((GauntletRewardInfo rewardConfig) => rewardConfig.battleWinAmount == node);
			}

			// Token: 0x0600771B RID: 30491 RVA: 0x00109A24 File Offset: 0x00107C24
			public GauntletView.NodeType GetNodeType(int node)
			{
				PlayerStats.GauntletData gauntletData = this.GauntletData;
				if (gauntletData == null)
				{
					return GauntletView.NodeType.Default;
				}
				if (node <= gauntletData.totalWin)
				{
					return GauntletView.NodeType.Win;
				}
				if (node == gauntletData.totalWin + 1)
				{
					return GauntletView.NodeType.Current;
				}
				return GauntletView.NodeType.Default;
			}
		}

		// Token: 0x02000D83 RID: 3459
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06007722 RID: 30498 RVA: 0x00109A72 File Offset: 0x00107C72
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x170014C9 RID: 5321
			// (get) Token: 0x06007723 RID: 30499 RVA: 0x00109A81 File Offset: 0x00107C81
			public Button BtnClose
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x170014CA RID: 5322
			// (get) Token: 0x06007724 RID: 30500 RVA: 0x00109A8F File Offset: 0x00107C8F
			public RectTransform TfPlay
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(1);
				}
			}

			// Token: 0x170014CB RID: 5323
			// (get) Token: 0x06007725 RID: 30501 RVA: 0x00109A9D File Offset: 0x00107C9D
			public Button BtnPlay
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x170014CC RID: 5324
			// (get) Token: 0x06007726 RID: 30502 RVA: 0x00109AAB File Offset: 0x00107CAB
			public Button BtnLoadouts
			{
				get
				{
					return this._linker.UnsafeGet<Button>(3);
				}
			}

			// Token: 0x170014CD RID: 5325
			// (get) Token: 0x06007727 RID: 30503 RVA: 0x00109AB9 File Offset: 0x00107CB9
			public Button BtnInfo
			{
				get
				{
					return this._linker.UnsafeGet<Button>(4);
				}
			}

			// Token: 0x170014CE RID: 5326
			// (get) Token: 0x06007728 RID: 30504 RVA: 0x00109AC7 File Offset: 0x00107CC7
			public TextMeshProUGUI TextRunCount
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(5);
				}
			}

			// Token: 0x170014CF RID: 5327
			// (get) Token: 0x06007729 RID: 30505 RVA: 0x00109AD5 File Offset: 0x00107CD5
			public RectTransform TfProgress
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(6);
				}
			}

			// Token: 0x170014D0 RID: 5328
			// (get) Token: 0x0600772A RID: 30506 RVA: 0x00109AE3 File Offset: 0x00107CE3
			public RectTransform TfBuyTicket
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(7);
				}
			}

			// Token: 0x170014D1 RID: 5329
			// (get) Token: 0x0600772B RID: 30507 RVA: 0x00109AF1 File Offset: 0x00107CF1
			public Button BtnBuyTicket
			{
				get
				{
					return this._linker.UnsafeGet<Button>(8);
				}
			}

			// Token: 0x170014D2 RID: 5330
			// (get) Token: 0x0600772C RID: 30508 RVA: 0x00109AFF File Offset: 0x00107CFF
			public TextMeshProUGUI TextTicketPrice
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(9);
				}
			}

			// Token: 0x170014D3 RID: 5331
			// (get) Token: 0x0600772D RID: 30509 RVA: 0x00109B0E File Offset: 0x00107D0E
			public Image ImgTicketPrice
			{
				get
				{
					return this._linker.UnsafeGet<Image>(10);
				}
			}

			// Token: 0x170014D4 RID: 5332
			// (get) Token: 0x0600772E RID: 30510 RVA: 0x00109B1D File Offset: 0x00107D1D
			public TextMeshProUGUI TxtTime
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(11);
				}
			}

			// Token: 0x170014D5 RID: 5333
			// (get) Token: 0x0600772F RID: 30511 RVA: 0x00109B2C File Offset: 0x00107D2C
			public RectTransform ImgBuffNoti
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(12);
				}
			}

			// Token: 0x170014D6 RID: 5334
			// (get) Token: 0x06007730 RID: 30512 RVA: 0x00109B3B File Offset: 0x00107D3B
			public Image ImgLoadoutsNoti
			{
				get
				{
					return this._linker.UnsafeGet<Image>(13);
				}
			}

			// Token: 0x170014D7 RID: 5335
			// (get) Token: 0x06007731 RID: 30513 RVA: 0x00109B4A File Offset: 0x00107D4A
			public GauntletNodeView PrefabNode
			{
				get
				{
					return this._linker.UnsafeGet<GauntletNodeView>(14);
				}
			}

			// Token: 0x170014D8 RID: 5336
			// (get) Token: 0x06007732 RID: 30514 RVA: 0x00109B59 File Offset: 0x00107D59
			public LayoutElement PrefabNodeSpace
			{
				get
				{
					return this._linker.UnsafeGet<LayoutElement>(15);
				}
			}

			// Token: 0x170014D9 RID: 5337
			// (get) Token: 0x06007733 RID: 30515 RVA: 0x00109B68 File Offset: 0x00107D68
			public Image ImgBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(16);
				}
			}

			// Token: 0x170014DA RID: 5338
			// (get) Token: 0x06007734 RID: 30516 RVA: 0x00109B77 File Offset: 0x00107D77
			public MonoBehaviourPool PoolBankroll
			{
				get
				{
					return this._linker.UnsafeGet<MonoBehaviourPool>(17);
				}
			}

			// Token: 0x170014DB RID: 5339
			// (get) Token: 0x06007735 RID: 30517 RVA: 0x00109B86 File Offset: 0x00107D86
			public TeamAvatarView TeamView
			{
				get
				{
					return this._linker.UnsafeGet<TeamAvatarView>(18);
				}
			}

			// Token: 0x170014DC RID: 5340
			// (get) Token: 0x06007736 RID: 30518 RVA: 0x00109B95 File Offset: 0x00107D95
			public ComponentLinker LinkerProgress
			{
				get
				{
					return this._linker.UnsafeGet<ComponentLinker>(19);
				}
			}

			// Token: 0x170014DD RID: 5341
			// (get) Token: 0x06007737 RID: 30519 RVA: 0x00109BA4 File Offset: 0x00107DA4
			public ComponentLinker LinkerBuffs
			{
				get
				{
					return this._linker.UnsafeGet<ComponentLinker>(20);
				}
			}

			// Token: 0x170014DE RID: 5342
			// (get) Token: 0x06007738 RID: 30520 RVA: 0x00109BB3 File Offset: 0x00107DB3
			public Image LosingNode
			{
				get
				{
					return this._linker.UnsafeGet<Image>(21);
				}
			}

			// Token: 0x170014DF RID: 5343
			// (get) Token: 0x06007739 RID: 30521 RVA: 0x00109BC2 File Offset: 0x00107DC2
			public TextMeshProUGUI TxtEntry
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(22);
				}
			}

			// Token: 0x170014E0 RID: 5344
			// (get) Token: 0x0600773A RID: 30522 RVA: 0x00109BD1 File Offset: 0x00107DD1
			public RectTransform ProgressContent
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(23);
				}
			}

			// Token: 0x170014E1 RID: 5345
			// (get) Token: 0x0600773B RID: 30523 RVA: 0x00109BE0 File Offset: 0x00107DE0
			public RectTransform BuffContent
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(24);
				}
			}

			// Token: 0x170014E2 RID: 5346
			// (get) Token: 0x0600773C RID: 30524 RVA: 0x00109BEF File Offset: 0x00107DEF
			public ScrollView ScrollViewBuff
			{
				get
				{
					return this._linker.UnsafeGet<ScrollView>(25);
				}
			}

			// Token: 0x170014E3 RID: 5347
			// (get) Token: 0x0600773D RID: 30525 RVA: 0x00109BFE File Offset: 0x00107DFE
			public Image ImgBuffDetail
			{
				get
				{
					return this._linker.UnsafeGet<Image>(26);
				}
			}

			// Token: 0x170014E4 RID: 5348
			// (get) Token: 0x0600773E RID: 30526 RVA: 0x00109C0D File Offset: 0x00107E0D
			public TextMeshProUGUI TextBuffDetailName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(27);
				}
			}

			// Token: 0x170014E5 RID: 5349
			// (get) Token: 0x0600773F RID: 30527 RVA: 0x00109C1C File Offset: 0x00107E1C
			public TextMeshProUGUI TextBuffDetailDesc
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(28);
				}
			}

			// Token: 0x170014E6 RID: 5350
			// (get) Token: 0x06007740 RID: 30528 RVA: 0x00109C2B File Offset: 0x00107E2B
			public TextMeshProUGUI TxtBattleCount
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(29);
				}
			}

			// Token: 0x170014E7 RID: 5351
			// (get) Token: 0x06007741 RID: 30529 RVA: 0x00109C3A File Offset: 0x00107E3A
			public RectTransform IncomingNotice
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(30);
				}
			}

			// Token: 0x170014E8 RID: 5352
			// (get) Token: 0x06007742 RID: 30530 RVA: 0x00109C49 File Offset: 0x00107E49
			public TextMeshProUGUI TxtIncoming
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(31);
				}
			}

			// Token: 0x170014E9 RID: 5353
			// (get) Token: 0x06007743 RID: 30531 RVA: 0x00109C58 File Offset: 0x00107E58
			public RectTransform BottomButtons
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(32);
				}
			}

			// Token: 0x04003219 RID: 12825
			private ComponentLinker _linker;
		}
	}
}
