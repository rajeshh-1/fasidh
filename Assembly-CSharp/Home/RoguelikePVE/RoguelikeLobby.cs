using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Axie;
using Axie.Notice;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x020000F0 RID: 240
	public class RoguelikeLobby : BaseUIView
	{
		// Token: 0x0600070A RID: 1802 RVA: 0x00013565 File Offset: 0x00011765
		public static void ShowPopup()
		{
			UnitySingleton<UIManager>.instance.ShowPanel("Roguelike/RoguelikeLobby", null, null, null);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0001357C File Offset: 0x0001177C
		private void Awake()
		{
			this.View.btnBuff.SetClickListener(new UnityAction(this.OnClick_Buff));
			this.View.btnSkillTree.SetClickListener(new UnityAction(this.OnClick_SkillTree));
			this.View.btnStart.SetClickListener(new UnityAction(this.OnClick_Start));
			this.View.btnLoadouts.SetClickListener(new UnityAction(this.OnClick_Loadouts));
			this.View.btnInfo.SetClickListener(new UnityAction(this.OnClick_Info));
			this.View.btnStatictics.SetClickListener(new UnityAction(this.OnClick_Statictics));
			this.View.btnHistory.SetClickListener(new UnityAction(this.OnClick_History));
			this.View.btnReward.SetClickListener(new UnityAction(this.OnClick_RerwardInfo));
			this.View.difficultyLevel.IncreaseClickedEvent.AddListener(new UnityAction(this.OnClick_IncreaseLevel));
			this.View.difficultyLevel.ValueIncreaseEvent.AddListener(new UnityAction(this.OnLevel_Increase));
			this.View.difficultyLevel.ValueDecreaseEvent.AddListener(new UnityAction(this.OnLevel_Decrease));
			this._groupLevel = this.View.difficultyLevel.gameObject.AddComponent<CanvasGroup>();
			this._groupLevel.interactable = true;
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000136F4 File Offset: 0x000118F4
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			UserFeatureMarkerData userFeatureMarkerData = Locators.DataSystem.Get<UserFeatureMarkerData>(null);
			RoguelikeData roguelikeData = Locators.RoguelikeData;
			List<int> levels = roguelikeData.Levels;
			int min = (levels.Count > 0) ? levels[0] : 1;
			int num = (levels.Count > 0) ? levels[levels.Count - 1] : 1;
			int unlockedLevel = roguelikeData.UnlockedLevel;
			int num2 = Mathf.Clamp(userFeatureMarkerData.lastPlayedPvELevel, min, num);
			this.View.difficultyLevel.Min = min;
			this.View.difficultyLevel.Max = Mathf.Min(unlockedLevel, num);
			this.View.difficultyLevel.Value = num2;
			this.LoadAxieTeam(ClientData.CommonData.CurrentTeam);
			this.LoadLevel(num2, 0);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000137B8 File Offset: 0x000119B8
		public static void ShowTeamMember(int teamId, List<RoguelikeAxieView> axieViews)
		{
			PlayerStats.PveBattleStats pveBattleStats = GameServerAPI.PlayerStats.pveBattleStats;
			List<TeamMemberData> fighters = GameServerAPI.TeamsState.Find(teamId).fighters;
			List<Tuple<TeamMemberData, int, int, List<string>>> list = new List<Tuple<TeamMemberData, int, int, List<string>>>();
			foreach (TeamMemberData teamMemberData in fighters)
			{
				int num = -1;
				int num2 = -1;
				string packedId = teamMemberData.PackedId;
				int axieId = (int)teamMemberData.id;
				List<string> buffIds = pveBattleStats.GetBuffIds(axieId);
				if (!pveBattleStats.GetAxieHp(axieId, out num, out num2))
				{
					AxieData axieData = GameServerAPI.AxiesData.Find(packedId);
					AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(packedId);
					num2 = AxieUtils.GetMaxHp(axieData, axieConfig);
				}
				if (num == -1)
				{
					num = num2;
				}
				list.Add(new Tuple<TeamMemberData, int, int, List<string>>(teamMemberData, num2, num, buffIds));
			}
			list.Sort((Tuple<TeamMemberData, int, int, List<string>> a, Tuple<TeamMemberData, int, int, List<string>> b) => b.Item1.position.CompareTo(a.Item1.position));
			int num3 = 0;
			while (num3 < axieViews.Count && num3 < list.Count)
			{
				RoguelikeAxieView roguelikeAxieView = axieViews[num3];
				AxieMember axieMember = roguelikeAxieView.AxieMember;
				AxieBuffsUI axieBuffs = roguelikeAxieView.AxieBuffs;
				Tuple<TeamMemberData, int, int, List<string>> tuple = list[num3];
				TeamMemberData item = tuple.Item1;
				int item2 = tuple.Item2;
				int item3 = tuple.Item3;
				List<string> item4 = tuple.Item4;
				string packedId2 = item.PackedId;
				float num4 = (float)item3 / (float)item2;
				FighterHpBar.ColorRange hpColors = AxieUtils.GetHpColors(num4);
				axieMember.BuffIds.Set(item4);
				axieMember.PackedId = item.PackedId;
				axieMember.AxieData = GameServerAPI.AxiesData.Find(packedId2);
				axieMember.View.hpProgress.fillAmount = num4;
				axieMember.View.hpGradient.color1 = hpColors.fromColor;
				axieMember.View.hpGradient.color2 = hpColors.toColor;
				if (axieBuffs != null)
				{
					axieBuffs.SetBuffIds(axieMember.PackedId, axieMember.BuffIds);
				}
				axieMember.View.axieFigure.RenderAsync(item);
				num3++;
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x000139D4 File Offset: 0x00011BD4
		public static void ShowChimeras(List<string> chimeraIds, List<RoguelikeAxieView> axieViews)
		{
			ChimeraInfos chimeraInfos = Locators.DataSystem.Get<ChimeraInfos>(null);
			for (int i = 0; i < axieViews.Count; i++)
			{
				RoguelikeAxieView roguelikeAxieView = axieViews[i];
				SpineRenderer axieFigure = roguelikeAxieView.AxieMember.View.axieFigure;
				if (i < chimeraIds.Count)
				{
					roguelikeAxieView.SafeActive(true);
					string id = chimeraIds[i];
					ChimeraInfo data = chimeraInfos.Get(id);
					axieFigure.RenderAsync(data);
					axieFigure.FaceRight = false;
				}
				else
				{
					roguelikeAxieView.SafeActive(false);
				}
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00013A54 File Offset: 0x00011C54
		private static void OnAxieBuilt(AxieFigure figure)
		{
			HoverZoom component = figure.GetComponent<HoverZoom>();
			if (component != null)
			{
				component.Initialize(true);
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00013A78 File Offset: 0x00011C78
		public static ValueTuple<int, int> GetMemberHp(long axieId, string packedId)
		{
			PlayerStats.PveBattleStats pveBattleStats = GameServerAPI.PlayerStats.pveBattleStats;
			AxieData axieData = GameServerAPI.AxiesData.Find(packedId);
			AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(packedId);
			int maxHp = AxieUtils.GetMaxHp(axieData, axieConfig);
			int num = -1;
			if (pveBattleStats != null)
			{
				PlayerStats.Fighter fighter = pveBattleStats.GetFighters().Find((PlayerStats.Fighter e) => (long)e.axie_id == axieId);
				if (fighter != null)
				{
					num = fighter.hp;
				}
			}
			if (num == -1)
			{
				num = maxHp;
			}
			return new ValueTuple<int, int>(num, maxHp);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00013AF8 File Offset: 0x00011CF8
		private Task<bool> CloneTeam()
		{
			RoguelikeLobby.<CloneTeam>d__11 <CloneTeam>d__;
			<CloneTeam>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<CloneTeam>d__.<>1__state = -1;
			<CloneTeam>d__.<>t__builder.Start<RoguelikeLobby.<CloneTeam>d__11>(ref <CloneTeam>d__);
			return <CloneTeam>d__.<>t__builder.Task;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00013B34 File Offset: 0x00011D34
		private void OnClick_Start()
		{
			RoguelikeLobby.<OnClick_Start>d__12 <OnClick_Start>d__;
			<OnClick_Start>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnClick_Start>d__.<>4__this = this;
			<OnClick_Start>d__.<>1__state = -1;
			<OnClick_Start>d__.<>t__builder.Start<RoguelikeLobby.<OnClick_Start>d__12>(ref <OnClick_Start>d__);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00013B6C File Offset: 0x00011D6C
		private void LoadLevel(int level, int direction = 0)
		{
			RoguelikeLobby.LobbyAsset lobbyAsset = this._assets.FirstOrDefault((RoguelikeLobby.LobbyAsset e) => e.level == level);
			List<string> chimeraIds = (lobbyAsset != null) ? lobbyAsset.chimeraIds : new List<string>();
			this.LoadChimeras(chimeraIds);
			this.DelayActiveAxies(0.2f);
			if (lobbyAsset != null)
			{
				Sprite sprite = this.View.leftBG0.sprite;
				Sprite sprite2 = this.View.rightBG0.sprite;
				Sprite leftBG = lobbyAsset.leftBG;
				Sprite rightBG = lobbyAsset.rightBG;
				if (direction == -1)
				{
					this.View.leftBG1.SafeSprite(leftBG);
					this.View.rightBG1.SafeSprite(rightBG);
					this.View.animBG.Play("roguelike_lobby_background_in");
					this.DelayActiveChimeras(0.2f);
					base.StartCoroutine(this.SetSpriteDelay(this.View.leftBG0, leftBG));
					base.StartCoroutine(this.SetSpriteDelay(this.View.rightBG0, rightBG));
					return;
				}
				if (direction == 1)
				{
					this.View.leftBG0.SafeSprite(leftBG);
					this.View.rightBG0.SafeSprite(rightBG);
					this.View.leftBG1.SafeSprite(sprite);
					this.View.rightBG1.SafeSprite(sprite2);
					this.View.animBG.Play("roguelike_lobby_background_out");
					this.DelayActiveChimeras(0.2f);
				}
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00013CE4 File Offset: 0x00011EE4
		private IEnumerator SetSpriteDelay(Image image, Sprite sprite)
		{
			yield return new WaitForSeconds(0.3f);
			image.SafeSprite(sprite);
			yield break;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00013CFC File Offset: 0x00011EFC
		private void DelayActiveAxies(float seconds)
		{
			List<RoguelikeAxieView> axieViews = new List<RoguelikeAxieView>
			{
				this.View.axieView0,
				this.View.axieView1,
				this.View.axieView2
			};
			base.StartCoroutine(this.ToggleAxieViews(seconds, axieViews));
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00013D54 File Offset: 0x00011F54
		private void DelayActiveChimeras(float seconds)
		{
			List<RoguelikeAxieView> axieViews = new List<RoguelikeAxieView>
			{
				this.View.chimeraView0,
				this.View.chimeraView1,
				this.View.chimeraView2
			};
			base.StartCoroutine(this.ToggleAxieViews(seconds, axieViews));
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00013DA9 File Offset: 0x00011FA9
		private IEnumerator ToggleAxieViews(float seconds, List<RoguelikeAxieView> axieViews)
		{
			List<RoguelikeAxieView> views = new List<RoguelikeAxieView>();
			foreach (RoguelikeAxieView roguelikeAxieView in axieViews)
			{
				if (roguelikeAxieView.gameObject.activeSelf)
				{
					roguelikeAxieView.SafeActive(false);
					views.Add(roguelikeAxieView);
				}
			}
			yield return new WaitForSeconds(seconds);
			using (List<RoguelikeAxieView>.Enumerator enumerator = views.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RoguelikeAxieView mono = enumerator.Current;
					mono.SafeActive(true);
				}
				yield break;
			}
			yield break;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00013DC0 File Offset: 0x00011FC0
		private void LoadAxieTeam(int teamId)
		{
			List<RoguelikeAxieView> list = new List<RoguelikeAxieView>
			{
				this.View.axieView0,
				this.View.axieView1,
				this.View.axieView2
			};
			RoguelikeLobby.ShowTeamMember(teamId, list);
			foreach (RoguelikeAxieView roguelikeAxieView in list)
			{
				AxieMember axieMember = roguelikeAxieView.AxieMember;
				AxieData axieData = axieMember.AxieData;
				Image locked = roguelikeAxieView.Locked;
				Component banned = roguelikeAxieView.Banned;
				bool isLocked = axieMember.AxieData.IsLocked;
				bool active = axieMember.AxieData.IsBanned();
				locked.SafeActive(isLocked);
				banned.SafeActive(active);
				axieMember.Hp.SafeActive(false);
				roguelikeAxieView.ButtonLocked.SetClickListener(delegate
				{
					RoguelikeLobby.ShowLockedMessage(axieData);
				});
				NoticeBubble_Delegation componentInChildren = roguelikeAxieView.GetComponentInChildren<NoticeBubble_Delegation>();
				if (componentInChildren != null)
				{
					componentInChildren.AxiePackedId = axieData.PackedId;
				}
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00013EE4 File Offset: 0x000120E4
		public static void ShowLockedMessage(AxieData axieData)
		{
			string message = string.Empty;
			if (axieData.playableAt == 0L)
			{
				string arg = I2L.SafeGet(axieData.UnlockTime.ToString("MMMM"), axieData.UnlockTime.ToString("MMMM"), null);
				message = I2L.content_notice_lock_axie.Replace("{time}", string.Format("{0} {1:d yyyy}", arg, axieData.UnlockTime));
			}
			else
			{
				message = I2L.content_notice_lock_axie_playable_at.Replace("{time}", string.Format("{0:G}", axieData.UnlockTime));
			}
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, message, false, null, true);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00013F90 File Offset: 0x00012190
		private void LoadChimeras(List<string> chimeraIds)
		{
			List<RoguelikeAxieView> list = new List<RoguelikeAxieView>
			{
				this.View.chimeraView0,
				this.View.chimeraView1,
				this.View.chimeraView2
			};
			RoguelikeLobby.ShowChimeras(chimeraIds, list);
			foreach (RoguelikeAxieView roguelikeAxieView in list)
			{
				roguelikeAxieView.AxieMember.Hp.SafeActive(false);
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00014028 File Offset: 0x00012228
		private void OnClick_Buff()
		{
			GauntletBuffPopup.ShowPopup("pve");
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00014034 File Offset: 0x00012234
		private void OnClick_SkillTree()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup("Unimplemented", "Unimplemented", true, null, true);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00014034 File Offset: 0x00012234
		private void OnClick_Loadouts()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup("Unimplemented", "Unimplemented", true, null, true);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0001404E File Offset: 0x0001224E
		private void OnClick_Info()
		{
			RoguelikeInfo.Show();
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00014055 File Offset: 0x00012255
		private void OnClick_LevelInfo()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.SafeGet("title_roguelike", null, null), I2L.SafeGet("pve_level_info", null, null), true, null, true);
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00014080 File Offset: 0x00012280
		private void OnClick_Statictics()
		{
			UnitySingleton<UIManager>.instance.Show("Roguelike/RoguelikeStatistics", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x000140AD File Offset: 0x000122AD
		private void OnClick_History()
		{
			MatchHistoryView.ShowPopupPvE();
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x000140B4 File Offset: 0x000122B4
		private void OnClick_RerwardInfo()
		{
			RoguelikeRewardDetail.ShowPopup();
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x000140BB File Offset: 0x000122BB
		private void OnClick_IncreaseLevel()
		{
			UserNewItemData userNewItemData = Locators.DataSystem.Get<UserNewItemData>(RoguelikeData.NOTIFICATION_TYPE);
			userNewItemData.itemIds.Remove(RoguelikeData.NOTIFICATION_UNLOCKED_LEVEL);
			userNewItemData.MarkDirty();
			SignalHub.Emit<ChimeraMapLevelChanged>(new ChimeraMapLevelChanged());
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x000140EC File Offset: 0x000122EC
		private void OnLevel_Increase()
		{
			this._groupLevel.interactable = false;
			DOTween.Sequence().AppendInterval(0.5f).OnComplete(delegate
			{
				this._groupLevel.interactable = true;
			});
			int value = this.View.difficultyLevel.Value;
			this.LoadLevel(value, 1);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00014140 File Offset: 0x00012340
		private void OnLevel_Decrease()
		{
			this._groupLevel.interactable = false;
			DOTween.Sequence().AppendInterval(0.5f).OnComplete(delegate
			{
				this._groupLevel.interactable = true;
			});
			int value = this.View.difficultyLevel.Value;
			this.LoadLevel(value, -1);
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00014193 File Offset: 0x00012393
		public RoguelikeLobby.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RoguelikeLobby.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04000417 RID: 1047
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04000418 RID: 1048
		[SerializeField]
		private List<RoguelikeLobby.LobbyAsset> _assets;

		// Token: 0x04000419 RID: 1049
		private CanvasGroup _groupLevel;

		// Token: 0x0400041A RID: 1050
		private RoguelikeLobby.LinkerView _view;

		// Token: 0x020000F1 RID: 241
		[Serializable]
		public class LobbyAsset
		{
			// Token: 0x0400041B RID: 1051
			public int level;

			// Token: 0x0400041C RID: 1052
			public List<string> chimeraIds;

			// Token: 0x0400041D RID: 1053
			public Sprite leftBG;

			// Token: 0x0400041E RID: 1054
			public Sprite rightBG;
		}

		// Token: 0x020000F2 RID: 242
		[Serializable]
		public class LinkerView
		{
			// Token: 0x0600072B RID: 1835 RVA: 0x000141C2 File Offset: 0x000123C2
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17000334 RID: 820
			// (get) Token: 0x0600072C RID: 1836 RVA: 0x000141D1 File Offset: 0x000123D1
			public RoguelikeAxieView axieView0
			{
				get
				{
					return this._linker.UnsafeGet<RoguelikeAxieView>(0);
				}
			}

			// Token: 0x17000335 RID: 821
			// (get) Token: 0x0600072D RID: 1837 RVA: 0x000141DF File Offset: 0x000123DF
			public RoguelikeAxieView axieView1
			{
				get
				{
					return this._linker.UnsafeGet<RoguelikeAxieView>(1);
				}
			}

			// Token: 0x17000336 RID: 822
			// (get) Token: 0x0600072E RID: 1838 RVA: 0x000141ED File Offset: 0x000123ED
			public RoguelikeAxieView axieView2
			{
				get
				{
					return this._linker.UnsafeGet<RoguelikeAxieView>(2);
				}
			}

			// Token: 0x17000337 RID: 823
			// (get) Token: 0x0600072F RID: 1839 RVA: 0x000141FB File Offset: 0x000123FB
			public Button btnStart
			{
				get
				{
					return this._linker.UnsafeGet<Button>(3);
				}
			}

			// Token: 0x17000338 RID: 824
			// (get) Token: 0x06000730 RID: 1840 RVA: 0x00014209 File Offset: 0x00012409
			public Button btnLoadouts
			{
				get
				{
					return this._linker.UnsafeGet<Button>(4);
				}
			}

			// Token: 0x17000339 RID: 825
			// (get) Token: 0x06000731 RID: 1841 RVA: 0x00014217 File Offset: 0x00012417
			public Button btnBuff
			{
				get
				{
					return this._linker.UnsafeGet<Button>(5);
				}
			}

			// Token: 0x1700033A RID: 826
			// (get) Token: 0x06000732 RID: 1842 RVA: 0x00014225 File Offset: 0x00012425
			public Button btnSkillTree
			{
				get
				{
					return this._linker.UnsafeGet<Button>(6);
				}
			}

			// Token: 0x1700033B RID: 827
			// (get) Token: 0x06000733 RID: 1843 RVA: 0x00014233 File Offset: 0x00012433
			public Button btnInfo
			{
				get
				{
					return this._linker.UnsafeGet<Button>(7);
				}
			}

			// Token: 0x1700033C RID: 828
			// (get) Token: 0x06000734 RID: 1844 RVA: 0x00014241 File Offset: 0x00012441
			public Button btnStatictics
			{
				get
				{
					return this._linker.UnsafeGet<Button>(8);
				}
			}

			// Token: 0x1700033D RID: 829
			// (get) Token: 0x06000735 RID: 1845 RVA: 0x0001424F File Offset: 0x0001244F
			public Button btnHistory
			{
				get
				{
					return this._linker.UnsafeGet<Button>(9);
				}
			}

			// Token: 0x1700033E RID: 830
			// (get) Token: 0x06000736 RID: 1846 RVA: 0x0001425E File Offset: 0x0001245E
			public LevelUpDown difficultyLevel
			{
				get
				{
					return this._linker.UnsafeGet<LevelUpDown>(10);
				}
			}

			// Token: 0x1700033F RID: 831
			// (get) Token: 0x06000737 RID: 1847 RVA: 0x0001426D File Offset: 0x0001246D
			public RoguelikeAxieView chimeraView0
			{
				get
				{
					return this._linker.UnsafeGet<RoguelikeAxieView>(11);
				}
			}

			// Token: 0x17000340 RID: 832
			// (get) Token: 0x06000738 RID: 1848 RVA: 0x0001427C File Offset: 0x0001247C
			public RoguelikeAxieView chimeraView1
			{
				get
				{
					return this._linker.UnsafeGet<RoguelikeAxieView>(12);
				}
			}

			// Token: 0x17000341 RID: 833
			// (get) Token: 0x06000739 RID: 1849 RVA: 0x0001428B File Offset: 0x0001248B
			public RoguelikeAxieView chimeraView2
			{
				get
				{
					return this._linker.UnsafeGet<RoguelikeAxieView>(13);
				}
			}

			// Token: 0x17000342 RID: 834
			// (get) Token: 0x0600073A RID: 1850 RVA: 0x0001429A File Offset: 0x0001249A
			public Image leftBG0
			{
				get
				{
					return this._linker.UnsafeGet<Image>(14);
				}
			}

			// Token: 0x17000343 RID: 835
			// (get) Token: 0x0600073B RID: 1851 RVA: 0x000142A9 File Offset: 0x000124A9
			public Image rightBG0
			{
				get
				{
					return this._linker.UnsafeGet<Image>(15);
				}
			}

			// Token: 0x17000344 RID: 836
			// (get) Token: 0x0600073C RID: 1852 RVA: 0x000142B8 File Offset: 0x000124B8
			public Image leftBG1
			{
				get
				{
					return this._linker.UnsafeGet<Image>(16);
				}
			}

			// Token: 0x17000345 RID: 837
			// (get) Token: 0x0600073D RID: 1853 RVA: 0x000142C7 File Offset: 0x000124C7
			public Image rightBG1
			{
				get
				{
					return this._linker.UnsafeGet<Image>(17);
				}
			}

			// Token: 0x17000346 RID: 838
			// (get) Token: 0x0600073E RID: 1854 RVA: 0x000142D6 File Offset: 0x000124D6
			public Animation animBG
			{
				get
				{
					return this._linker.UnsafeGet<Animation>(18);
				}
			}

			// Token: 0x17000347 RID: 839
			// (get) Token: 0x0600073F RID: 1855 RVA: 0x000142E5 File Offset: 0x000124E5
			public Button btnReward
			{
				get
				{
					return this._linker.UnsafeGet<Button>(19);
				}
			}

			// Token: 0x0400041F RID: 1055
			private ComponentLinker _linker;
		}
	}
}
