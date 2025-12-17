using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using EasyButtons;
using Newtonsoft.Json;
using Origin.State;
using Steit.State.Event;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie.Tutorial
{
	// Token: 0x02001269 RID: 4713
	public class BattleTutorialManager : MonoBehaviour
	{
		// Token: 0x06008B0C RID: 35596 RVA: 0x001468CC File Offset: 0x00144ACC
		private void AutoEndTurn_OnStart()
		{
			this.cacheAutoEndturnDuration = HttpConstants.Current.common.autoEndturnDuration;
			HttpConstants.Current.common.autoEndturnDuration = 1f;
			this.autoEndturnCached = true;
		}

		// Token: 0x06008B0D RID: 35597 RVA: 0x001468FE File Offset: 0x00144AFE
		private void AutoEndTurn_OnDestroy()
		{
			if (this.autoEndturnCached)
			{
				HttpConstants.Current.common.autoEndturnDuration = this.cacheAutoEndturnDuration;
			}
		}

		// Token: 0x06008B0E RID: 35598 RVA: 0x00146920 File Offset: 0x00144B20
		private void Lock(Component root)
		{
			CanvasGroup canvasGroup = root.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = root.gameObject.AddComponent<CanvasGroup>();
				canvasGroup.interactable = false;
				this.recentAddedCanvasGroups.Add(canvasGroup);
				return;
			}
			if (canvasGroup.interactable)
			{
				canvasGroup.interactable = false;
				this.rencentLockedCanvasGroups.Add(canvasGroup);
			}
		}

		// Token: 0x06008B0F RID: 35599 RVA: 0x00146978 File Offset: 0x00144B78
		private void CommonInitialize()
		{
			foreach (string path in this.config.locks)
			{
				foreach (Transform root in TutorialView.FindChildAtPath(null, true, path, null))
				{
					this.Lock(root);
				}
			}
			base.StartCoroutine(this.DelayDisable());
		}

		// Token: 0x06008B10 RID: 35600 RVA: 0x00146A1C File Offset: 0x00144C1C
		private IEnumerator DelayDisable()
		{
			yield return null;
			using (List<string>.Enumerator enumerator = this.config.disables.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string path = enumerator.Current;
					foreach (Transform transform in TutorialView.FindChildAtPath(null, true, path, null))
					{
						transform.GetOrAddComponent<AlwaysChangeActive>().active = false;
						transform.gameObject.SafeActive(false);
					}
				}
				yield break;
			}
			yield break;
		}

		// Token: 0x06008B11 RID: 35601 RVA: 0x00146A2C File Offset: 0x00144C2C
		private void CommonClean()
		{
			foreach (CanvasGroup canvasGroup in this.rencentLockedCanvasGroups)
			{
				canvasGroup.interactable = true;
			}
			this.rencentLockedCanvasGroups.Clear();
			foreach (CanvasGroup obj in this.recentAddedCanvasGroups)
			{
				UnityEngine.Object.Destroy(obj);
			}
			this.recentAddedCanvasGroups.Clear();
		}

		// Token: 0x170017D4 RID: 6100
		// (get) Token: 0x06008B12 RID: 35602 RVA: 0x00146AD4 File Offset: 0x00144CD4
		public static bool isPlaying
		{
			get
			{
				return BattleTutorialManager.instance != null && !BattleTutorialManager.instance.steps.IsNullOrEmpty<TutorialStep>();
			}
		}

		// Token: 0x170017D5 RID: 6101
		// (get) Token: 0x06008B13 RID: 35603 RVA: 0x00146AF7 File Offset: 0x00144CF7
		private int actionIndex
		{
			get
			{
				Origin.State.Action action = this.action;
				if (action == null)
				{
					return this.battleState.startMessageIndex + 1;
				}
				return action.ActionIndex;
			}
		}

		// Token: 0x170017D6 RID: 6102
		// (get) Token: 0x06008B14 RID: 35604 RVA: 0x00146B16 File Offset: 0x00144D16
		private string actionName
		{
			get
			{
				Origin.State.Action action = this.action;
				if (action == null)
				{
					return null;
				}
				return action.Variant.GetType().Name.Replace("Variant", string.Empty);
			}
		}

		// Token: 0x06008B15 RID: 35605 RVA: 0x00146B42 File Offset: 0x00144D42
		private IEnumerator Start()
		{
			BattleGameInfo battleGameInfo = (BattleGameInfo)UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>().battleInfo;
			this.battleState = battleGameInfo.battleState;
			if (!battleGameInfo.battleType.Contains("tutorial"))
			{
				UnityEngine.Object.Destroy(this);
				yield break;
			}
			this.config = BattleTutorialManager.GetTutorialConfig(battleGameInfo.battleType, (int)this.battleState.PveNodeId.ValueOrDefault);
			if (this.config == null)
			{
				UnityEngine.Object.Destroy(this);
				yield break;
			}
			BattleTutorialManager.instance = this;
			this.steps = new Queue<TutorialStep>(this.config.steps);
			this.controller = UnityEngine.Object.FindObjectsOfType<BattleController>(true).First<BattleController>();
			this.tutorialView = UnityEngine.Object.FindObjectsOfType<TutorialView>(true).First<TutorialView>();
			if (this.tutorialView == null)
			{
				TutorialView original = Resources.Load<TutorialView>("Prefabs/Tutorial/Tutorial");
				this.tutorialView = UnityEngine.Object.Instantiate<TutorialView>(original, Vector3.zero, Quaternion.identity);
			}
			this.tutorialView.OnFinish.AddListener(new UnityAction<TutorialStep, GameObject>(this.OnStepFinished));
			this.tutorialView.OnFinish.RemoveListener(new UnityAction<TutorialStep, GameObject>(UnitySingleton<TutorialManager>.instance.OnStepFinished));
			ActionProcessor.BeforeProcessCheckers.Add(new Func<Origin.State.Action, bool>(this.BeforeProcessActionChecker));
			ActionProcessor.OnFinishActionRoot += this.OnActionRootFinished;
			ActionProcessor.OnStartActionRoot += this.OnStartActionRoot;
			UIManager.onUIVisibleChanged.RemoveListener(new UnityAction<BaseLayerView, BaseUIView, UIMotion>(UnitySingleton<TutorialManager>.instance.OnUIChange));
			UIManager.onUIVisibleChanged.AddListener(new UnityAction<BaseLayerView, BaseUIView, UIMotion>(this.OnUIChange));
			BattleState.OnTurnPlayerIndexUpdate += delegate(object _, FieldUpdateEventArgs<uint, BattleState> e)
			{
				if (e.NewValue != e.OldValue)
				{
					DelayRunner.RunNextFrame(new System.Action(this.OnTurnPlayerIndexUpdate));
				}
			};
			bool flag = false;
			if (battleGameInfo.battleType == "tutorial_pvp")
			{
				flag = GameServerAPI.UserItems.Items.Any((UserItem item) => item.itemID == "feature_pvp_practice_tutorial" && item.quantity > 1);
			}
			this.controller.tutorialTipView.Setup(this.config, flag);
			this.CommonInitialize();
			this.NotiStatus();
			this.AutoEndTurn_OnStart();
			BattleTutorialManager.nextTutorialData = ((this.config.nextTutorial != null) ? new BattleTutorialManager.NextTutorialData(this.config.nextTutorial, GameServerAPI.LoginState.userID, flag) : null);
			this.CheckTriggerNextStep();
			base.StartCoroutine(this.SetupButtonSkip());
			yield break;
		}

		// Token: 0x06008B16 RID: 35606 RVA: 0x00146B51 File Offset: 0x00144D51
		private IEnumerator SetupButtonSkip()
		{
			yield return new WaitForSeconds(2f);
			BattleTutorialTrigger battleTutorialTrigger = BattleTutorialTrigger.ShowSkip(this.steps.Any((TutorialStep x) => x.skip != null));
			FollowActive followActive = base.gameObject.AddComponent<FollowActive>();
			followActive.source = new FollowActive.SourceGroup
			{
				sourceObjects = new List<GameObject>
				{
					this.tutorialView.buttonSkip.gameObject
				}
			};
			followActive.reverseTargets = new List<GameObject>
			{
				battleTutorialTrigger.buttonSkip.gameObject
			};
			yield break;
		}

		// Token: 0x06008B17 RID: 35607 RVA: 0x00146B60 File Offset: 0x00144D60
		public static BattleTutorialConfig GetTutorialConfig(string battleType, int nodeId)
		{
			return BattleTutorialManager.GetTutorialConfig((battleType == "tutorial_pve") ? string.Format("battle_{0}_{1}", battleType, nodeId) : ("battle_" + battleType));
		}

		// Token: 0x06008B18 RID: 35608 RVA: 0x00146B94 File Offset: 0x00144D94
		public static BattleTutorialConfig GetTutorialConfig(string thisIdNotTutorialID)
		{
			DataSystem dataSystem = Locator<DataSystem>.Instance;
			string text = dataSystem.Get<RawTextInfos>(null).Get(thisIdNotTutorialID).text;
			if (!text.IsOk())
			{
				return null;
			}
			BattleTutorialConfig battleTutorialConfig = JsonConvert.DeserializeObject<BattleTutorialConfig>(text, TutorialManager.actionSerializerSettings);
			if (battleTutorialConfig == null)
			{
				return null;
			}
			TutorialInfo tutorialInfo = dataSystem.Get<TutorialInfos>(null).Get(battleTutorialConfig.tutorialId);
			battleTutorialConfig.Preprocess(tutorialInfo);
			return battleTutorialConfig;
		}

		// Token: 0x06008B19 RID: 35609 RVA: 0x00146BF0 File Offset: 0x00144DF0
		private void OnTurnPlayerIndexUpdate()
		{
			if (this.tutorialView.isShown && this.tutorialView.shownDuration > 0.3f)
			{
				this.tutorialView.Finish();
				return;
			}
			this.CheckTriggerNextStep();
		}

		// Token: 0x06008B1A RID: 35610 RVA: 0x00146C24 File Offset: 0x00144E24
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			ActionProcessor.BeforeProcessCheckers.Remove(new Func<Origin.State.Action, bool>(this.BeforeProcessActionChecker));
			ActionProcessor.OnFinishActionRoot -= this.OnActionRootFinished;
			ActionProcessor.OnStartActionRoot -= this.OnStartActionRoot;
			UIManager.onUIVisibleChanged.AddListener(new UnityAction<BaseLayerView, BaseUIView, UIMotion>(UnitySingleton<TutorialManager>.instance.OnUIChange));
			UIManager.onUIVisibleChanged.RemoveListener(new UnityAction<BaseLayerView, BaseUIView, UIMotion>(this.OnUIChange));
			if (this.tutorialView != null)
			{
				this.tutorialView.OnFinish.RemoveListener(new UnityAction<TutorialStep, GameObject>(this.OnStepFinished));
				this.tutorialView.OnFinish.AddListener(new UnityAction<TutorialStep, GameObject>(UnitySingleton<TutorialManager>.instance.OnStepFinished));
			}
			if (!this.steps.IsNullOrEmpty<TutorialStep>())
			{
				this.steps.Clear();
			}
			this.NotiStatus();
			this.AutoEndTurn_OnDestroy();
		}

		// Token: 0x06008B1B RID: 35611 RVA: 0x00146D14 File Offset: 0x00144F14
		private bool CheckTriggerNextStep()
		{
			TutorialStep matchedStep = this.GetMatchedStep();
			if (matchedStep != null)
			{
				if (this.tutorialView.isShown)
				{
					this.tutorialView.Finish();
				}
				GameObject root = TutorialManager.GetCurrentUI() ?? this.controller.gameObject;
				if (matchedStep.replay != null)
				{
					ReplayTutorialBattleProcessor replayTutorialBattleProcessor = this.controller.connection as ReplayTutorialBattleProcessor;
					if (replayTutorialBattleProcessor)
					{
						replayTutorialBattleProcessor.AddMessages(matchedStep.replay.preMessageIndex);
					}
				}
				this.tutorialView.ShowStep(matchedStep, root, new System.Action(this.OnSkip));
				this.controller.tutorialTipView.OnStepStart(matchedStep);
				return matchedStep.battle != null && !matchedStep.battle.pause;
			}
			this.PostCardBattleEvent(CardBattleEventID.UnblockTouch, "tutorial");
			return true;
		}

		// Token: 0x06008B1C RID: 35612 RVA: 0x00146DDE File Offset: 0x00144FDE
		[Button]
		public void OnSkip()
		{
			this.steps.Clear();
			this.tutorialView.Finish();
			this.OnCompleteTutorial();
			this.controller.OnGameOver();
		}

		// Token: 0x06008B1D RID: 35613 RVA: 0x00146E08 File Offset: 0x00145008
		private void OnUIChange(BaseLayerView _, BaseUIView __, UIMotion ___)
		{
			if (this.tutorialView.isShown)
			{
				if (this.tutorialView.shownDuration > 0.3f)
				{
					TutorialStep currentStep = this.tutorialView.currentStep;
					if (currentStep != null && currentStep.trackUI)
					{
						this.tutorialView.Finish();
						return;
					}
				}
			}
			else
			{
				this.CheckTriggerNextStep();
			}
		}

		// Token: 0x06008B1E RID: 35614 RVA: 0x00146E60 File Offset: 0x00145060
		private void OnStepFinished(TutorialStep step, GameObject root)
		{
			if (this.steps.Count == 0)
			{
				this.OnCompleteTutorial();
			}
			this.controller.tutorialTipView.OnStepFinish(step);
			if (step.replay != null)
			{
				ReplayTutorialBattleProcessor replayTutorialBattleProcessor = this.controller.connection as ReplayTutorialBattleProcessor;
				if (replayTutorialBattleProcessor)
				{
					replayTutorialBattleProcessor.AddMessages(step.replay.postMessageIndex);
				}
			}
			this.CheckTriggerNextStep();
		}

		// Token: 0x06008B1F RID: 35615 RVA: 0x00146ECC File Offset: 0x001450CC
		public void OnActionRootFinished(ActionProcessor processor)
		{
			if (processor.state.ActionIndex < this.actionIndex)
			{
				return;
			}
			if (processor.state.CardPlayVariant != null && (ulong)processor.state.CardPlayVariant.PlayerIndex == (ulong)((long)this.controller.mainViewTeam) && this.tutorialView.isShown && this.tutorialView.shownDuration > 0.3f)
			{
				this.tutorialView.Finish();
			}
			this.action = processor.state;
			this.actionTiming = ActionTiming.after;
			this.CheckTriggerNextStep();
		}

		// Token: 0x06008B20 RID: 35616 RVA: 0x00146F60 File Offset: 0x00145160
		private bool BeforeProcessActionChecker(Origin.State.Action theAction)
		{
			if (this.tutorialView.isShown)
			{
				if (this.tutorialView.currentStep.battle == null)
				{
					return false;
				}
				if (this.tutorialView.currentStep.battle.pause)
				{
					return false;
				}
			}
			this.action = theAction;
			this.actionTiming = ActionTiming.before;
			return this.CheckTriggerNextStep();
		}

		// Token: 0x06008B21 RID: 35617 RVA: 0x00146FBB File Offset: 0x001451BB
		private void OnStartActionRoot(ActionProcessor processor)
		{
			if (this.steps.Count == 0)
			{
				return;
			}
			this.PostCardBattleEvent(CardBattleEventID.BlockTouch, "tutorial");
		}

		// Token: 0x06008B22 RID: 35618 RVA: 0x00146FD8 File Offset: 0x001451D8
		private TutorialStep GetMatchedStep()
		{
			if (this.steps.Count == 0)
			{
				return null;
			}
			TutorialStep tutorialStep = this.steps.Peek();
			string b = (TutorialManager.GetCurrentUI() ?? this.controller.gameObject).name.Replace("(Clone)", string.Empty).Trim();
			if (tutorialStep == this.tutorialView.currentStep)
			{
				return null;
			}
			if (tutorialStep.page != b)
			{
				return null;
			}
			if (tutorialStep.battle == null)
			{
				return this.steps.Dequeue();
			}
			if (tutorialStep.battle.actionIndex > -1 && tutorialStep.battle.actionIndex != this.actionIndex)
			{
				return null;
			}
			if (!string.IsNullOrEmpty(tutorialStep.battle.actionName) && tutorialStep.battle.actionName != this.actionName)
			{
				return null;
			}
			if (tutorialStep.battle.turnNumber > -1 && (long)tutorialStep.battle.turnNumber != (long)((ulong)this.battleState.TurnNumber))
			{
				return null;
			}
			if (tutorialStep.battle.turnPlayerIndex > -1 && (long)tutorialStep.battle.turnPlayerIndex != (long)((ulong)this.battleState.TurnPlayerIndex))
			{
				return null;
			}
			if (tutorialStep.battle.timing != ActionTiming.none && tutorialStep.battle.timing != this.actionTiming)
			{
				return null;
			}
			return this.steps.Dequeue();
		}

		// Token: 0x06008B23 RID: 35619 RVA: 0x00147134 File Offset: 0x00145334
		private void OnCompleteTutorial()
		{
			TutorialManager.CompleteTutorial(this.config.info.id, false, false, delegate(List<UserItem> rewards)
			{
				List<UserItem> list = new List<UserItem>(rewards);
				UserItemsData userItems2 = GameServerAPI.UserItems;
				foreach (UserItem userItem2 in list)
				{
					UserItem userItem3 = userItems2.Find(userItem2.itemID);
					int num2 = (userItem3 != null) ? userItem3.quantity : 0;
					userItem2.quantity += num2;
				}
				BattleProcessor connection = this.controller.connection;
				if (connection.battleReward == null)
				{
					connection.battleReward = new EndBattleData.Data
					{
						items = list
					};
				}
			});
			if (this.config.info.reward.IsOk())
			{
				ItemPackInfo itemPackInfo = Locator<DataSystem>.Instance.Get<ItemPackInfos>(null).Get(this.config.info.reward);
				if (itemPackInfo != null)
				{
					IEnumerable<ItemPackEntry> guaranteedEntries = itemPackInfo.GetGuaranteedEntries();
					UserItemsData userItems = GameServerAPI.UserItems;
					foreach (ItemPackEntry itemPackEntry in guaranteedEntries)
					{
						UserItem userItem = userItems.Find(itemPackEntry.itemId);
						int num = (userItem != null) ? userItem.quantity : 0;
						itemPackEntry.minQuantity += num;
					}
					this.controller.connection.battleReward = new EndBattleData.Data
					{
						items = guaranteedEntries.ToUserItems()
					};
				}
			}
			BattleTutorialTrigger.ShowSkip(false);
			this.NotiStatus();
			HomeJobSystem.AddJob(this.CheckShowNextTutorial(), HomeJobPriority.ShowNextTutorial, false);
		}

		// Token: 0x06008B24 RID: 35620 RVA: 0x0014724C File Offset: 0x0014544C
		private void NotiStatus()
		{
			SignalHub.Emit<TutorialStatusSignal>(new TutorialStatusSignal());
		}

		// Token: 0x06008B25 RID: 35621 RVA: 0x00147258 File Offset: 0x00145458
		private IEnumerator CheckShowNextTutorial()
		{
			if (BattleTutorialManager.nextTutorialData == null)
			{
				yield break;
			}
			if (BattleTutorialManager.nextTutorialData.userId != GameServerAPI.LoginState.userID)
			{
				BattleTutorialManager.nextTutorialData = null;
				yield break;
			}
			string tutorialId = BattleTutorialManager.nextTutorialData.nextTutorial.tutorialId;
			TutorialInfo tutorialInfo = Locator<DataSystem>.Instance.Get<TutorialInfos>(null).Get(tutorialId);
			if (tutorialInfo == null)
			{
				tutorialInfo = new TutorialInfo
				{
					id = tutorialId,
					itemId = BattleTutorialManager.nextTutorialData.nextTutorial.unlockItemId
				};
				if (tutorialInfo.GetConfig() == null)
				{
					BattleTutorialManager.nextTutorialData = null;
					yield break;
				}
			}
			if (!tutorialInfo.itemId.IsNullOrEmpty())
			{
				UserItem userItem = GameServerAPI.UserItems.Find(tutorialInfo.itemId);
				if (userItem == null || userItem.quantity <= 0)
				{
					yield break;
				}
			}
			BattleTutorialManager.nextTutorialData.isPlaying = true;
			UnitySingleton<TutorialManager>.instance.StartTutorial(tutorialInfo, BattleTutorialManager.nextTutorialData.isReplay);
			SignalHub.Emit<TutorialPlaySignal>(new TutorialPlaySignal
			{
				info = tutorialInfo,
				isPlay = true
			});
			SignalHub.Bind<TutorialStatusSignal>(new Action<TutorialStatusSignal>(this.OnTutorialSignalChange));
			yield return new WaitUntil(() => BattleTutorialManager.nextTutorialData == null || !BattleTutorialManager.nextTutorialData.isPlaying);
			yield break;
		}

		// Token: 0x06008B26 RID: 35622 RVA: 0x00147267 File Offset: 0x00145467
		private void OnTutorialSignalChange(TutorialStatusSignal signal)
		{
			if (BattleTutorialManager.isPlaying || TutorialManager.isPlaying)
			{
				return;
			}
			SignalHub.UnBind<TutorialStatusSignal>(new Action<TutorialStatusSignal>(this.OnTutorialSignalChange));
			if (BattleTutorialManager.nextTutorialData != null)
			{
				BattleTutorialManager.nextTutorialData.isPlaying = false;
			}
		}

		// Token: 0x06008B27 RID: 35623 RVA: 0x0014729C File Offset: 0x0014549C
		[Button]
		public void ReloadConfigAndRefreshUI()
		{
			BattleGameInfo battleGameInfo = (BattleGameInfo)UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>().battleInfo;
			this.config = BattleTutorialManager.GetTutorialConfig(battleGameInfo.battleType, (int)this.battleState.PveNodeId.ValueOrDefault);
			int count = this.steps.Count;
			this.steps = new Queue<TutorialStep>(this.config.steps);
			while (this.steps.Count > count + 1)
			{
				this.steps.Dequeue();
			}
			if (!this.tutorialView.isShown)
			{
				this.steps.Dequeue();
				return;
			}
			TutorialStep step = this.steps.Dequeue();
			GameObject root = TutorialManager.GetCurrentUI() ?? this.controller.gameObject;
			this.tutorialView.ShowStep(step, root, new System.Action(this.OnSkip));
		}

		// Token: 0x04004209 RID: 16905
		private float cacheAutoEndturnDuration = 5f;

		// Token: 0x0400420A RID: 16906
		private bool autoEndturnCached;

		// Token: 0x0400420B RID: 16907
		private readonly List<CanvasGroup> recentAddedCanvasGroups = new List<CanvasGroup>();

		// Token: 0x0400420C RID: 16908
		private readonly List<CanvasGroup> rencentLockedCanvasGroups = new List<CanvasGroup>();

		// Token: 0x0400420D RID: 16909
		private const float MinDuration = 0.3f;

		// Token: 0x0400420E RID: 16910
		private BattleController controller;

		// Token: 0x0400420F RID: 16911
		public static BattleTutorialManager instance;

		// Token: 0x04004210 RID: 16912
		public TutorialView tutorialView;

		// Token: 0x04004211 RID: 16913
		private BattleTutorialConfig config;

		// Token: 0x04004212 RID: 16914
		private Queue<TutorialStep> steps = new Queue<TutorialStep>();

		// Token: 0x04004213 RID: 16915
		private BattleState battleState;

		// Token: 0x04004214 RID: 16916
		private ActionTiming actionTiming = ActionTiming.before;

		// Token: 0x04004215 RID: 16917
		private Origin.State.Action action;

		// Token: 0x04004216 RID: 16918
		private static BattleTutorialManager.NextTutorialData nextTutorialData;

		// Token: 0x0200126A RID: 4714
		public class NextTutorialData
		{
			// Token: 0x06008B2B RID: 35627 RVA: 0x00147478 File Offset: 0x00145678
			public NextTutorialData(NextTutorial nextTutorial, string userId, bool isReplay)
			{
				this.nextTutorial = nextTutorial;
				this.userId = userId;
				this.isReplay = isReplay;
			}

			// Token: 0x04004217 RID: 16919
			public NextTutorial nextTutorial;

			// Token: 0x04004218 RID: 16920
			public string userId;

			// Token: 0x04004219 RID: 16921
			public bool isReplay;

			// Token: 0x0400421A RID: 16922
			public bool isPlaying;
		}
	}
}
