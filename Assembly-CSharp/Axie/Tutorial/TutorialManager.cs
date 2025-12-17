using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Origin.State;
using Steit.Builtins;
using Steit.Collections;
using Steit.State;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Axie.Tutorial
{
	// Token: 0x02001274 RID: 4724
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class TutorialManager : UnitySingleton<TutorialManager>
	{
		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x06008B5D RID: 35677 RVA: 0x00147CC6 File Offset: 0x00145EC6
		public TutorialConfig currentConfig
		{
			get
			{
				TutorialInfo tutorialInfo = this.currentInfo;
				if (tutorialInfo == null)
				{
					return null;
				}
				return tutorialInfo.GetConfig();
			}
		}

		// Token: 0x170017E4 RID: 6116
		// (get) Token: 0x06008B5E RID: 35678 RVA: 0x00147CDC File Offset: 0x00145EDC
		public static bool isPlaying
		{
			get
			{
				return UnitySingleton<TutorialManager>.instance != null && UnitySingleton<TutorialManager>.instance.currentConfig != null && UnitySingleton<TutorialManager>.instance.currentIndex >= 0 && UnitySingleton<TutorialManager>.instance.currentIndex < UnitySingleton<TutorialManager>.instance.currentConfig.steps.Count;
			}
		}

		// Token: 0x06008B5F RID: 35679 RVA: 0x00147D31 File Offset: 0x00145F31
		private IEnumerator Initialize()
		{
			WaitForSeconds wait = new WaitForSeconds(0.2f);
			while (this.tutorialView == null)
			{
				if (this.tutorialView == null)
				{
					this.tutorialView = UnityEngine.Object.FindObjectsOfType<TutorialView>(true).FirstOrDefault<TutorialView>();
				}
				if (this.tutorialView == null)
				{
					TutorialView original = Resources.Load<TutorialView>("Prefabs/Tutorial/Tutorial");
					this.tutorialView = UnityEngine.Object.Instantiate<TutorialView>(original, Vector3.zero, Quaternion.identity);
				}
				yield return wait;
			}
			yield break;
		}

		// Token: 0x06008B60 RID: 35680 RVA: 0x00147D40 File Offset: 0x00145F40
		public virtual IEnumerator Start()
		{
			yield return this.Initialize();
			UIManager.onUIVisibleChanged.AddListener(new UnityAction<BaseLayerView, BaseUIView, UIMotion>(this.OnUIChange));
			SceneManager.sceneLoaded += this.OnSceneLoaded;
			this.tutorialView.OnFinish.AddListener(new UnityAction<TutorialStep, GameObject>(this.OnStepFinished));
			yield break;
		}

		// Token: 0x06008B61 RID: 35681 RVA: 0x00147D50 File Offset: 0x00145F50
		public virtual void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			UIManager.onUIVisibleChanged.RemoveListener(new UnityAction<BaseLayerView, BaseUIView, UIMotion>(this.OnUIChange));
			SceneManager.sceneLoaded -= this.OnSceneLoaded;
			if (this.tutorialView != null)
			{
				this.tutorialView.OnFinish.RemoveListener(new UnityAction<TutorialStep, GameObject>(this.OnStepFinished));
			}
		}

		// Token: 0x06008B62 RID: 35682 RVA: 0x00147DBC File Offset: 0x00145FBC
		public void StartTutorial(TutorialInfo info, bool onlyReuiredSteps)
		{
			this.currentInfo = info;
			if (onlyReuiredSteps)
			{
				TutorialConfig currentConfig = this.currentConfig;
				if (currentConfig == null || !currentConfig.hidePopupsOnStart)
				{
					goto IL_28;
				}
			}
			UnitySingleton<UIManager>.instance.HideAll(LayerType.Popup, true);
			IL_28:
			this.requiredStepsOnly = onlyReuiredSteps;
			this.currentIndex = TutorialManager.GetNextIndex(this.currentConfig.steps, this.requiredStepsOnly, -1);
			if (this.currentIndex >= 0)
			{
				this.OnUIChange(null, null, UIMotion.Shown);
			}
			else
			{
				this.currentInfo = null;
			}
			SignalHub.Emit<TutorialStatusSignal>(new TutorialStatusSignal());
		}

		// Token: 0x06008B63 RID: 35683 RVA: 0x00147E3A File Offset: 0x0014603A
		public virtual void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
		{
			this.OnUIChange(null, null, UIMotion.Shown);
		}

		// Token: 0x06008B64 RID: 35684 RVA: 0x00147E48 File Offset: 0x00146048
		public virtual void OnUIChange(BaseLayerView _, BaseUIView __, UIMotion ___)
		{
			if (!TutorialManager.isPlaying)
			{
				return;
			}
			GameObject currentUI = TutorialManager.GetCurrentUI();
			if (currentUI != null)
			{
				string a = currentUI.name.Replace("(Clone)", string.Empty).Trim();
				if (a == "Story" || a == "SystemLoadingCircle")
				{
					return;
				}
			}
			this.currentRoot = TutorialManager.GetCurrentUI();
			if (this.tutorialView.isShown)
			{
				this.tutorialView.Finish();
			}
			if (!this.tutorialView.isShown)
			{
				this.CheckTriggerStep(this.currentRoot);
			}
		}

		// Token: 0x06008B65 RID: 35685 RVA: 0x00147EE0 File Offset: 0x001460E0
		public virtual void CheckTriggerStep(GameObject root)
		{
			if (this.currentConfig == null || root == null)
			{
				return;
			}
			string a = root.name.Replace("(Clone)", string.Empty).Trim();
			TutorialStep tutorialStep = this.currentConfig.steps.SafeGet(this.currentIndex);
			if (tutorialStep != null && a == tutorialStep.page)
			{
				this.ShowStep(tutorialStep, root);
			}
		}

		// Token: 0x06008B66 RID: 35686 RVA: 0x00147F4C File Offset: 0x0014614C
		public virtual void OnStepFinished(TutorialStep step, GameObject root)
		{
			if (this.currentConfig == null)
			{
				return;
			}
			this.currentIndex = TutorialManager.GetNextIndex(this.currentConfig.steps, this.requiredStepsOnly, this.currentIndex);
			if (this.currentIndex < 0)
			{
				this.Internal_CompleteTutorial(false, this.requiredStepsOnly);
				return;
			}
			if (this.currentRoot == root)
			{
				this.CheckTriggerStep(this.currentRoot);
			}
		}

		// Token: 0x06008B67 RID: 35687 RVA: 0x00147FB5 File Offset: 0x001461B5
		public virtual void ShowStep(TutorialStep step, GameObject root)
		{
			this.tutorialView.ShowStep(step, root, delegate
			{
				this.Internal_CompleteTutorial(true, this.requiredStepsOnly);
			});
		}

		// Token: 0x06008B68 RID: 35688 RVA: 0x00147FD0 File Offset: 0x001461D0
		private void Internal_CompleteTutorial(bool isSkip, bool isReplay)
		{
			if (this.currentInfo == null)
			{
				return;
			}
			if (this.currentInfo.GetConfig().sendComplete)
			{
				TutorialManager.CompleteTutorial(this.currentInfo.id, isSkip, true, null);
			}
			this.currentInfo = null;
			this.currentIndex = -1;
		}

		// Token: 0x06008B69 RID: 35689 RVA: 0x00148010 File Offset: 0x00146210
		[Button]
		public static void CompleteTutorial(string tutorialId, bool isSkip, bool showRewards = true, Action<List<UserItem>> callback = null)
		{
			bool flag = false;
			TutorialInfo tutorialInfo = Locator<DataSystem>.Instance.Get<TutorialInfos>(null).Get(tutorialId);
			if (tutorialInfo != null)
			{
				UserItem userItem = GameServerAPI.UserItems.Find(tutorialInfo.itemId);
				if (userItem != null && userItem.quantity > 1)
				{
					flag = true;
				}
				if (!flag)
				{
					FluxAction fluxAction = FluxActions.CompleteTutorial(tutorialInfo.itemId);
					fluxAction.showRewards = showRewards;
					UserDataReducer.FetchAndMonitor(fluxAction, delegate(List<UserItem> list)
					{
						Action<List<UserItem>> callback4 = callback;
						if (callback4 == null)
						{
							return;
						}
						callback4(list);
					});
				}
				else
				{
					Action<List<UserItem>> callback2 = callback;
					if (callback2 != null)
					{
						callback2(null);
					}
				}
				ClientData.Progression.tutorial = 2;
				ClientData.CheckSave();
				SignalHub.Emit<TutorialStatusSignal>(new TutorialStatusSignal());
				SignalHub.Emit<TutorialCompleteSignal>(new TutorialCompleteSignal
				{
					tutorialId = tutorialId,
					isReplay = flag,
					isSkip = isSkip
				});
				return;
			}
			Action<List<UserItem>> callback3 = callback;
			if (callback3 == null)
			{
				return;
			}
			callback3(null);
		}

		// Token: 0x06008B6A RID: 35690 RVA: 0x001480E9 File Offset: 0x001462E9
		public static TutorialInfo FirstTutorial()
		{
			return Locator<DataSystem>.Instance.Get<TutorialInfos>(null).FirstOrDefault((TutorialInfo x) => string.IsNullOrEmpty(x.itemId));
		}

		// Token: 0x06008B6B RID: 35691 RVA: 0x0014811C File Offset: 0x0014631C
		public static int GetNextIndex(IReadOnlyList<TutorialStep> steps, bool require, int currentIndex)
		{
			if (require)
			{
				for (int i = currentIndex + 1; i < steps.Count; i++)
				{
					if (steps[i].require)
					{
						return i;
					}
				}
				return -1;
			}
			if (currentIndex + 1 >= steps.Count)
			{
				return -1;
			}
			return currentIndex + 1;
		}

		// Token: 0x06008B6C RID: 35692 RVA: 0x00148164 File Offset: 0x00146364
		public static GameObject GetCurrentUI()
		{
			if (!UnitySingleton<UIManager>.InstanceExists)
			{
				return null;
			}
			foreach (LayerType layer in Enum.GetValues(typeof(LayerType)).Cast<LayerType>().Reverse<LayerType>())
			{
				BaseUIView topView = UnitySingleton<UIManager>.instance.GetTopView(layer);
				if (topView != null && topView.Active)
				{
					return topView.gameObject;
				}
			}
			return null;
		}

		// Token: 0x06008B6D RID: 35693 RVA: 0x001481F0 File Offset: 0x001463F0
		public static void TrackTutorial(string id)
		{
			SignalHub.Emit<ABTestingStartSignal>(new ABTestingStartSignal
			{
				feature = "first_tutorial",
				scenarioId = id
			});
		}

		// Token: 0x06008B6E RID: 35694 RVA: 0x00148210 File Offset: 0x00146410
		public static void StartTutorialFromReplay(string battleType, string fileReplay)
		{
			SignalHub.Emit<ABTestingStartSignal>(new ABTestingStartSignal
			{
				feature = "first_tutorial",
				scenarioId = battleType
			});
			string url = System.IO.Path.Combine(HttpConstants.Current.assetUrl, fileReplay);
			Runner.StartCoroutine(AssetFetcher.CreateFileBinaryRequestWithCache(url, false, delegate(ErrorMessage errMsg, byte[] bytes)
			{
				if (errMsg == null && bytes != null)
				{
					TutorialManager.PrepareReplay(battleType, bytes);
					return;
				}
				Debug.LogError("File not found: " + url);
			}), null);
		}

		// Token: 0x06008B6F RID: 35695 RVA: 0x00148280 File Offset: 0x00146480
		[UsedImplicitly]
		public static void PrepareReplay(string battleType, byte[] log)
		{
			BattleLog battleLog = BattleLog.Create(log);
			battleLog.InitiateLog.BattleInfo.BattleType = battleType;
			BattleTutorialConfig tutorialConfig = BattleTutorialManager.GetTutorialConfig(battleType, 0);
			TutorialManager.CheatBattleLog(battleLog, tutorialConfig);
			BattleHistoryInfo battleHistoryInfo = BattleReplayController.CreateHistoryInfo<BattleHistoryInfo>(battleLog.InitiateLog);
			battleHistoryInfo.PreprocessFighters();
			battleHistoryInfo.CacheFighterGenes();
			CardBattleReplayStage cardBattleReplayStage = CardBattleReplayStage.Create(battleLog, battleHistoryInfo);
			UnitySingleton<StageManager>.instance.ClearAllStage();
			UnitySingleton<StageManager>.instance.PushStage(cardBattleReplayStage);
			BattleData.instance.SetLiveMode(LiveMode.Live).Save();
			MatchMaker.Replay(cardBattleReplayStage);
		}

		// Token: 0x06008B70 RID: 35696 RVA: 0x00148300 File Offset: 0x00146500
		private static void CheatBattleLog(BattleLog replay, BattleTutorialConfig config)
		{
			PlayerState playerState = replay.InitiateLog.Players[0];
			playerState.Info.Name = GameServerAPI.ProfileState.name;
			playerState.Info.UserId = GameServerAPI.ProfileState.userID;
			replay.InitiateLog.Players[1].Info.UserId = "I am bot";
			StateProcessor<Origin.State.Action>.ProcessRaw(replay.InitiateLog, new Vector<LogEntry>(null, config.preLogEntries));
			foreach (BattleTutorialConfig.InjectAction injectAction in config.injectActions)
			{
				foreach (ActionMessage actionMessage in replay.ActionLogs)
				{
					if ((ulong)actionMessage.Index == (ulong)((long)injectAction.messageIndex))
					{
						List<Origin.State.Action> list = actionMessage.Actions.ToList<Origin.State.Action>();
						if (list.Count < injectAction.actionIndex)
						{
							list.Add(injectAction.action);
						}
						else
						{
							list.Insert(injectAction.actionIndex, injectAction.action);
						}
						actionMessage.Actions = new Vector<Origin.State.Action>(null, list);
						break;
					}
				}
			}
		}

		// Token: 0x06008B71 RID: 35697 RVA: 0x0014845C File Offset: 0x0014665C
		private static void Preprocess_CheatBattleLog(BattleLog replay)
		{
			List<LogEntry> list = new List<LogEntry>
			{
				new LogEntry
				{
					Tag = 0U,
					Variant = new LogEntry.Update
					{
						FlattenPath = new Vector<uint>(null, new List<uint>
						{
							5U,
							1U,
							10U
						}),
						Value = new Bytes(null, new byte[1])
					}
				},
				new LogEntry
				{
					Tag = 0U,
					Variant = new LogEntry.Update
					{
						FlattenPath = new Vector<uint>(null, new List<uint>
						{
							5U,
							2U,
							10U
						}),
						Value = new Bytes(null, new byte[1])
					}
				}
			};
			File.WriteAllText("aaa/pre_log_entries.json", JsonConvert.SerializeObject(list, TutorialManager.actionSerializerSettings));
			StateProcessor<Origin.State.Action>.ProcessRaw(replay.InitiateLog, new Vector<LogEntry>(null, list));
			foreach (ActionMessage actionMessage in replay.ActionLogs.ToList<ActionMessage>())
			{
				List<Origin.State.Action> actions = actionMessage.GetActions();
				int num = actions.FindIndex((Origin.State.Action x) => x.CardPlayVariant != null);
				if (num >= 0)
				{
					Origin.State.Action.Summoning variant = new Origin.State.Action.Summoning
					{
						PlayerIndex = 0U,
						IsBlocked = false,
						TheSummoning = new Vector<Origin.State.Action>(null, new List<Origin.State.Action>
						{
							new Origin.State.Action
							{
								Tag = 0U,
								Variant = new Origin.State.Action.Raw
								{
									Entries = new Vector<LogEntry>(null, new List<LogEntry>
									{
										new LogEntry
										{
											Tag = 0U,
											Variant = new LogEntry.Update
											{
												FlattenPath = new Vector<uint>(null, new List<uint>
												{
													5U,
													1U,
													10U
												}),
												Value = new Bytes(null, new byte[]
												{
													1
												})
											}
										}
									})
								}
							}
						}),
						FighterIndex = Option<uint>.Some(null, 1U)
					};
					Origin.State.Action.Summoning variant2 = new Origin.State.Action.Summoning
					{
						PlayerIndex = 0U,
						IsBlocked = false,
						TheSummoning = new Vector<Origin.State.Action>(null, new List<Origin.State.Action>
						{
							new Origin.State.Action
							{
								Tag = 0U,
								Variant = new Origin.State.Action.Raw
								{
									Entries = new Vector<LogEntry>(null, new List<LogEntry>
									{
										new LogEntry
										{
											Tag = 0U,
											Variant = new LogEntry.Update
											{
												FlattenPath = new Vector<uint>(null, new List<uint>
												{
													5U,
													2U,
													10U
												}),
												Value = new Bytes(null, new byte[]
												{
													1
												})
											}
										}
									})
								}
							}
						}),
						FighterIndex = Option<uint>.Some(null, 2U)
					};
					Origin.State.Action action = new Origin.State.Action
					{
						Tag = 18U,
						Variant = variant2
					};
					actions.Insert(num + 1, action);
					Origin.State.Action action2 = new Origin.State.Action
					{
						Tag = 18U,
						Variant = variant
					};
					actions.Insert(num + 1, action2);
					File.WriteAllText("aaa/action_summon1.json", JsonConvert.SerializeObject(action2, TutorialManager.actionSerializerSettings));
					File.WriteAllText("aaa/action_summon2.json", JsonConvert.SerializeObject(action, TutorialManager.actionSerializerSettings));
					actionMessage.Actions = new Vector<Origin.State.Action>(null, actions);
					break;
				}
			}
		}

		// Token: 0x04004235 RID: 16949
		public TutorialView tutorialView;

		// Token: 0x04004236 RID: 16950
		public GameObject currentRoot;

		// Token: 0x04004237 RID: 16951
		public TutorialInfo currentInfo;

		// Token: 0x04004238 RID: 16952
		[HideInInspector]
		public int currentIndex = -1;

		// Token: 0x04004239 RID: 16953
		[HideInInspector]
		public bool requiredStepsOnly;

		// Token: 0x0400423A RID: 16954
		public static JsonSerializerSettings actionSerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.Auto
		};
	}
}
