using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D68 RID: 3432
	public class GameLobbyView : BaseUIView
	{
		// Token: 0x06007668 RID: 30312 RVA: 0x00107604 File Offset: 0x00105804
		private void Awake()
		{
			this._view.BtnBack.onClick.AddListener(delegate
			{
				this.Hide();
			});
			this._view.BtnGuide.onClick.AddListener(delegate
			{
				UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_PVP", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
			});
			this._view.BtnBattleLog.onClick.AddListener(delegate
			{
				MatchHistoryView.ShowPopupPvP();
			});
			this._view.BtnLeaderboard.onClick.AddListener(delegate
			{
				UnitySingleton<UIManager>.instance.Show("NewUI/LeaderboardV2", LayerType.Panel, ViewTransitionType.Active, null, null, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
			});
			this._view.BtnStamina.onClick.AddListener(delegate
			{
				UnitySingleton<UIManager>.instance.Show("Guide/GuideDialog_Stamina", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
			});
		}

		// Token: 0x06007669 RID: 30313 RVA: 0x00107702 File Offset: 0x00105902
		private void OnEnable()
		{
			this.UpdateRoninSpirit();
		}

		// Token: 0x0600766A RID: 30314 RVA: 0x0010770A File Offset: 0x0010590A
		protected override void OnBeforeShow(object initData)
		{
			this._view.TeamView.Init(null, 1.25f, true, true);
			this.UpdateSeasonInfo();
			this.UpdateGameModes();
		}

		// Token: 0x0600766B RID: 30315 RVA: 0x00107730 File Offset: 0x00105930
		private void UpdateSeasonInfo()
		{
			ValueTuple<SeasonInfo, SeasonInfo> seasons = this._model.GetSeasons();
			SeasonInfo item = seasons.Item1;
			SeasonInfo item2 = seasons.Item2;
			this._view.TextSeasonTime.gameObject.SetActive(item != null);
			if (item != null)
			{
				long seconds = (long)(item.endDate - DateTime.UtcNow).TotalSeconds;
				this._view.TextSeasonName.text = item.LName();
				this._view.TextSeasonTime.text = I2L.duration_left.Replace("{time}", seconds.GetDayHourFormat(false));
				return;
			}
			if (item2 != null)
			{
				this._view.TextSeasonName.text = I2L.title_off_season.Replace("{season}", item2.LName());
			}
		}

		// Token: 0x0600766C RID: 30316 RVA: 0x001077F0 File Offset: 0x001059F0
		private void UpdateRoninSpirit()
		{
			ValueTuple<int, bool> roninSpiritInfo = this._model.GetRoninSpiritInfo();
			int item = roninSpiritInfo.Item1;
			bool item2 = roninSpiritInfo.Item2;
			this._view.RoninSpiritView.SetData(item, item2);
		}

		// Token: 0x0600766D RID: 30317 RVA: 0x00107828 File Offset: 0x00105A28
		private void UpdateGameModes()
		{
			Dictionary<string, GameModeVisual> gameModeVisualDictV = HttpConstants.Current.gameModeVisualDictV2;
			foreach (BaseGameModeButton baseGameModeButton in this._view.ScrollViewGameMode.GetComponentsInChildren<BaseGameModeButton>(true))
			{
				string id = baseGameModeButton.Id;
				GameModeVisual gameModeVisual;
				gameModeVisualDictV.TryGetValue(id, out gameModeVisual);
				baseGameModeButton.Init(gameModeVisual);
			}
		}

		// Token: 0x040031D7 RID: 12759
		[SerializeField]
		private GameLobbyView.View _view;

		// Token: 0x040031D8 RID: 12760
		[SerializeField]
		private GameLobbyView.Model _model;

		// Token: 0x02000D69 RID: 3433
		[Serializable]
		private class Model
		{
			// Token: 0x06007670 RID: 30320 RVA: 0x0010787C File Offset: 0x00105A7C
			[return: TupleElementNames(new string[]
			{
				"current",
				"last"
			})]
			public ValueTuple<SeasonInfo, SeasonInfo> GetSeasons()
			{
				SeasonService instance = UnitySingleton<SeasonService>.instance;
				return new ValueTuple<SeasonInfo, SeasonInfo>(instance.GetCurrentSeason(), instance.GetPreviousSeason());
			}

			// Token: 0x06007671 RID: 30321 RVA: 0x001078A0 File Offset: 0x00105AA0
			[return: TupleElementNames(new string[]
			{
				"roninSpirit",
				"hasLockedAxies"
			})]
			public ValueTuple<int, bool> GetRoninSpiritInfo()
			{
				int activeTeamId = ClientData.CommonData.GetActiveTeamId();
				TeamData teamData = GameServerAPI.TeamsState.Find(activeTeamId);
				if (teamData == null)
				{
					return new ValueTuple<int, bool>(0, false);
				}
				return new ValueTuple<int, bool>(teamData.roninSpirit, teamData.haveAxieLocked);
			}
		}

		// Token: 0x02000D6A RID: 3434
		[Serializable]
		private class View
		{
			// Token: 0x1700148F RID: 5263
			// (get) Token: 0x06007673 RID: 30323 RVA: 0x001078E0 File Offset: 0x00105AE0
			public TextMeshProUGUI TextSeasonName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(0);
				}
			}

			// Token: 0x17001490 RID: 5264
			// (get) Token: 0x06007674 RID: 30324 RVA: 0x001078EE File Offset: 0x00105AEE
			public TextMeshProUGUI TextSeasonTime
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(1);
				}
			}

			// Token: 0x17001491 RID: 5265
			// (get) Token: 0x06007675 RID: 30325 RVA: 0x001078FC File Offset: 0x00105AFC
			public Button BtnGuide
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x17001492 RID: 5266
			// (get) Token: 0x06007676 RID: 30326 RVA: 0x0010790A File Offset: 0x00105B0A
			public SmoothScrollRect ScrollViewGameMode
			{
				get
				{
					return this._linker.UnsafeGet<SmoothScrollRect>(3);
				}
			}

			// Token: 0x17001493 RID: 5267
			// (get) Token: 0x06007677 RID: 30327 RVA: 0x00107918 File Offset: 0x00105B18
			public Button BtnBack
			{
				get
				{
					return this._linker.UnsafeGet<Button>(4);
				}
			}

			// Token: 0x17001494 RID: 5268
			// (get) Token: 0x06007678 RID: 30328 RVA: 0x00107926 File Offset: 0x00105B26
			public Button BtnBattleLog
			{
				get
				{
					return this._linker.UnsafeGet<Button>(5);
				}
			}

			// Token: 0x17001495 RID: 5269
			// (get) Token: 0x06007679 RID: 30329 RVA: 0x00107934 File Offset: 0x00105B34
			public Button BtnLeaderboard
			{
				get
				{
					return this._linker.UnsafeGet<Button>(6);
				}
			}

			// Token: 0x17001496 RID: 5270
			// (get) Token: 0x0600767A RID: 30330 RVA: 0x00107942 File Offset: 0x00105B42
			public StaminaView StaminaView
			{
				get
				{
					return this._linker.UnsafeGet<StaminaView>(7);
				}
			}

			// Token: 0x17001497 RID: 5271
			// (get) Token: 0x0600767B RID: 30331 RVA: 0x00107950 File Offset: 0x00105B50
			public RoninSpiritView RoninSpiritView
			{
				get
				{
					return this._linker.UnsafeGet<RoninSpiritView>(8);
				}
			}

			// Token: 0x17001498 RID: 5272
			// (get) Token: 0x0600767C RID: 30332 RVA: 0x0010795E File Offset: 0x00105B5E
			public TeamAvatarView TeamView
			{
				get
				{
					return this._linker.UnsafeGet<TeamAvatarView>(9);
				}
			}

			// Token: 0x17001499 RID: 5273
			// (get) Token: 0x0600767D RID: 30333 RVA: 0x0010796D File Offset: 0x00105B6D
			public Button BtnStamina
			{
				get
				{
					return this._linker.UnsafeGet<Button>(10);
				}
			}

			// Token: 0x1700149A RID: 5274
			// (get) Token: 0x0600767E RID: 30334 RVA: 0x0010797C File Offset: 0x00105B7C
			public Button BtnRoninSpirit
			{
				get
				{
					return this._linker.UnsafeGet<Button>(11);
				}
			}

			// Token: 0x1700149B RID: 5275
			// (get) Token: 0x0600767F RID: 30335 RVA: 0x0010798B File Offset: 0x00105B8B
			public ButtonRanked BtnRank
			{
				get
				{
					return this._linker.UnsafeGet<ButtonRanked>(12);
				}
			}

			// Token: 0x040031D9 RID: 12761
			[SerializeField]
			private ComponentLinker _linker;
		}
	}
}
