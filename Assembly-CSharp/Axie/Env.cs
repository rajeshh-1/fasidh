using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000951 RID: 2385
	public class Env
	{
		// Token: 0x0600629A RID: 25242 RVA: 0x000C1F58 File Offset: 0x000C0158
		public string GetInstallSource()
		{
			if (this.installSource.IsOk())
			{
				return this.installSource;
			}
			this.installSource = this.buildDistribution;
			if (!this.installSource.IsOk())
			{
				RuntimePlatform platform = Application.platform;
				string text;
				switch (platform)
				{
				case RuntimePlatform.OSXEditor:
					text = "Mac";
					goto IL_98;
				case RuntimePlatform.OSXPlayer:
					text = "Mac";
					goto IL_98;
				case RuntimePlatform.WindowsPlayer:
					text = "Win";
					goto IL_98;
				case RuntimePlatform.OSXWebPlayer:
				case RuntimePlatform.OSXDashboardPlayer:
				case RuntimePlatform.WindowsWebPlayer:
				case (RuntimePlatform)6:
					break;
				case RuntimePlatform.WindowsEditor:
					text = "Win";
					goto IL_98;
				case RuntimePlatform.IPhonePlayer:
					text = "TestFlight";
					goto IL_98;
				default:
					if (platform == RuntimePlatform.Android)
					{
						text = "APK";
						goto IL_98;
					}
					break;
				}
				text = "SkyMavis";
				IL_98:
				this.installSource = text;
			}
			return this.installSource;
		}

		// Token: 0x04002310 RID: 8976
		public string profile;

		// Token: 0x04002311 RID: 8977
		public string accountApi2;

		// Token: 0x04002312 RID: 8978
		public string originApi;

		// Token: 0x04002313 RID: 8979
		public string dataApi;

		// Token: 0x04002314 RID: 8980
		public string graphQLUrl;

		// Token: 0x04002315 RID: 8981
		public string cmsUrl;

		// Token: 0x04002316 RID: 8982
		public string assetUrl;

		// Token: 0x04002317 RID: 8983
		public string addressableUrl;

		// Token: 0x04002318 RID: 8984
		public string addressableV2Url;

		// Token: 0x04002319 RID: 8985
		public string remoteUrl;

		// Token: 0x0400231A RID: 8986
		public string battleLogsUrl;

		// Token: 0x0400231B RID: 8987
		public string pvpBattleLogUrl;

		// Token: 0x0400231C RID: 8988
		public string pveBattleLogUrl;

		// Token: 0x0400231D RID: 8989
		public string deeplinkUrl;

		// Token: 0x0400231E RID: 8990
		public string helpCenterUrl = "https://support.axieinfinity.com";

		// Token: 0x0400231F RID: 8991
		public string termOfServiceUrl = "https://axieinfinity.com/terms-of-use";

		// Token: 0x04002320 RID: 8992
		public string privacyPolicyUrl = "https://axieinfinity.com/privacy-policy";

		// Token: 0x04002321 RID: 8993
		public string hmacAccessKey;

		// Token: 0x04002322 RID: 8994
		public string hmacNotSoSecretKey;

		// Token: 0x04002323 RID: 8995
		public string postFixEnv = string.Empty;

		// Token: 0x04002324 RID: 8996
		public string buildDistribution;

		// Token: 0x04002325 RID: 8997
		private string installSource;

		// Token: 0x04002326 RID: 8998
		public string accessoryQuery = "query { axiesEquipments(axieIds: [{ids}]) { axieId accessories { tokenAddress attributes }}}";

		// Token: 0x04002327 RID: 8999
		public int updateInterval = 180000;

		// Token: 0x04002328 RID: 9000
		public Env.Store store = new Env.Store();

		// Token: 0x04002329 RID: 9001
		public Env.Common common = new Env.Common();

		// Token: 0x0400232A RID: 9002
		public Env.Analytic analytic = new Env.Analytic();

		// Token: 0x0400232B RID: 9003
		public Env.Battle battle = new Env.Battle();

		// Token: 0x0400232C RID: 9004
		public Env.BattleSpeed battleSpeed = new Env.BattleSpeed();

		// Token: 0x0400232D RID: 9005
		public Env.GameLogic gameLogic = new Env.GameLogic();

		// Token: 0x0400232E RID: 9006
		public Env.RefreshTokenConfig refreshToken = new Env.RefreshTokenConfig();

		// Token: 0x0400232F RID: 9007
		public Env.Home home = new Env.Home();

		// Token: 0x04002330 RID: 9008
		public Env.ErrorCode errorCode = new Env.ErrorCode();

		// Token: 0x04002331 RID: 9009
		public Env.PubNub pubnub = new Env.PubNub();

		// Token: 0x04002332 RID: 9010
		public Env.LoginCaptcha loginCaptcha = new Env.LoginCaptcha();

		// Token: 0x04002333 RID: 9011
		public Env.FeatureSetting featureSetting = new Env.FeatureSetting();

		// Token: 0x04002334 RID: 9012
		public Env.RPSConfig rps = new Env.RPSConfig();

		// Token: 0x04002335 RID: 9013
		public Env.DynamicUI dynamicUi = new Env.DynamicUI();

		// Token: 0x04002336 RID: 9014
		public List<Env.HomeBanner> homeBanners = new List<Env.HomeBanner>();

		// Token: 0x04002337 RID: 9015
		public Env.Accessory accessory = new Env.Accessory();

		// Token: 0x04002338 RID: 9016
		public Env.InjectMail injectMail = new Env.InjectMail();

		// Token: 0x04002339 RID: 9017
		public Env.Mission mission = new Env.Mission();

		// Token: 0x0400233A RID: 9018
		public GeneBitPosition geneBitPosition = new GeneBitPosition();

		// Token: 0x0400233B RID: 9019
		public Gauntlet gauntlet = new Gauntlet();

		// Token: 0x0400233C RID: 9020
		public Roguelike roguelike = new Roguelike();

		// Token: 0x0400233D RID: 9021
		public DebugConfig debugConfig = new DebugConfig();

		// Token: 0x0400233E RID: 9022
		public Env.TMPSpriteAsset tmpSpriteAsset = new Env.TMPSpriteAsset();

		// Token: 0x0400233F RID: 9023
		public Env.CustomAccessory customAccessory = new Env.CustomAccessory();

		// Token: 0x04002340 RID: 9024
		public TimestampVisualConfig timestampConfig = new TimestampVisualConfig();

		// Token: 0x04002341 RID: 9025
		public Env.Axp axp = new Env.Axp();

		// Token: 0x04002342 RID: 9026
		public Env.Leaderboard leaderboard = new Env.Leaderboard();

		// Token: 0x04002343 RID: 9027
		public BountyBoard bountyBoard = new BountyBoard();

		// Token: 0x04002344 RID: 9028
		public SpineRendererConfig spineRenderer = new SpineRendererConfig();

		// Token: 0x04002345 RID: 9029
		public AxieGeneMap axieGeneMap = new AxieGeneMap();

		// Token: 0x04002346 RID: 9030
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
		public List<Env.CurrencyStore> currencyStores = new List<Env.CurrencyStore>
		{
			new Env.CurrencyStore
			{
				itemId = "gem",
				uri = "https://store.skymavis.com/stores/origins"
			},
			new Env.CurrencyStore
			{
				itemId = "scrap",
				uri = "Panel:NewUI/Disenchanting"
			}
		};

		// Token: 0x04002347 RID: 9031
		public UnequipAllConfig unequipAllConfig = new UnequipAllConfig();

		// Token: 0x04002348 RID: 9032
		public MetamorphConfig metamorph = new MetamorphConfig();

		// Token: 0x04002349 RID: 9033
		public HauntedConfig haunted = new HauntedConfig();

		// Token: 0x0400234A RID: 9034
		public Env.AppDotAxie appDotAxie = new Env.AppDotAxie
		{
			enable = true,
			shortcuts = new List<Env.AppDotAxie.Shortcut>
			{
				new Env.AppDotAxie.Shortcut
				{
					title = "atia_blessings",
					desc = "atia_blessings_desc",
					button = "atia_blessings_button",
					icon = "general/atia_shrine.png",
					url = "https://app.axieinfinity.com/profile/dashboard/"
				},
				new Env.AppDotAxie.Shortcut
				{
					title = "your_inventory",
					desc = "your_inventory_desc",
					button = "your_inventory_button",
					icon = "general/inventory.png",
					url = "https://app.axieinfinity.com/profile/inventory/axies/"
				},
				new Env.AppDotAxie.Shortcut
				{
					title = "marketplace",
					desc = "marketplace_desc",
					button = "marketplace_button",
					icon = "general/marketplace.png",
					url = "https://app.axieinfinity.com/marketplace/axies/"
				},
				new Env.AppDotAxie.Shortcut
				{
					title = "portal",
					desc = "portal_desc",
					button = "portal_button",
					icon = "general/ronin.png",
					url = "https://app.axieinfinity.com/profile/origin-portal/runes-charms/"
				}
			}
		};

		// Token: 0x0400234B RID: 9035
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Reuse)]
		public Dictionary<string, GameModeVisual> gameModeVisualDictV2 = new Dictionary<string, GameModeVisual>
		{
			{
				"pve",
				new GameModeVisual
				{
					timeScale = 1.55f
				}
			},
			{
				"gauntlet",
				new GameModeVisual
				{
					gameMode = "gauntlet",
					title = "gauntlet_mode",
					icon = "general/icon_gauntlet.png",
					timeScale = 1.55f
				}
			},
			{
				"challenge",
				new GameModeVisual
				{
					gameMode = "challenge",
					timeScale = 1.55f
				}
			},
			{
				"practice",
				new GameModeVisual
				{
					gameMode = "practice",
					timeScale = 1.55f,
					nextMatch = "next_match"
				}
			},
			{
				"ranked",
				new GameModeVisual
				{
					gameMode = "ranked",
					timeScale = 1.55f,
					nextMatch = "next_match"
				}
			},
			{
				"blitz",
				new GameModeVisual
				{
					gameMode = "blitz",
					title = "blitz_mode",
					description = "blitz_mode_hint",
					icon = "general/icon_arcade.png",
					startTime = -2L,
					timeScale = 1.75f,
					nextMatch = "next_match"
				}
			}
		};

		// Token: 0x0400234C RID: 9036
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Reuse)]
		public Dictionary<string, GameMode> gameModeDictV2 = new Dictionary<string, GameMode>
		{
			{
				"gauntlet",
				new GameMode
				{
					stateMode = "gauntlet",
					startMessage = "start_gauntlet",
					battleTypes = new List<string>
					{
						"gauntlet"
					}
				}
			},
			{
				"pve",
				new GameMode
				{
					stateMode = "pve",
					startMessage = "start_pve",
					battleTypes = 
					{
						"pve"
					}
				}
			},
			{
				"challenge",
				new GameMode
				{
					stateMode = "challenge",
					startMessage = "start_challenge",
					checkGiftedAxie = false,
					battleTypes = 
					{
						"pvp",
						"challenge_pvp"
					}
				}
			},
			{
				"practice",
				new GameMode
				{
					stateMode = "practice",
					startMessage = "start_practice_pvp",
					checkGiftedAxie = false,
					battleTypes = 
					{
						"practice_pvp",
						"practice_pvb"
					}
				}
			},
			{
				"ranked",
				new GameMode
				{
					stateMode = "ranked",
					startMessage = "start_ranked_pvp",
					battleTypes = 
					{
						"ranked_pvp",
						"ranked_pvb"
					}
				}
			},
			{
				"pvpTutorial",
				new GameMode
				{
					stateMode = "pvpTutorial",
					startMessage = "start_tutorial_pvp",
					battleTypes = 
					{
						"tutorial_pvp",
						"tutorial_pve"
					}
				}
			},
			{
				"tutorial",
				new GameMode
				{
					stateMode = "tutorial",
					startMessage = "start_tutorial_pvp",
					battleTypes = 
					{
						"tutorial_pvp",
						"tutorial_pve",
						"tutorial_replay_1",
						"tutorial_replay_2",
						"tutorial_replay_3",
						"tutorial_replay_4"
					}
				}
			},
			{
				"tournament",
				new GameMode
				{
					stateMode = "tournament",
					startMessage = "start_tournament",
					battleTypes = 
					{
						"tournament"
					}
				}
			},
			{
				"haunted",
				new GameMode
				{
					analyticEvent = "QueueHaunted",
					stateMode = "haunted",
					startMessage = "start_haunted",
					battleTypes = 
					{
						"haunted"
					}
				}
			},
			{
				"blitz",
				new GameMode
				{
					analyticEvent = "QueueBlitz",
					stateMode = "blitz",
					startMessage = "start_blitz_pvp",
					battleTypes = 
					{
						"blitz_pvp",
						"blitz_pvb"
					},
					alertBelow = 5
				}
			},
			{
				"sandbox",
				new GameMode
				{
					analyticEvent = "queue_sandbox",
					stateMode = "sandbox",
					startMessage = "start_sandbox",
					checkGiftedAxie = false,
					sandboxUI = true,
					battleTypes = 
					{
						"sandbox"
					},
					alertBelow = 5
				}
			}
		};

		// Token: 0x0400234D RID: 9037
		public Dictionary<string, string> featurePaths = new Dictionary<string, string>
		{
			{
				"feature_story_1",
				"View:PvE/Chapters"
			},
			{
				"feature_combat_tutorial",
				""
			},
			{
				"feature_battle_pause",
				""
			},
			{
				"feature_setting",
				"View:Home/HomeSetting"
			},
			{
				"feature_pve",
				"View:PvE/Chapters"
			},
			{
				"feature_pve_tutorial",
				""
			},
			{
				"feature_mission",
				""
			},
			{
				"feature_achievement",
				""
			},
			{
				"feature_mailbox",
				"View:Home/MailBox"
			},
			{
				"feature_my_axie",
				"View:NewUI/MyAxie"
			},
			{
				"feature_sync_axie_tutorial",
				""
			},
			{
				"feature_rune",
				"View:NewUI/RuneCollection"
			},
			{
				"feature_rune_tutorial",
				"Button:/UIManager/Panel/safeArea/HomeCentre(Clone)/Floors/Floor_2/DynamicAxieFigure (3)/SkeletonGraphic;Button:/UIManager/Popup/safeArea/AxieDetail(Clone)/ButtonTutorial;Button:/UIManager/Popup/safeArea/AxieDetail(Clone)/PanelTutorials/Frame/ButtonRuneTutorial;Button:/UIManager/System/safeArea/CommonConfirmPopup(Clone)/BG/BottomButtons/ButtonOk"
			},
			{
				"feature_inventory",
				"View:Home/Inventory"
			},
			{
				"feature_charm",
				"View:NewUI/CharmCollection"
			},
			{
				"feature_charm_tutorial",
				"Button:/UIManager/Panel/safeArea/HomeCentre(Clone)/Floors/Floor_2/DynamicAxieFigure (3)/SkeletonGraphic;Button:/UIManager/Popup/safeArea/AxieDetail(Clone)/ButtonTutorial;Button:/UIManager/Popup/safeArea/AxieDetail(Clone)/PanelTutorials/Frame/ButtonCharmTutorial;Button:/UIManager/System/safeArea/CommonConfirmPopup(Clone)/BG/BottomButtons/ButtonOk"
			},
			{
				"feature_collection",
				"View:NewUI/CardCollection"
			},
			{
				"feature_my_team",
				"View:NewUI/MyTeam"
			},
			{
				"feature_my_team_tutorial",
				"View:NewUI/MyTeam;Button:/UIManager/Popup/safeArea/MyTeam(Clone)/SafeAreaButtons/ButtonTutorial;Button:/UIManager/System/safeArea/CommonConfirmPopup(Clone)/BG/BottomButtons/ButtonOk"
			},
			{
				"feature_afk_reward",
				"View:PvE/Chapters;View:PvE/AfkRewards"
			},
			{
				"feature_afk_reward_tutorial",
				"View:PvE/Chapters;View:PvE/AfkRewards;"
			},
			{
				"feature_crafting",
				"View:NewUI/Crafting"
			},
			{
				"feature_crafting_tutorial",
				"View:NewUI/Crafting;Button:/UIManager/Popup/safeArea/Crafting(Clone)/ButtonTutorial;Button:/UIManager/System/safeArea/CommonConfirmPopup(Clone)/BG/BottomButtons/ButtonOk"
			},
			{
				"feature_pvp_practice",
				"View:PvP/PvPLobby"
			},
			{
				"feature_pvp_practice_tutorial",
				"View:PvP/PvPLobby;Button:/UIManager/Popup/safeArea/PvPLobby(Clone)/TopLeftButtons/ButtonTutorial;Button:/UIManager/System/safeArea/CommonConfirmPopup(Clone)/BG/BottomButtons/ButtonOk"
			},
			{
				"feature_news",
				"View:Home/NewsPopup"
			},
			{
				"feature_friend",
				"View:Home/Friends"
			},
			{
				"feature_pvp_ranked",
				"View:PvP/PvPLobby"
			},
			{
				"feature_chat",
				""
			},
			{
				"feature_event",
				""
			},
			{
				"feature_tournament",
				""
			}
		};

		// Token: 0x02000952 RID: 2386
		public class Leaderboard
		{
			// Token: 0x0400234E RID: 9038
			public bool enableCollectible = true;

			// Token: 0x0400234F RID: 9039
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<int> seasonEraIds = new List<int>
			{
				1,
				2,
				3,
				4
			};

			// Token: 0x04002350 RID: 9040
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<string> seasonEraNameKeys = new List<string>
			{
				"incremental_leaderboard_rare_era",
				"incremental_leaderboard_epic_era",
				"incremental_leaderboard_mystic_era",
				"incremental_leaderboard_final_era"
			};

			// Token: 0x04002351 RID: 9041
			public int offSeasonEraId = 5;
		}

		// Token: 0x02000953 RID: 2387
		public class Axp
		{
			// Token: 0x04002352 RID: 9042
			public string urlEvolveAxie = "https://app.axieinfinity.com/profile/inventory/axies/{id}/";

			// Token: 0x04002353 RID: 9043
			public string urlAscendAxie = "https://app.axieinfinity.com/profile/inventory/axies/{id}/";

			// Token: 0x04002354 RID: 9044
			public bool gameOverAXP;

			// Token: 0x04002355 RID: 9045
			public int maxUsingPotionPerTime = 50;
		}

		// Token: 0x02000954 RID: 2388
		public class AppDotAxie
		{
			// Token: 0x04002356 RID: 9046
			public bool enable = true;

			// Token: 0x04002357 RID: 9047
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<Env.AppDotAxie.Shortcut> shortcuts = new List<Env.AppDotAxie.Shortcut>();

			// Token: 0x04002358 RID: 9048
			public string badgesUrl = "https://app.axieinfinity.com/profile/{address}/badges/";

			// Token: 0x02000955 RID: 2389
			public class Shortcut
			{
				// Token: 0x04002359 RID: 9049
				public string title;

				// Token: 0x0400235A RID: 9050
				public string desc;

				// Token: 0x0400235B RID: 9051
				public string icon;

				// Token: 0x0400235C RID: 9052
				public string button;

				// Token: 0x0400235D RID: 9053
				public string url;
			}
		}

		// Token: 0x02000956 RID: 2390
		public class TMPSpriteAsset
		{
			// Token: 0x0400235E RID: 9054
			public Env.TMPSpriteAsset.Metric defaultMetric = new Env.TMPSpriteAsset.Metric
			{
				bearingY = -20f,
				scale = 1.1f
			};

			// Token: 0x0400235F RID: 9055
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public Dictionary<string, Env.TMPSpriteAsset.Group> groups = new Dictionary<string, Env.TMPSpriteAsset.Group>
			{
				{
					"icon",
					new Env.TMPSpriteAsset.Group
					{
						metrics = new Dictionary<string, Env.TMPSpriteAsset.Metric>
						{
							{
								"arrow",
								new Env.TMPSpriteAsset.Metric
								{
									bearingY = -13f
								}
							},
							{
								"axp",
								new Env.TMPSpriteAsset.Metric
								{
									bearingY = -7f
								}
							},
							{
								"trash",
								new Env.TMPSpriteAsset.Metric
								{
									bearingY = -10f
								}
							}
						}
					}
				}
			};

			// Token: 0x02000957 RID: 2391
			public class Group
			{
				// Token: 0x04002360 RID: 9056
				public Env.TMPSpriteAsset.Metric defaultMetric = new Env.TMPSpriteAsset.Metric();

				// Token: 0x04002361 RID: 9057
				public Dictionary<string, Env.TMPSpriteAsset.Metric> metrics = new Dictionary<string, Env.TMPSpriteAsset.Metric>();
			}

			// Token: 0x02000958 RID: 2392
			public class Metric
			{
				// Token: 0x04002362 RID: 9058
				public float bearingY;

				// Token: 0x04002363 RID: 9059
				public float scale = 1f;
			}
		}

		// Token: 0x02000959 RID: 2393
		public class CustomAccessory
		{
			// Token: 0x04002364 RID: 9060
			public bool enable;

			// Token: 0x04002365 RID: 9061
			public bool collectibleOnly;

			// Token: 0x04002366 RID: 9062
			public string assetKey = "halloween-accessory";

			// Token: 0x04002367 RID: 9063
			public Dictionary<int, float> rates = new Dictionary<int, float>
			{
				{
					1,
					1f
				}
			};
		}

		// Token: 0x0200095A RID: 2394
		public class HomeBanner
		{
			// Token: 0x04002368 RID: 9064
			public string id;

			// Token: 0x04002369 RID: 9065
			public bool enable;

			// Token: 0x0400236A RID: 9066
			public int priority;

			// Token: 0x0400236B RID: 9067
			public int showTime;

			// Token: 0x0400236C RID: 9068
			public DateTime startDate;

			// Token: 0x0400236D RID: 9069
			public DateTime endDate;

			// Token: 0x0400236E RID: 9070
			public string backgroundImage;

			// Token: 0x0400236F RID: 9071
			public string mainImage;

			// Token: 0x04002370 RID: 9072
			public string title1;

			// Token: 0x04002371 RID: 9073
			public string title2;

			// Token: 0x04002372 RID: 9074
			public Env.HomeBanner.SubtitleShowType subtitleShowType;

			// Token: 0x04002373 RID: 9075
			public string subtitle;

			// Token: 0x04002374 RID: 9076
			public string subtitleIcon;

			// Token: 0x04002375 RID: 9077
			public Env.HomeBanner.ActionType actionType;

			// Token: 0x04002376 RID: 9078
			public object actionData;

			// Token: 0x04002377 RID: 9079
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<string> languages = new List<string>();

			// Token: 0x0200095B RID: 2395
			public enum ActionType
			{
				// Token: 0x04002379 RID: 9081
				OpenLink,
				// Token: 0x0400237A RID: 9082
				GotoFeature,
				// Token: 0x0400237B RID: 9083
				GotoPath,
				// Token: 0x0400237C RID: 9084
				OpenLinks
			}

			// Token: 0x0200095C RID: 2396
			public enum SubtitleShowType
			{
				// Token: 0x0400237E RID: 9086
				None,
				// Token: 0x0400237F RID: 9087
				TimeRemain,
				// Token: 0x04002380 RID: 9088
				CustomText
			}
		}

		// Token: 0x0200095D RID: 2397
		public class DynamicUI
		{
			// Token: 0x04002381 RID: 9089
			public bool enable = true;

			// Token: 0x04002382 RID: 9090
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<Env.DynamicUI.View> views = new List<Env.DynamicUI.View>();

			// Token: 0x0200095E RID: 2398
			public class View
			{
				// Token: 0x04002383 RID: 9091
				public string root;

				// Token: 0x04002384 RID: 9092
				public int delayFrames;

				// Token: 0x04002385 RID: 9093
				[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
				public List<string> enables = new List<string>();

				// Token: 0x04002386 RID: 9094
				[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
				public List<string> deletes = new List<string>();

				// Token: 0x04002387 RID: 9095
				[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
				public List<string> disables = new List<string>();

				// Token: 0x04002388 RID: 9096
				public Dictionary<string, string> addComponents = new Dictionary<string, string>();

				// Token: 0x04002389 RID: 9097
				public Dictionary<string, string> removeComponents = new Dictionary<string, string>();

				// Token: 0x0400238A RID: 9098
				public Dictionary<string, string> enableComponents = new Dictionary<string, string>();

				// Token: 0x0400238B RID: 9099
				public Dictionary<string, string> disableComponents = new Dictionary<string, string>();
			}
		}

		// Token: 0x0200095F RID: 2399
		public class RPSConfig
		{
			// Token: 0x0400238C RID: 9100
			public int timeoutSelectRps = 3;

			// Token: 0x0400238D RID: 9101
			public int timeoutSelectOrder = 8;
		}

		// Token: 0x02000960 RID: 2400
		public class PubNub
		{
			// Token: 0x0400238E RID: 9102
			public string subscribeKey = "sub-c-938bf30a-0c19-4eaf-8486-5c4471b40992";

			// Token: 0x0400238F RID: 9103
			public string publishKey;

			// Token: 0x04002390 RID: 9104
			public string secretKey;

			// Token: 0x04002391 RID: 9105
			public string serviceUrl = "https://mercury-api.skymavis.com/communication/v1";

			// Token: 0x04002392 RID: 9106
			public string platform = "origin";

			// Token: 0x04002393 RID: 9107
			public string provider = "pubnub";

			// Token: 0x04002394 RID: 9108
			public int beforeRefresh = 35;

			// Token: 0x04002395 RID: 9109
			public bool subcribeAfterRefresh = true;

			// Token: 0x04002396 RID: 9110
			public bool logAllCallback;

			// Token: 0x04002397 RID: 9111
			public bool logToken;

			// Token: 0x04002398 RID: 9112
			public bool logError = true;

			// Token: 0x04002399 RID: 9113
			public bool logException = true;
		}

		// Token: 0x02000961 RID: 2401
		public class Home
		{
			// Token: 0x0400239A RID: 9114
			public bool checkAddressableAtHome = true;

			// Token: 0x0400239B RID: 9115
			public bool featureReplayBattleUuid;

			// Token: 0x0400239C RID: 9116
			public int replayFetchLimit = 20;

			// Token: 0x0400239D RID: 9117
			public int historyPageSize = 20;

			// Token: 0x0400239E RID: 9118
			public bool replayPvPWithZip = true;

			// Token: 0x0400239F RID: 9119
			public bool replayPvEWithZip = true;

			// Token: 0x040023A0 RID: 9120
			public bool loadingVideo = true;

			// Token: 0x040023A1 RID: 9121
			public AxieClass[] classesByOrder = new AxieClass[]
			{
				AxieClass.Aquatic,
				AxieClass.Beast,
				AxieClass.Bird,
				AxieClass.Bug,
				AxieClass.Dawn,
				AxieClass.Dusk,
				AxieClass.Mech,
				AxieClass.Plant,
				AxieClass.Reptile
			};
		}

		// Token: 0x02000962 RID: 2402
		public class RefreshTokenConfig
		{
			// Token: 0x040023A2 RID: 9122
			public int interval = 10;

			// Token: 0x040023A3 RID: 9123
			public int beforeRefresh = 60;

			// Token: 0x040023A4 RID: 9124
			public List<string> errorStatuses = new List<string>
			{
				"ERR_INVALID_BEARER_TOKEN",
				"Invalid bearer token"
			};

			// Token: 0x040023A5 RID: 9125
			public List<int> errorCodes = new List<int>
			{
				401002,
				401
			};

			// Token: 0x040023A6 RID: 9126
			public List<string> errorMessages = new List<string>
			{
				"Invalid bearer token"
			};

			// Token: 0x040023A7 RID: 9127
			public List<Auth> auths = new List<Auth>
			{
				Auth.token,
				Auth.signatureHmac
			};

			// Token: 0x040023A8 RID: 9128
			public Dictionary<int, int> rateLimits = new Dictionary<int, int>
			{
				{
					2,
					2
				},
				{
					4,
					10
				},
				{
					8,
					50
				},
				{
					16,
					250
				}
			};
		}

		// Token: 0x02000963 RID: 2403
		public class Store
		{
			// Token: 0x040023A9 RID: 9129
			public bool enable;

			// Token: 0x040023AA RID: 9130
			public string android = "https://hub.skymavis.com/games/origins";

			// Token: 0x040023AB RID: 9131
			public string iOS = "https://hub.skymavis.com/games/origins";

			// Token: 0x040023AC RID: 9132
			public string standalone = "https://hub.skymavis.com/games/origins";

			// Token: 0x040023AD RID: 9133
			public bool showGotoMarketInShop = true;

			// Token: 0x040023AE RID: 9134
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<Env.Store.ConfigToken> tokens = new List<Env.Store.ConfigToken>();

			// Token: 0x02000964 RID: 2404
			public class ConfigToken
			{
				// Token: 0x040023AF RID: 9135
				public string tokenStandard;

				// Token: 0x040023B0 RID: 9136
				public bool canShow = true;

				// Token: 0x040023B1 RID: 9137
				public bool canReceive;
			}
		}

		// Token: 0x02000965 RID: 2405
		public class Common
		{
			// Token: 0x040023B2 RID: 9138
			public bool showEsportMode = true;

			// Token: 0x040023B3 RID: 9139
			public bool accountDeletable;

			// Token: 0x040023B4 RID: 9140
			public bool checkHubTokens = true;

			// Token: 0x040023B5 RID: 9141
			public bool checkMultipleInstances = true;

			// Token: 0x040023B6 RID: 9142
			public long cacheProfileTimeout = 300L;

			// Token: 0x040023B7 RID: 9143
			public int loadFriendsInterval = 300;

			// Token: 0x040023B8 RID: 9144
			public int loadMailsInterval = 60;

			// Token: 0x040023B9 RID: 9145
			public int loadStateInterval = 10;

			// Token: 0x040023BA RID: 9146
			public int loadConfigInterval = 30;

			// Token: 0x040023BB RID: 9147
			public int loadStateInQueueInterval = 5;

			// Token: 0x040023BC RID: 9148
			public bool enableQRCode = true;

			// Token: 0x040023BD RID: 9149
			public bool enableProfileBadge = true;

			// Token: 0x040023BE RID: 9150
			public float autoEndturnDuration = 5f;

			// Token: 0x040023BF RID: 9151
			public int autoEndturnActionMaxAncient = 8;

			// Token: 0x040023C0 RID: 9152
			public int craftRuneMaxQuantity = 10;

			// Token: 0x040023C1 RID: 9153
			public string[] disenchantReductionTexts = new string[]
			{
				"0%",
				"90%",
				"95%"
			};

			// Token: 0x040023C2 RID: 9154
			public float[] disenchantReductionValues = new float[]
			{
				1f,
				0.1f,
				0.05f
			};

			// Token: 0x040023C3 RID: 9155
			public bool enableOpponentStickerToggle = true;

			// Token: 0x040023C4 RID: 9156
			public int stickerCooldownInSecond = 1;

			// Token: 0x040023C5 RID: 9157
			public int stickerFavoriteCap = 6;

			// Token: 0x040023C6 RID: 9158
			public string[] commaLanguageCodes = new string[]
			{
				"vi",
				"es",
				"pt"
			};

			// Token: 0x040023C7 RID: 9159
			public bool enableBlessings = true;

			// Token: 0x040023C8 RID: 9160
			public int loadBlessingsInterval = 60;

			// Token: 0x040023C9 RID: 9161
			public bool enableXPPotionUpgade;

			// Token: 0x040023CA RID: 9162
			public int axieFullTagLimit = 2;

			// Token: 0x040023CB RID: 9163
			public bool enableTooltipBlur = true;

			// Token: 0x040023CC RID: 9164
			public Color tooltipBlurBaseColor = new Color(0.35f, 0.35f, 0.35f);

			// Token: 0x040023CD RID: 9165
			public bool enablePopupBlur = true;

			// Token: 0x040023CE RID: 9166
			public Color popupBlurBaseColor = new Color(0.3f, 0.3f, 0.3f);

			// Token: 0x040023CF RID: 9167
			public Dictionary<int, int> turnCards = new Dictionary<int, int>
			{
				{
					1,
					3
				},
				{
					2,
					4
				},
				{
					3,
					4
				},
				{
					4,
					4
				},
				{
					5,
					4
				},
				{
					6,
					5
				}
			};

			// Token: 0x040023D0 RID: 9168
			public Color consoleLogColor = new Color(1f, 1f, 1f);

			// Token: 0x040023D1 RID: 9169
			public bool hideOpponentPiles;

			// Token: 0x040023D2 RID: 9170
			public int axieMaxLoad = 500;

			// Token: 0x040023D3 RID: 9171
			public bool unlimitedAxies = true;

			// Token: 0x040023D4 RID: 9172
			public bool axieMaxLoadSearchable;

			// Token: 0x040023D5 RID: 9173
			public bool enableCheatCommands;

			// Token: 0x040023D6 RID: 9174
			public bool skipTutorial;

			// Token: 0x040023D7 RID: 9175
			public bool skipStory;

			// Token: 0x040023D8 RID: 9176
			public string[] disableTransitionRegexes = new string[]
			{
				".+transition_out"
			};

			// Token: 0x040023D9 RID: 9177
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public string[] excludeEquipRuneRegexes = new string[]
			{
				"s8$",
				"s8_nft$",
				"s8_nondec$"
			};

			// Token: 0x040023DA RID: 9178
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public string[] excludeEquipCharmRegexes = new string[]
			{
				"s8$",
				"s8_nft$",
				"s8_nondec$"
			};

			// Token: 0x040023DB RID: 9179
			public bool enableCardSkin = true;

			// Token: 0x040023DC RID: 9180
			public bool enableCraftingAnim = true;

			// Token: 0x040023DD RID: 9181
			public bool enableUpgradeRCVfx = true;

			// Token: 0x040023DE RID: 9182
			public bool pitySlider = true;

			// Token: 0x040023DF RID: 9183
			public int bodyPotentialPoint = 3;

			// Token: 0x040023E0 RID: 9184
			public int frcFetchTimeSpan = 43200;

			// Token: 0x040023E1 RID: 9185
			public bool confirmDownload;

			// Token: 0x040023E2 RID: 9186
			public bool unlockAllFeatures = true;

			// Token: 0x040023E3 RID: 9187
			public bool enableTeamGuide = true;

			// Token: 0x040023E4 RID: 9188
			public bool lockRoguelike = true;

			// Token: 0x040023E5 RID: 9189
			public bool enableLevelProgression = true;

			// Token: 0x040023E6 RID: 9190
			public bool enableShop = true;

			// Token: 0x040023E7 RID: 9191
			public bool enableEvolutionNFT = true;

			// Token: 0x040023E8 RID: 9192
			public bool enableNewRewardLogic = true;

			// Token: 0x040023E9 RID: 9193
			public bool enableJugglingPolicy;

			// Token: 0x040023EA RID: 9194
			public bool enableBattleHistoryV2 = true;

			// Token: 0x040023EB RID: 9195
			public float searchFriendInterval = 0.5f;

			// Token: 0x040023EC RID: 9196
			public bool tooltipStickToEdgeForPC;

			// Token: 0x040023ED RID: 9197
			public string[] preloadAssets = new string[0];

			// Token: 0x040023EE RID: 9198
			public bool enableMailClaimAll;

			// Token: 0x040023EF RID: 9199
			public int maxOpenSelectionQuantity = 50;

			// Token: 0x040023F0 RID: 9200
			public int maxOpenRandomQuantity = 50;

			// Token: 0x040023F1 RID: 9201
			public float delayPerMaterialConversionRequest = 1f;

			// Token: 0x040023F2 RID: 9202
			public string evolveMaterialConvertBoxId = "selection_class_material_01";

			// Token: 0x040023F3 RID: 9203
			public bool showIDFAConsent;

			// Token: 0x040023F4 RID: 9204
			public bool enableEvolutionMaterialConversion = true;

			// Token: 0x040023F5 RID: 9205
			public bool enableUpgradeButtonInRuneView = true;

			// Token: 0x040023F6 RID: 9206
			public bool enableUglyBGOverlayInRuneUpgrade = true;

			// Token: 0x040023F7 RID: 9207
			public int maxUpgradedRune = 20;

			// Token: 0x040023F8 RID: 9208
			public bool showMultipleAddressInProfile = true;

			// Token: 0x040023F9 RID: 9209
			public bool enableBuyMultipleItemsInShop = true;

			// Token: 0x040023FA RID: 9210
			public int maxItemPurchaseShop = int.MaxValue;

			// Token: 0x040023FB RID: 9211
			public float checkinPointWarningPercent = 0.9f;

			// Token: 0x040023FC RID: 9212
			public bool enableMorphOption = true;

			// Token: 0x040023FD RID: 9213
			public long morphPermissionFetchTime = 120L;

			// Token: 0x040023FE RID: 9214
			public string morphErrorNotAllowed = "ERR_MORPH_IS_NOT_ALLOWED";

			// Token: 0x040023FF RID: 9215
			public string originsShop = "Panel:ShopView:origins_minishop";

			// Token: 0x04002400 RID: 9216
			public string shopCheckinTabId = "mini_shop_check_in";
		}

		// Token: 0x02000966 RID: 2406
		public class Accessory
		{
			// Token: 0x04002401 RID: 9217
			public bool enable = true;

			// Token: 0x04002402 RID: 9218
			public bool showAtHome = true;

			// Token: 0x04002403 RID: 9219
			public bool showAtAxieDetail = true;

			// Token: 0x04002404 RID: 9220
			public bool showAtBattleGround = true;

			// Token: 0x04002405 RID: 9221
			public bool showAtFighterDetail = true;

			// Token: 0x04002406 RID: 9222
			public float ingameDefaultScale = 0.25f;
		}

		// Token: 0x02000967 RID: 2407
		public class Analytic
		{
			// Token: 0x04002407 RID: 9223
			public string postUrl;

			// Token: 0x04002408 RID: 9224
			public string apiKey;

			// Token: 0x04002409 RID: 9225
			public int requestInterval = 10;

			// Token: 0x0400240A RID: 9226
			public int retryNumber = 3;

			// Token: 0x0400240B RID: 9227
			public int eventPerRequest = 300;

			// Token: 0x0400240C RID: 9228
			public int trackMouseInterval = 1;

			// Token: 0x0400240D RID: 9229
			public int sendMouseInterval = 60;

			// Token: 0x0400240E RID: 9230
			public int screenNormalizeScale = 1000;

			// Token: 0x0400240F RID: 9231
			public bool logButtonClick = true;

			// Token: 0x04002410 RID: 9232
			public bool hashAddress;

			// Token: 0x04002411 RID: 9233
			public bool enableBacktraceFixer = true;

			// Token: 0x04002412 RID: 9234
			public int maxLocalEventCount = 1500;

			// Token: 0x04002413 RID: 9235
			public Dictionary<string, string> customFields = new Dictionary<string, string>();

			// Token: 0x04002414 RID: 9236
			public bool trackApi = true;

			// Token: 0x04002415 RID: 9237
			public bool trackApiError = true;

			// Token: 0x04002416 RID: 9238
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<HttpMethod> trackApiMethods = new List<HttpMethod>
			{
				HttpMethod.Post,
				HttpMethod.Delete,
				HttpMethod.Patch,
				HttpMethod.Put
			};

			// Token: 0x04002417 RID: 9239
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<string> ignoreApiRoots = new List<string>
			{
				"https://athena-staging.skymavis.one",
				"https://tracking-staging.skymavis.one",
				"https://testnet-graphql.skymavis.one",
				"https://mercury-stag.skymavis.one",
				"https://contest-api-stag.skymavis.one",
				"https://athena.skymavis.com",
				"https://x.skymavis.com",
				"https://graphql-gateway.axieinfinity.com",
				"https://mercury-api.skymavis.com",
				"https://contest-api.skymavis.com"
			};

			// Token: 0x04002418 RID: 9240
			public bool trackWebsocket = true;

			// Token: 0x04002419 RID: 9241
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<RequestMessageType> ignoreSocketEvents = new List<RequestMessageType>
			{
				RequestMessageType.none,
				RequestMessageType.authenticate,
				RequestMessageType.ping,
				RequestMessageType.get_action_logs,
				RequestMessageType.get_battle_state,
				RequestMessageType.get_initiate_log,
				RequestMessageType.cheat_result
			};
		}

		// Token: 0x02000968 RID: 2408
		public class BattleSpeed
		{
			// Token: 0x0400241A RID: 9242
			public bool useScaledTime = true;

			// Token: 0x0400241B RID: 9243
			public float meleeDistance = 1.9f;

			// Token: 0x0400241C RID: 9244
			public float fighterMove = 0.75f;

			// Token: 0x0400241D RID: 9245
			public float liveActionDelay = 1f;

			// Token: 0x0400241E RID: 9246
			public float replayActionDelay = 1.8f;

			// Token: 0x0400241F RID: 9247
			public float cardDrawMin = 0.15f;

			// Token: 0x04002420 RID: 9248
			public float cardPlayMin = 0.5f;

			// Token: 0x04002421 RID: 9249
			public float newCardDuration = 0.25f;

			// Token: 0x04002422 RID: 9250
			public float bloodmoonDuration = 0.25f;

			// Token: 0x04002423 RID: 9251
			public Env.BattleSpeed.CardAddition cardAddition = new Env.BattleSpeed.CardAddition();

			// Token: 0x04002424 RID: 9252
			public Env.BattleSpeed.DestroyCard destroyCard = new Env.BattleSpeed.DestroyCard();

			// Token: 0x04002425 RID: 9253
			public float enegyGain = 0.85f;

			// Token: 0x04002426 RID: 9254
			public float pileMove = 0.75f;

			// Token: 0x04002427 RID: 9255
			public float powerCastWait = 0.6f;

			// Token: 0x04002428 RID: 9256
			public float skillCastWait = 0.6f;

			// Token: 0x04002429 RID: 9257
			public float endturnWait = 0.5f;

			// Token: 0x02000969 RID: 2409
			public class CardAddition
			{
				// Token: 0x0400242A RID: 9258
				public float delayToHand = 0.2f;

				// Token: 0x0400242B RID: 9259
				public float delayToOther = 1.6f;

				// Token: 0x0400242C RID: 9260
				public float moveToCenter = 0.3f;

				// Token: 0x0400242D RID: 9261
				public float idleInCenter = 1f;

				// Token: 0x0400242E RID: 9262
				public float moveToHide = 1.5f;
			}

			// Token: 0x0200096A RID: 2410
			public class DestroyCard
			{
				// Token: 0x0400242F RID: 9263
				public float waitDrawCardToHand = 0.5f;

				// Token: 0x04002430 RID: 9264
				public float waitParticle = 0.2f;
			}
		}

		// Token: 0x0200096B RID: 2411
		public class Battle
		{
			// Token: 0x04002431 RID: 9265
			public float handPaddingStep = 8.5f;

			// Token: 0x04002432 RID: 9266
			public bool showWaitReady = true;

			// Token: 0x04002433 RID: 9267
			public int waitReadyTimeout = 60;

			// Token: 0x04002434 RID: 9268
			public int waitReadyDelay = 2;

			// Token: 0x04002435 RID: 9269
			public bool showRuneAsStatus = true;

			// Token: 0x04002436 RID: 9270
			public bool showAllSoloRunes;

			// Token: 0x04002437 RID: 9271
			public string solo = "Solo";

			// Token: 0x04002438 RID: 9272
			public bool soloUseMasterId = true;

			// Token: 0x04002439 RID: 9273
			public int starPerPoint = 10;

			// Token: 0x0400243A RID: 9274
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<DynamicActionInfo> dynamicActions = new List<DynamicActionInfo>();

			// Token: 0x0400243B RID: 9275
			public int turnsPerRound = 2;

			// Token: 0x0400243C RID: 9276
			public bool shortcutKeys = true;

			// Token: 0x0400243D RID: 9277
			public bool chatEnable;

			// Token: 0x0400243E RID: 9278
			public bool rpsName = true;

			// Token: 0x0400243F RID: 9279
			public bool stopCoroutine = true;

			// Token: 0x04002440 RID: 9280
			public bool showSuggestionImproveTeam;

			// Token: 0x04002441 RID: 9281
			public bool enableAttributeVFX = true;

			// Token: 0x04002442 RID: 9282
			public bool enableShowNoticeLiveView;

			// Token: 0x04002443 RID: 9283
			public bool showShareLiveViewButton;

			// Token: 0x04002444 RID: 9284
			public bool fixAO1906 = true;

			// Token: 0x04002445 RID: 9285
			public bool enableSortKeepCardsFollowHand = true;

			// Token: 0x04002446 RID: 9286
			public bool useNewPointerLogic = true;

			// Token: 0x04002447 RID: 9287
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<string> blitzStatuses = new List<string>
			{
				"HeatWave",
				"BeachBall",
				"CoolRain",
				"SummerBreeze"
			};

			// Token: 0x04002448 RID: 9288
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<string> particles = new List<string>
			{
				"WindlinesStormy"
			};

			// Token: 0x04002449 RID: 9289
			public bool whpEnable = true;

			// Token: 0x0400244A RID: 9290
			public List<string> whpIgnoreBattleTypes = new List<string>
			{
				"sandbox"
			};

			// Token: 0x0400244B RID: 9291
			public bool whpShowNumber;

			// Token: 0x0400244C RID: 9292
			public List<LiveMode> whpLiveModes = new List<LiveMode>
			{
				LiveMode.Live,
				LiveMode.LiveView,
				LiveMode.Replay
			};

			// Token: 0x0400244D RID: 9293
			public Env.SurrenderWarning surrenderWarning = new Env.SurrenderWarning();

			// Token: 0x0400244E RID: 9294
			public Env.Battlefield battlefield = new Env.Battlefield();
		}

		// Token: 0x0200096C RID: 2412
		public class Battlefield
		{
			// Token: 0x0400244F RID: 9295
			public int offsetY;

			// Token: 0x04002450 RID: 9296
			public int teamSpace = 236;

			// Token: 0x04002451 RID: 9297
			public int paddingY = 75;

			// Token: 0x04002452 RID: 9298
			public int paddingX = 78;
		}

		// Token: 0x0200096D RID: 2413
		public class SurrenderWarning
		{
			// Token: 0x04002453 RID: 9299
			public List<string> ignoreModes = new List<string>
			{
				"tutorial_pve",
				"pve"
			};

			// Token: 0x04002454 RID: 9300
			public float teamHp = 0.25f;

			// Token: 0x04002455 RID: 9301
			public int turnNo = 10;

			// Token: 0x04002456 RID: 9302
			public int playedCardNo = 5;

			// Token: 0x04002457 RID: 9303
			public bool vsBot = true;

			// Token: 0x04002458 RID: 9304
			public bool alwaysWarn;
		}

		// Token: 0x0200096E RID: 2414
		public class GameLogic
		{
			// Token: 0x04002459 RID: 9305
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<string> sequencyActionCards = new List<string>
			{
				"bird-horn-10"
			};

			// Token: 0x0400245A RID: 9306
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<string> sequencySlowActions = new List<string>
			{
				"CardMove",
				"CardAddition",
				"Summoning"
			};

			// Token: 0x0400245B RID: 9307
			public int sequencySlowActionsMin = 3;
		}

		// Token: 0x0200096F RID: 2415
		public class ErrorCode
		{
			// Token: 0x0400245C RID: 9308
			public int require2FA = 400025;
		}

		// Token: 0x02000970 RID: 2416
		public class LoginCaptcha
		{
			// Token: 0x0400245D RID: 9309
			public string appKey = "5a0eb357-db13-4911-a810-c1914c17bc6f";

			// Token: 0x0400245E RID: 9310
			public bool enable = true;

			// Token: 0x0400245F RID: 9311
			public string host = "https://x.skymavis.com";

			// Token: 0x04002460 RID: 9312
			public int rotateStep = 30;
		}

		// Token: 0x02000971 RID: 2417
		public class FeatureSetting
		{
			// Token: 0x060062B9 RID: 25273 RVA: 0x000C3634 File Offset: 0x000C1834
			public bool IsHidden(string featureId)
			{
				return this.hideTags.Contains(featureId);
			}

			// Token: 0x060062BA RID: 25274 RVA: 0x000C3642 File Offset: 0x000C1842
			public bool IsDisabledAPI(FluxActions.Type type)
			{
				return this.disableAPIs.Contains(type);
			}

			// Token: 0x04002461 RID: 9313
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<string> hideTags = new List<string>
			{
				"pvp_tutorial",
				"axie_detail_tutorial",
				"crafting_tutorial",
				"my_team_tutorial",
				"feature_sync_axie_tutorial",
				"feature_my_team_tutorial",
				"feature_crafting_tutorial",
				"feature_pvp_practice_tutorial",
				"feature_afk_reward_tutorial",
				"feature_charm_tutorial",
				"feature_rune_tutorial",
				"feature_pve_tutorial"
			};

			// Token: 0x04002462 RID: 9314
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<FluxActions.Type> disableAPIs = new List<FluxActions.Type>
			{
				FluxActions.Type.GetUserChapters,
				FluxActions.Type.GetUserNodes
			};
		}

		// Token: 0x02000972 RID: 2418
		public class Mission
		{
			// Token: 0x060062BC RID: 25276 RVA: 0x000C3710 File Offset: 0x000C1910
			public string GetSpritePointName(string missionType)
			{
				string result;
				if (this.spritePointNames.TryGetValue(missionType, out result))
				{
					return result;
				}
				return this.defaultSpritePointNames;
			}

			// Token: 0x04002463 RID: 9315
			public string domainUrl;

			// Token: 0x04002464 RID: 9316
			public Color colorBonusBorder = new Color(1f, 0.607f, 0f);

			// Token: 0x04002465 RID: 9317
			public bool enableMissionClaimAll = true;

			// Token: 0x04002466 RID: 9318
			public bool enableMilestoneClaimAll = true;

			// Token: 0x04002467 RID: 9319
			public bool useMinMaxQuantity = true;

			// Token: 0x04002468 RID: 9320
			public bool useMissionTypeFromNotification = true;

			// Token: 0x04002469 RID: 9321
			public long secondToReloadData = 1800L;

			// Token: 0x0400246A RID: 9322
			public Env.HomeBanner bannerInfoV2 = new Env.HomeBanner
			{
				id = "mission",
				enable = true,
				showTime = 9999,
				backgroundImage = "general/banner-event",
				mainImage = "general/icon-mission",
				title1 = "Mission/mission",
				actionType = Env.HomeBanner.ActionType.GotoPath,
				actionData = "Panel:Mission/MissionHubV2"
			};

			// Token: 0x0400246B RID: 9323
			public string defaultSpritePointNames = "general/mission_point_red";

			// Token: 0x0400246C RID: 9324
			public Dictionary<string, string> spritePointNames = new Dictionary<string, string>
			{
				{
					"daily",
					"general/mission_point_green"
				},
				{
					"weekly",
					"general/mission_point_blue"
				}
			};

			// Token: 0x0400246D RID: 9325
			public Dictionary<string, string> customActionSpriteNames = new Dictionary<string, string>
			{
				{
					"battle",
					"general/mission_icon_battle"
				},
				{
					"craft",
					"general/mission_icon_craft"
				},
				{
					".*",
					"general/mission_icon_action"
				}
			};

			// Token: 0x0400246E RID: 9326
			public string fallbackActionSpriteName = "general/mission_icon_action";

			// Token: 0x0400246F RID: 9327
			public string actionSprNameClaim = "general/mission_icon_gift";

			// Token: 0x04002470 RID: 9328
			public string actionSprNameCompleted = "general/mission_icon_tick";
		}

		// Token: 0x02000973 RID: 2419
		public class CurrencyStore
		{
			// Token: 0x04002471 RID: 9329
			public string itemId;

			// Token: 0x04002472 RID: 9330
			public string uri;
		}

		// Token: 0x02000974 RID: 2420
		public class InjectMail
		{
			// Token: 0x04002473 RID: 9331
			[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
			public List<Env.InjectMail.MailData> mails = new List<Env.InjectMail.MailData>();

			// Token: 0x04002474 RID: 9332
			public string keyConvertItemFrom = "FROM_ITEMS";

			// Token: 0x04002475 RID: 9333
			public string keyEraTopRank = "ERA_TOP_RANK";

			// Token: 0x02000975 RID: 2421
			public class MailData
			{
				// Token: 0x1700112F RID: 4399
				// (get) Token: 0x060062C0 RID: 25280 RVA: 0x000C38A3 File Offset: 0x000C1AA3
				public long id
				{
					get
					{
						return -this.expiresAt;
					}
				}

				// Token: 0x060062C1 RID: 25281 RVA: 0x000C38AC File Offset: 0x000C1AAC
				public bool isValid()
				{
					return this.startAt >= 0L && this.expiresAt > 0L && !string.IsNullOrEmpty(this.sender) && !string.IsNullOrEmpty(this.title) && !string.IsNullOrEmpty(this.content) && this.startAt <= DateTime.UtcNow.ToUnixTimeS() && this.expiresAt > DateTime.UtcNow.ToUnixTimeS();
				}

				// Token: 0x04002476 RID: 9334
				public long startAt;

				// Token: 0x04002477 RID: 9335
				public long expiresAt;

				// Token: 0x04002478 RID: 9336
				public string sender;

				// Token: 0x04002479 RID: 9337
				public string title;

				// Token: 0x0400247A RID: 9338
				public string content;
			}
		}
	}
}
