using System;
using System.Collections.Generic;
using Axie.Leaderboard;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BEA RID: 3050
	public class LeaderboardViewV2 : BaseUIView
	{
		// Token: 0x06006DB9 RID: 28089 RVA: 0x000E8AC0 File Offset: 0x000E6CC0
		private void Awake()
		{
			this._view = new LeaderboardViewV2.View(this._linker);
			this._uiHandlers.Values.ForEach(delegate(BaseUIHandler uiHandler)
			{
				uiHandler.SetupUI(this._view);
			});
			this._view.btnClose.onClick.AddListener(new UnityAction(this.OnCloseClicked));
			this._tabs = new List<LeaderboardTab>
			{
				this._view.tabSeason,
				this._view.tabFirstTime,
				this._view.tabOffSeason,
				this._view.tabCollectible
			};
			this._tabs.ForEach(delegate(LeaderboardTab tab)
			{
				tab.OnClick = new Action<LeaderboardTab>(this.OnTabClicked);
			});
			this._view.tabCollectible.gameObject.SetActive(HttpConstants.Current.leaderboard.enableCollectible);
			this._view.tabOffSeason.gameObject.SetActive(UnitySingleton<SeasonService>.instance.IsOffSeason());
			if (UnitySingleton<SeasonService>.instance.IsOffSeason())
			{
				this._selectedType = LeaderboardType.OffSeason;
			}
		}

		// Token: 0x06006DBA RID: 28090 RVA: 0x000E8BD8 File Offset: 0x000E6DD8
		protected override void OnBeforeShow(object initData)
		{
			this.UpdateTabTexts();
			this.Reload();
		}

		// Token: 0x06006DBB RID: 28091 RVA: 0x000E8BE8 File Offset: 0x000E6DE8
		private void UpdateTabTexts()
		{
			SeasonInfo recentSeason = UnitySingleton<SeasonService>.instance.GetRecentSeason();
			string text = I2L.title_off_season.Replace("{season}", recentSeason.LName());
			this._view.tabSeason.text.text = I2L.season_leaderboard;
			this._view.tabFirstTime.text.text = I2L.season_first_time_reward;
			this._view.tabCollectible.text.text = I2L.collectible_leaderboard;
			this._view.tabOffSeason.text.text = text;
		}

		// Token: 0x06006DBC RID: 28092 RVA: 0x000E8C7A File Offset: 0x000E6E7A
		protected override void OnHided()
		{
			base.OnHided();
			this._uiHandlers.Values.ForEach(delegate(BaseUIHandler uiHandler)
			{
				uiHandler.OnClosed();
			});
		}

		// Token: 0x06006DBD RID: 28093 RVA: 0x000E8CB4 File Offset: 0x000E6EB4
		private void Reload()
		{
			this._tabs.ForEach(delegate(LeaderboardTab tab)
			{
				tab.SetSelected(this._selectedType == tab.type);
			});
			BaseUIHandler handler = this._handler;
			if (handler != null)
			{
				handler.OnHidden();
			}
			this._handler = this._uiHandlers[this._selectedType];
			this._handler.OnShown();
		}

		// Token: 0x06006DBE RID: 28094 RVA: 0x000E8D0B File Offset: 0x000E6F0B
		private void OnTabClicked(LeaderboardTab tab)
		{
			this._selectedType = tab.type;
			this.Reload();
		}

		// Token: 0x06006DBF RID: 28095 RVA: 0x000107B1 File Offset: 0x0000E9B1
		private void OnCloseClicked()
		{
			this.Hide();
		}

		// Token: 0x04002CBB RID: 11451
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002CBC RID: 11452
		private LeaderboardViewV2.View _view;

		// Token: 0x04002CBD RID: 11453
		private List<LeaderboardTab> _tabs;

		// Token: 0x04002CBE RID: 11454
		private LeaderboardType _selectedType;

		// Token: 0x04002CBF RID: 11455
		private BaseUIHandler _handler;

		// Token: 0x04002CC0 RID: 11456
		private Dictionary<LeaderboardType, BaseUIHandler> _uiHandlers = new Dictionary<LeaderboardType, BaseUIHandler>
		{
			{
				LeaderboardType.Season,
				new SeasonUIHandler()
			},
			{
				LeaderboardType.OffSeason,
				new OffSeasonUIHandler()
			},
			{
				LeaderboardType.Collectible,
				new CollectibleUIHandler()
			},
			{
				LeaderboardType.FirstTime,
				new FirstTimeUIHandler()
			}
		};

		// Token: 0x02000BEB RID: 3051
		public class View
		{
			// Token: 0x170012B0 RID: 4784
			// (get) Token: 0x06006DC4 RID: 28100 RVA: 0x000E8DA6 File Offset: 0x000E6FA6
			public Button btnClose
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x170012B1 RID: 4785
			// (get) Token: 0x06006DC5 RID: 28101 RVA: 0x000E8DB4 File Offset: 0x000E6FB4
			public LeaderboardTab tabFirstTime
			{
				get
				{
					return this._linker.UnsafeGet<LeaderboardTab>(1);
				}
			}

			// Token: 0x170012B2 RID: 4786
			// (get) Token: 0x06006DC6 RID: 28102 RVA: 0x000E8DC2 File Offset: 0x000E6FC2
			public LeaderboardTab tabSeason
			{
				get
				{
					return this._linker.UnsafeGet<LeaderboardTab>(2);
				}
			}

			// Token: 0x170012B3 RID: 4787
			// (get) Token: 0x06006DC7 RID: 28103 RVA: 0x000E8DD0 File Offset: 0x000E6FD0
			public LeaderboardTab tabOffSeason
			{
				get
				{
					return this._linker.UnsafeGet<LeaderboardTab>(3);
				}
			}

			// Token: 0x170012B4 RID: 4788
			// (get) Token: 0x06006DC8 RID: 28104 RVA: 0x000E8DDE File Offset: 0x000E6FDE
			public LeaderboardTab tabCollectible
			{
				get
				{
					return this._linker.UnsafeGet<LeaderboardTab>(4);
				}
			}

			// Token: 0x170012B5 RID: 4789
			// (get) Token: 0x06006DC9 RID: 28105 RVA: 0x000E8DEC File Offset: 0x000E6FEC
			public TextMeshProUGUI txtInfo
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(5);
				}
			}

			// Token: 0x170012B6 RID: 4790
			// (get) Token: 0x06006DCA RID: 28106 RVA: 0x000E8DFA File Offset: 0x000E6FFA
			public ScrollView scrollviewReward
			{
				get
				{
					return this._linker.UnsafeGet<ScrollView>(6);
				}
			}

			// Token: 0x170012B7 RID: 4791
			// (get) Token: 0x06006DCB RID: 28107 RVA: 0x000E8E08 File Offset: 0x000E7008
			public ScrollView scrollViewLeaderboard
			{
				get
				{
					return this._linker.UnsafeGet<ScrollView>(7);
				}
			}

			// Token: 0x170012B8 RID: 4792
			// (get) Token: 0x06006DCC RID: 28108 RVA: 0x000E8E16 File Offset: 0x000E7016
			public Image imgLoading
			{
				get
				{
					return this._linker.UnsafeGet<Image>(8);
				}
			}

			// Token: 0x170012B9 RID: 4793
			// (get) Token: 0x06006DCD RID: 28109 RVA: 0x000E8E24 File Offset: 0x000E7024
			public LeaderboardEntry yourEntry
			{
				get
				{
					return this._linker.UnsafeGet<LeaderboardEntry>(9);
				}
			}

			// Token: 0x170012BA RID: 4794
			// (get) Token: 0x06006DCE RID: 28110 RVA: 0x000E8E33 File Offset: 0x000E7033
			public CollectibleLeaderboardEntry yourEntryCollectible
			{
				get
				{
					return this._linker.UnsafeGet<CollectibleLeaderboardEntry>(10);
				}
			}

			// Token: 0x170012BB RID: 4795
			// (get) Token: 0x06006DCF RID: 28111 RVA: 0x000E8E42 File Offset: 0x000E7042
			public TextMeshProUGUI txtNoLeaderboard
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(11);
				}
			}

			// Token: 0x170012BC RID: 4796
			// (get) Token: 0x06006DD0 RID: 28112 RVA: 0x000E8E51 File Offset: 0x000E7051
			public TMP_Dropdown dropdownEra
			{
				get
				{
					return this._linker.UnsafeGet<TMP_Dropdown>(12);
				}
			}

			// Token: 0x06006DD1 RID: 28113 RVA: 0x000E8E60 File Offset: 0x000E7060
			public View(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x04002CC1 RID: 11457
			private ComponentLinker _linker;
		}
	}
}
