using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using Core;
using Home.RoguelikePVE;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C88 RID: 3208
	public class MyTeamView : BaseUIView
	{
		// Token: 0x06007127 RID: 28967 RVA: 0x000F5B56 File Offset: 0x000F3D56
		private void Awake()
		{
			this.template.SafeActive(false);
		}

		// Token: 0x06007128 RID: 28968 RVA: 0x000F5B64 File Offset: 0x000F3D64
		private void OnEnable()
		{
			GameServerAPI.RegisterStateChangeEvent<TeamsData>(new Action<TeamsData, TeamsData>(this.OnTeamsChanged));
			this.ReloadData();
		}

		// Token: 0x06007129 RID: 28969 RVA: 0x000F5B7D File Offset: 0x000F3D7D
		private void OnDisable()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<TeamsData>(new Action<TeamsData, TeamsData>(this.OnTeamsChanged));
		}

		// Token: 0x0600712A RID: 28970 RVA: 0x000F5B98 File Offset: 0x000F3D98
		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				if (this.currentTeam != null)
				{
					int num = this.caches.IndexOf(this.currentTeam);
					if (num < this.caches.Count - 1 && this.caches[num + 1].gameObject.activeSelf)
					{
						this.SelectTeam(this.caches[num + 1]);
						return;
					}
				}
			}
			else if (Input.GetKeyDown(KeyCode.UpArrow) && this.currentTeam != null)
			{
				int num2 = this.caches.IndexOf(this.currentTeam);
				if (num2 > 0 && this.caches[num2 - 1].gameObject.activeSelf)
				{
					this.SelectTeam(this.caches[num2 - 1]);
				}
			}
		}

		// Token: 0x0600712B RID: 28971 RVA: 0x000F5C74 File Offset: 0x000F3E74
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this.txtTeamGuide.text = I2L.SafeGet("team_guide", "Team Guide", null);
			this.btnTeamGuide.SafeActive(HttpConstants.Current.common.enableTeamGuide);
		}

		// Token: 0x0600712C RID: 28972 RVA: 0x000F5CB2 File Offset: 0x000F3EB2
		private void OnTeamsChanged(TeamsData oldstate, TeamsData newstate)
		{
			this.ReloadData();
		}

		// Token: 0x0600712D RID: 28973 RVA: 0x000F5CBA File Offset: 0x000F3EBA
		protected override void OnFreezingChanged()
		{
			base.OnFreezingChanged();
			if (!this.isFreezing)
			{
				this.ReloadData();
			}
		}

		// Token: 0x0600712E RID: 28974 RVA: 0x000F5CD0 File Offset: 0x000F3ED0
		private void ReloadData()
		{
			int roguelikeTeamId = RoguelikeData.RoguelikeTeamId;
			this.teams = GameServerAPI.TeamsState.GetTeamsOf(GameServerAPI.LoginState.userID);
			this.teams = (from e in this.teams
			where e.id != roguelikeTeamId
			select e).ToList<TeamData>();
			this.teams.Sort(delegate(TeamData x, TeamData y)
			{
				bool value = ClientData.CommonData.IsFavoriteTeam(x.id);
				return ClientData.CommonData.IsFavoriteTeam(y.id).CompareTo(value);
			});
			TeamData currentTeamData = (this.currentTeam != null) ? this.currentTeam.teamData : null;
			if (currentTeamData == null)
			{
				currentTeamData = this.teams.FirstOrDefault((TeamData x) => x.id == ClientData.CommonData.CurrentTeam);
			}
			for (int i = 0; i < this.teams.Count; i++)
			{
				HomeTeamEntry homeTeamEntry;
				if (i < this.caches.Count)
				{
					homeTeamEntry = this.caches[i];
				}
				else
				{
					homeTeamEntry = UnityEngine.Object.Instantiate<HomeTeamEntry>(this.template, Vector3.one, Quaternion.identity, this.content);
					homeTeamEntry.OnClickTeam.AddListener(new UnityAction<HomeTeamEntry>(this.SelectTeam));
					this.caches.Add(homeTeamEntry);
				}
				homeTeamEntry.SafeActive(true);
				homeTeamEntry.SetInfo(this.teams[i]);
			}
			for (int j = this.teams.Count; j < this.caches.Count; j++)
			{
				this.caches[j].SafeActive(false);
			}
			if (this.teams.Count > 0)
			{
				if (currentTeamData != null)
				{
					HomeTeamEntry homeTeamEntry2 = this.caches.FirstOrDefault((HomeTeamEntry x) => x.gameObject.activeSelf && x.teamData.id == currentTeamData.id);
					this.SelectTeam((homeTeamEntry2 != null) ? homeTeamEntry2 : this.caches[0]);
				}
				else
				{
					this.SelectTeam(this.caches[0]);
				}
			}
			else
			{
				this.SelectTeam(null);
			}
			bool interactable = this.IsSelectableTeam();
			this.txtEmtyTeam.SafeActive(this.teams.Count == 0);
			this.buttonDelete.interactable = (this.currentTeam != null);
			this.toggleFavorite.interactable = (this.currentTeam != null);
			this.buttonEdit.interactable = (this.currentTeam != null);
			this.buttonSelect.SetInteractable(interactable);
			if (this.teams.Count == 1 && this.currentTeam != null && ClientData.CommonData.CurrentTeam <= 0)
			{
				ClientData.CommonData.CurrentTeam = this.currentTeam.teamData.id;
			}
		}

		// Token: 0x0600712F RID: 28975 RVA: 0x000F5F94 File Offset: 0x000F4194
		private bool IsSelectableTeam()
		{
			if (this.currentTeam == null)
			{
				return false;
			}
			bool hasDelegating = false;
			this.currentTeam.teamData.fighters.ForEach(delegate(TeamMemberData axieData)
			{
				hasDelegating |= axieData.IsDelegating();
			});
			return !hasDelegating;
		}

		// Token: 0x06007130 RID: 28976 RVA: 0x000F5FE8 File Offset: 0x000F41E8
		private void SelectTeam(HomeTeamEntry teamEntry)
		{
			this.currentTeam = teamEntry;
			foreach (HomeTeamEntry homeTeamEntry in this.caches)
			{
				homeTeamEntry.SetSelected(homeTeamEntry == this.currentTeam);
			}
			if (this.currentTeam != null)
			{
				bool isOnWithoutNotify = ClientData.CommonData.IsFavoriteTeam(this.currentTeam.teamData.id);
				this.toggleFavorite.SetIsOnWithoutNotify(isOnWithoutNotify);
				this.tmpTeamName.SafeText(this.currentTeam.teamData.name);
				this.tmpArena.SafeText("");
				this.tmpAdventure.SafeText("");
				TeamData teamData = this.currentTeam.teamData;
				teamData.SortMembers();
				int num = 0;
				while (num < teamData.fighters.Count && num < this.axieViews.Count)
				{
					TeamMemberData axie = teamData.fighters[num];
					AxieView axieView = this.axieViews[num];
					axieView.Setup(axie);
					axieView.SafeActive(true);
					num++;
				}
				this.axieTeamFiguresDetail.Setup((from view in this.axieViews
				select view.SpineRenderer).ToList<SpineRenderer>(), teamData);
				this.roninSpiritView.SetData(teamData.roninSpirit, teamData.haveAxieLocked);
			}
			else
			{
				this.tmpTeamName.SafeText("");
				this.tmpArena.SafeText("");
				this.tmpAdventure.SafeText("");
				this.toggleFavorite.SetIsOnWithoutNotify(false);
				this.axieViews.ForEach(delegate(AxieView view)
				{
					view.gameObject.SetActive(false);
				});
			}
			bool interactable = this.IsSelectableTeam();
			this.buttonSelect.SetInteractable(interactable);
		}

		// Token: 0x06007131 RID: 28977 RVA: 0x000F61F0 File Offset: 0x000F43F0
		public void OnNewTeam()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/TeamDetail", LayerType.Panel, ViewTransitionType.Active, delegate(BaseUIView v)
			{
				((TeamDetailView)v).onHiden = delegate(int teamId)
				{
					HomeTeamEntry homeTeamEntry = this.caches.FirstOrDefault((HomeTeamEntry x) => x.gameObject.activeSelf && x.teamData.id == teamId);
					if (homeTeamEntry != null)
					{
						this.SelectTeam(homeTeamEntry);
					}
				};
			}, null, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("team_new", "lobby_team"));
		}

		// Token: 0x06007132 RID: 28978 RVA: 0x000F623C File Offset: 0x000F443C
		public void OnEdit()
		{
			if (this.currentTeam == null)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("NewUI/TeamDetail", LayerType.Panel, ViewTransitionType.Active, null, new TeamDetailView.ViewData
			{
				teamData = this.currentTeam.teamData
			}, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("team_edit", "lobby_team"));
		}

		// Token: 0x06007133 RID: 28979 RVA: 0x000F62A4 File Offset: 0x000F44A4
		public void OnToggleFavorite()
		{
			if (this.currentTeam == null)
			{
				return;
			}
			bool flag = ClientData.CommonData.IsFavoriteTeam(this.currentTeam.teamData.id);
			ClientData.CommonData.MarkFavoriteTeam(this.currentTeam.teamData.id, !flag);
			this.ReloadData();
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("team_like", "lobby_team"));
		}

		// Token: 0x06007134 RID: 28980 RVA: 0x000F6314 File Offset: 0x000F4514
		public void OnClick_TeamGuide()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/TeamGuide", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007135 RID: 28981 RVA: 0x000F6344 File Offset: 0x000F4544
		public void OnSelect()
		{
			if (this.currentTeam == null)
			{
				return;
			}
			ClientData.CommonData.CurrentTeam = this.currentTeam.teamData.id;
			foreach (HomeTeamEntry homeTeamEntry in this.caches)
			{
				homeTeamEntry.UpdateIsCurrentTeam();
			}
			UnitySingleton<UIManager>.instance.Hide("NewUI/MyTeam", LayerType.Panel, ViewTransitionType.None, 0.25f);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("team_select", "lobby_team"));
		}

		// Token: 0x06007136 RID: 28982 RVA: 0x000F63E8 File Offset: 0x000F45E8
		public void OnDelete()
		{
			if (this.currentTeam == null)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, I2L.confirm_delete_team, false, delegate(bool ok)
			{
				if (ok)
				{
					UnitySingleton<UIManager>.instance.ShowLoading("delete-team", -1f, null);
					GameServerAPI.Dispatch(FluxActions.DeleteTeam(this.currentTeam.teamData.id), new Action<FluxAction>(this.<OnDelete>g__Callback|33_0));
					SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("team_delete", "lobby_team"));
				}
			}, true);
		}

		// Token: 0x06007137 RID: 28983 RVA: 0x000F641C File Offset: 0x000F461C
		public void OnChangeTeamName()
		{
			if (this.currentTeam == null)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("CommonPromt", LayerType.Popup, ViewTransitionType.Active, null, new CommonPromt.ViewData
			{
				defaultValue = this.currentTeam.teamData.name,
				minLength = new int?(1),
				maxLength = new int?(255),
				title = I2L.new_team_name,
				onOk = new Action<string>(this.<OnChangeTeamName>g__Callback|34_0)
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007138 RID: 28984 RVA: 0x000E2296 File Offset: 0x000E0496
		protected override void OnHided()
		{
			ClientData.CheckSave();
		}

		// Token: 0x0600713C RID: 28988 RVA: 0x000F6526 File Offset: 0x000F4726
		[CompilerGenerated]
		private void <OnDelete>g__Callback|33_0(FluxAction fluxAction)
		{
			UnitySingleton<UIManager>.instance.HideLoading("delete-team");
			if (fluxAction.error == null)
			{
				this.ReloadData();
			}
		}

		// Token: 0x0600713E RID: 28990 RVA: 0x000F65A8 File Offset: 0x000F47A8
		[CompilerGenerated]
		private void <OnChangeTeamName>g__Callback|34_0(string str)
		{
			TeamData teamData = JsonConvert.DeserializeObject<TeamData>(JsonConvert.SerializeObject(this.currentTeam.teamData));
			teamData.name = str;
			GameServerAPI.Dispatch(FluxActions.UpdateTeam(teamData));
		}

		// Token: 0x04002EE0 RID: 12000
		[Header("General")]
		public Toggle toggleFavorite;

		// Token: 0x04002EE1 RID: 12001
		public HomeTeamEntry template;

		// Token: 0x04002EE2 RID: 12002
		public RectTransform content;

		// Token: 0x04002EE3 RID: 12003
		[SerializeField]
		private TextMeshProUGUI txtEmtyTeam;

		// Token: 0x04002EE4 RID: 12004
		public Button buttonDelete;

		// Token: 0x04002EE5 RID: 12005
		public Button buttonEdit;

		// Token: 0x04002EE6 RID: 12006
		public StatefulButton buttonSelect;

		// Token: 0x04002EE7 RID: 12007
		[Header("Current Team")]
		public TextMeshProUGUI tmpArena;

		// Token: 0x04002EE8 RID: 12008
		public TextMeshProUGUI tmpAdventure;

		// Token: 0x04002EE9 RID: 12009
		public TextMeshProUGUI tmpTeamName;

		// Token: 0x04002EEA RID: 12010
		private readonly List<HomeTeamEntry> caches = new List<HomeTeamEntry>();

		// Token: 0x04002EEB RID: 12011
		private HomeTeamEntry currentTeam;

		// Token: 0x04002EEC RID: 12012
		private List<TeamData> teams = new List<TeamData>();

		// Token: 0x04002EED RID: 12013
		[SerializeField]
		private AxieTeamFiguresDetail axieTeamFiguresDetail;

		// Token: 0x04002EEE RID: 12014
		[SerializeField]
		private RoninSpiritView roninSpiritView;

		// Token: 0x04002EEF RID: 12015
		[SerializeField]
		private Button btnTeamGuide;

		// Token: 0x04002EF0 RID: 12016
		[SerializeField]
		private TextMeshProUGUI txtTeamGuide;

		// Token: 0x04002EF1 RID: 12017
		[SerializeField]
		private List<AxieView> axieViews;
	}
}
