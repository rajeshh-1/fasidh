using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C8D RID: 3213
	public class TeamDetailView : BaseUIView
	{
		// Token: 0x0600714C RID: 29004 RVA: 0x000F669C File Offset: 0x000F489C
		protected override void OnBeforeShow(object initData)
		{
			this.hasChanges = false;
			this.currentSlot = null;
			this.viewData = (initData as TeamDetailView.ViewData);
			this.ProcessViewData();
			this.FillData();
			this.UnSelectAxie();
			this.roninSpiritView.SetData(this.teamData.roninSpirit, this.teamData.haveAxieLocked);
			this.inputTeamName.characterLimit = 255;
		}

		// Token: 0x0600714D RID: 29005 RVA: 0x000F6708 File Offset: 0x000F4908
		private void ProcessViewData()
		{
			if (this.viewData != null)
			{
				this.isNew = false;
				this.teamData = JsonConvert.DeserializeObject<TeamData>(JsonConvert.SerializeObject(this.viewData.teamData));
			}
			else
			{
				this.isNew = true;
				this.teamData = new TeamData
				{
					fighters = new List<TeamMemberData>
					{
						new TeamMemberData
						{
							position = 1
						},
						new TeamMemberData
						{
							position = 2
						},
						new TeamMemberData
						{
							position = 3
						}
					}
				};
			}
			if (this.teamData == null)
			{
				return;
			}
			this.teamData.SortMembers();
			this.saveTxt.text = (this.isNew ? I2L.save_team : I2L.save_and_quit);
			this.tmpTitle.SafeText(this.isNew ? I2L.create_new_team : this.teamData.name);
			this.inputTeamName.SafeText(this.isNew ? "" : this.teamData.name);
		}

		// Token: 0x0600714E RID: 29006 RVA: 0x000F6811 File Offset: 0x000F4A11
		private void OnEnable()
		{
			GameServerAPI.RegisterStateChangeEvent<TeamsData>(new Action<TeamsData, TeamsData>(this.OnTeamsChanged));
		}

		// Token: 0x0600714F RID: 29007 RVA: 0x000F6824 File Offset: 0x000F4A24
		private void OnDisable()
		{
			if (Main.quitting)
			{
				return;
			}
			GameServerAPI.UnregisterStateChangeEvent<TeamsData>(new Action<TeamsData, TeamsData>(this.OnTeamsChanged));
		}

		// Token: 0x06007150 RID: 29008 RVA: 0x000F6840 File Offset: 0x000F4A40
		private void OnTeamsChanged(TeamsData arg1, TeamsData arg2)
		{
			if (this.teamData == null)
			{
				return;
			}
			TeamData teamData = GameServerAPI.TeamsState.Find(this.teamData.id);
			if (teamData == null)
			{
				return;
			}
			this.OnBeforeShow(new TeamDetailView.ViewData
			{
				teamData = teamData
			});
		}

		// Token: 0x06007151 RID: 29009 RVA: 0x000F6884 File Offset: 0x000F4A84
		private void FillData()
		{
			for (int i = 0; i < this.memberPanels.Count; i++)
			{
				this.memberPanels[i].OnClickToChange = new Action<TeamMemberPanel>(this.OnClickPanel);
				this.memberPanels[i].OnClickToView = new Action<TeamMemberPanel>(this.OnViewPanel);
				this.memberPanels[i].SetInfo(this.teamData.fighters[i]);
			}
			int pos;
			int pos2;
			for (pos = 0; pos < this.memberSlots.Count; pos = pos2 + 1)
			{
				TeamMemberData teamMemberData = this.teamData.fighters.FirstOrDefault((TeamMemberData x) => x.position == pos);
				this.memberSlots[pos].OnClickSlot = new Action<TeamMemberSlot>(this.OnClickSlot);
				this.memberSlots[pos].OnHoldSlot = new Action<TeamMemberSlot>(this.OnHoldSlot);
				this.memberSlots[pos].SetHighlight(false);
				if (teamMemberData == null)
				{
					teamMemberData = new TeamMemberData
					{
						position = pos
					};
				}
				this.memberSlots[pos].SetInfo(teamMemberData);
				pos2 = pos;
			}
			this.CheckSavable();
		}

		// Token: 0x06007152 RID: 29010 RVA: 0x000F69E8 File Offset: 0x000F4BE8
		private void OnClickSlot(TeamMemberSlot slot)
		{
			if (this.currentSlot != null)
			{
				if (slot == this.currentSlot)
				{
					this.UnSelectAxie();
				}
				else if (slot.data.IsValid)
				{
					this.hasChanges = true;
					TeamMemberData data = this.currentSlot.data;
					TeamMemberData data2 = slot.data;
					int position = data.position;
					int position2 = data2.position;
					data.position = position2;
					data2.position = position;
					slot.SetInfo(data);
					slot.SetHighlight(false);
					this.currentSlot.SetInfo(data2);
					this.currentSlot.SetHighlight(false);
					this.currentSlot = null;
					this.ClearAllTarget();
				}
				else
				{
					this.hasChanges = true;
					TeamMemberData data3 = this.currentSlot.data;
					data3.position = slot.data.position;
					slot.SetInfo(data3);
					this.currentSlot.SetInfo(new TeamMemberData
					{
						position = this.memberSlots.IndexOf(this.currentSlot)
					});
					this.currentSlot.SetHighlight(false);
					this.currentSlot = null;
					this.ClearAllTarget();
				}
			}
			else
			{
				if (slot.data.IsValid)
				{
					this.currentSlot = slot;
					this.currentSlot.SetHighlight(true);
					using (List<TeamMemberSlot>.Enumerator enumerator = this.memberSlots.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							TeamMemberSlot teamMemberSlot = enumerator.Current;
							teamMemberSlot.SetAsTarget(teamMemberSlot != this.currentSlot);
						}
						goto IL_1BB;
					}
				}
				if (this.teamData.fighters.Count((TeamMemberData x) => x.IsValid) < 3)
				{
					this.ChooseAxieForPosition(slot.data.position);
				}
			}
			IL_1BB:
			this.SyncSlotsAndPanels();
		}

		// Token: 0x06007153 RID: 29011 RVA: 0x000F6BC8 File Offset: 0x000F4DC8
		private void UnSelectAxie()
		{
			if (this.currentSlot != null)
			{
				this.currentSlot.SetHighlight(false);
				this.currentSlot = null;
			}
			this.ClearAllTarget();
		}

		// Token: 0x06007154 RID: 29012 RVA: 0x000F6BF1 File Offset: 0x000F4DF1
		private void OnHoldSlot(TeamMemberSlot slot)
		{
			this.ChooseAxieForPosition(slot.data.position);
		}

		// Token: 0x06007155 RID: 29013 RVA: 0x000F6C04 File Offset: 0x000F4E04
		private void OnClickPanel(TeamMemberPanel memberPanel)
		{
			this.ChooseAxieForPosition(memberPanel.data.position);
		}

		// Token: 0x06007156 RID: 29014 RVA: 0x000F6C18 File Offset: 0x000F4E18
		private void OnViewPanel(TeamMemberPanel memberPanel)
		{
			AxieData axieData = GameServerAPI.AxiesData.Find(memberPanel.data.PackedId);
			UnitySingleton<UIManager>.instance.Show("NewUI/AxieProfile", LayerType.Panel, ViewTransitionType.Active, null, new AxieProfileView.ViewData
			{
				axieData = axieData
			}, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
		}

		// Token: 0x06007157 RID: 29015 RVA: 0x000F6C68 File Offset: 0x000F4E68
		private void ClearAllTarget()
		{
			foreach (TeamMemberSlot teamMemberSlot in this.memberSlots)
			{
				teamMemberSlot.SetAsTarget(false);
			}
		}

		// Token: 0x06007158 RID: 29016 RVA: 0x000F6CBC File Offset: 0x000F4EBC
		private void ChooseAxieForPosition(int position)
		{
			int index = -1;
			TeamMemberData teamMemberData = this.teamData.fighters.FirstOrDefault((TeamMemberData x) => x.position == position);
			if (teamMemberData != null)
			{
				index = this.teamData.fighters.IndexOf(teamMemberData);
			}
			else
			{
				this.teamData.SortMembers();
				for (int i = 0; i < this.teamData.fighters.Count; i++)
				{
					if (!this.teamData.fighters[i].IsValid)
					{
						index = i;
						break;
					}
				}
			}
			if (index < 0 || index >= 3)
			{
				Log.Error(string.Format("Invalid index: {0} when position = {1}", index, position), null);
				return;
			}
			DataFilter<AxieData> dataFilter = new DataFilter<AxieData>();
			HashSet<long> ignoreIds = dataFilter.GetRuleAndModify<AxieFilterByIgnoreList>().ignoreIds;
			foreach (TeamMemberData teamMemberData2 in this.teamData.fighters)
			{
				ignoreIds.Add(teamMemberData2.id);
			}
			dataFilter.GetRuleAndModify<AxieFilterByDelegation>().HideDelegating = true;
			UnitySingleton<UIManager>.instance.ShowPanel("NewUI/MyAxies", new MyAxiesView.ViewData
			{
				filter = dataFilter,
				showMode = MyAxiesView.ShowMode.Selection,
				onSelectAxie = delegate(MyAxiesView view, AxieData axieData)
				{
					TeamMemberData teamMemberData3 = TeamMemberData.Clone(axieData);
					teamMemberData3.position = position;
					this.teamData.fighters[index] = teamMemberData3;
					this.SetAxie(index, position, teamMemberData3);
					view.Hide();
				}
			}, null, null);
		}

		// Token: 0x06007159 RID: 29017 RVA: 0x000F6E4C File Offset: 0x000F504C
		private void SetAxie(int index, int position, TeamMemberData data)
		{
			this.hasChanges = true;
			this.memberPanels[index].SetInfo(data);
			this.memberSlots[position].SetInfo(data);
			this.SyncSlotsAndPanels();
			this.roninSpiritView.SetData(this.teamData.roninSpirit, this.teamData.haveAxieLocked);
			this.CheckSavable();
		}

		// Token: 0x0600715A RID: 29018 RVA: 0x000F6EB4 File Offset: 0x000F50B4
		private void SyncSlotsAndPanels()
		{
			this.teamData.SortMembers();
			for (int i = 0; i < this.teamData.fighters.Count; i++)
			{
				TeamMemberData teamMemberData = this.teamData.fighters[i];
				if (this.memberPanels[i].data != teamMemberData)
				{
					this.memberPanels[i].SetInfo(teamMemberData);
				}
			}
			this.CheckSavable();
		}

		// Token: 0x0600715B RID: 29019 RVA: 0x000F6F28 File Offset: 0x000F5128
		private void CheckSavable()
		{
			bool flag = true;
			for (int i = 0; i < this.teamData.fighters.Count; i++)
			{
				TeamMemberData teamMemberData = this.teamData.fighters[i];
				string id = teamMemberData.Id;
				teamMemberData.ownership = DelegationUtils.GetMyAxieOwnership(id);
				if (teamMemberData.ownership != null)
				{
					if (teamMemberData.IsDelegating())
					{
						flag = false;
						break;
					}
					if (teamMemberData.IsDelegated() && teamMemberData.IsDelegationExpired())
					{
						flag = false;
						break;
					}
					if (teamMemberData.IsExceedMaxMorph())
					{
						flag = false;
						break;
					}
				}
			}
			this.btnSave.SetInteractable(flag);
			this.tooltipExclaimSave.SafeEnable(!flag);
		}

		// Token: 0x0600715C RID: 29020 RVA: 0x000F6FC6 File Offset: 0x000F51C6
		public void OnClose()
		{
			if (this.hasChanges)
			{
				UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.warning, I2L.discard_changes_question, false, I2L.discard, I2L.cancel, delegate(bool ok)
				{
					if (ok)
					{
						this.Hide();
						SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("team_discard", "team_new"));
					}
				}, true);
				return;
			}
			this.Hide();
		}

		// Token: 0x0600715D RID: 29021 RVA: 0x000F7004 File Offset: 0x000F5204
		public void OnSave()
		{
			if (this.teamData.fighters.Count((TeamMemberData x) => x.IsValid) < 3)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_team, true, null, true);
				return;
			}
			string text = this.inputTeamName.text.IsOk() ? this.inputTeamName.text : ((TMP_Text)this.inputTeamName.placeholder).text;
			if (text.Trim().IsOk())
			{
				this.Save(text);
				return;
			}
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.invalid_team_name, true, null, true);
		}

		// Token: 0x0600715E RID: 29022 RVA: 0x000F70C0 File Offset: 0x000F52C0
		private void Save(string teamName)
		{
			this.teamData.name = teamName;
			UnitySingleton<UIManager>.instance.ShowLoading(base.viewProperty.Name, -1f, null);
			if (this.isNew)
			{
				GameServerAPI.Dispatch(FluxActions.CreateTeam(this.teamData), new Action<FluxAction>(this.OnUpsertTeamCallback));
				SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("team_save", "team_new"));
				return;
			}
			GameServerAPI.Dispatch(FluxActions.UpdateTeam(this.teamData), new Action<FluxAction>(this.OnUpsertTeamCallback));
		}

		// Token: 0x0600715F RID: 29023 RVA: 0x000F714C File Offset: 0x000F534C
		private void OnUpsertTeamCallback(FluxAction fluxAction)
		{
			UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
			if (fluxAction.error != null)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.save_team_fail, true, new UnityAction(this.Hide), true);
				return;
			}
			TeamData data = JsonConvert.DeserializeObject<TeamData>(fluxAction.response, GameDefines.serializerSettings);
			this.hasChanges = false;
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.success, I2L.save_team_success, true, delegate()
			{
				this.Hide();
				Action<int> action = this.onHiden;
				if (action != null)
				{
					action(data.id);
				}
				this.onHiden = null;
			}, true);
			SignalHub.Emit<AxieTeamCreateSignal>(new AxieTeamCreateSignal
			{
				axies = data.fighters
			});
		}

		// Token: 0x06007160 RID: 29024 RVA: 0x000F7204 File Offset: 0x000F5404
		public void OnClickEditTeamName()
		{
			if (this.teamData == null || this.isNew)
			{
				return;
			}
			UnitySingleton<UIManager>.instance.Show("CommonPromt", LayerType.Popup, ViewTransitionType.Active, null, new CommonPromt.ViewData
			{
				defaultValue = this.teamData.name,
				minLength = new int?(1),
				maxLength = new int?(255),
				title = I2L.new_team_name,
				onOk = delegate(string str)
				{
					TeamData teamData = JsonConvert.DeserializeObject<TeamData>(JsonConvert.SerializeObject(this.teamData));
					teamData.name = str;
					GameServerAPI.Dispatch(FluxActions.UpdateTeam(teamData), new Action<FluxAction>(this.OnChangeTeamNameCallBack));
				}
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007161 RID: 29025 RVA: 0x000F7290 File Offset: 0x000F5490
		private void OnChangeTeamNameCallBack(FluxAction fluxAction)
		{
			UnitySingleton<UIManager>.instance.HideLoading(base.viewProperty.Name);
			if (fluxAction.error != null)
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.edit_team_name_fail, true, null, true);
				return;
			}
			TeamData teamData = JsonConvert.DeserializeObject<TeamData>(fluxAction.response, GameDefines.serializerSettings);
			this.teamData.name = teamData.name;
			this.tmpTitle.SafeText(this.teamData.name);
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.success, I2L.edit_team_name_success, true, null, true);
		}

		// Token: 0x04002EFB RID: 12027
		public TextMeshProUGUI tmpTitle;

		// Token: 0x04002EFC RID: 12028
		public List<TeamMemberPanel> memberPanels;

		// Token: 0x04002EFD RID: 12029
		public List<TeamMemberSlot> memberSlots;

		// Token: 0x04002EFE RID: 12030
		private TeamMemberSlot currentSlot;

		// Token: 0x04002EFF RID: 12031
		private bool hasChanges;

		// Token: 0x04002F00 RID: 12032
		private bool isNew;

		// Token: 0x04002F01 RID: 12033
		public Action<int> onHiden;

		// Token: 0x04002F02 RID: 12034
		private TeamData teamData;

		// Token: 0x04002F03 RID: 12035
		private TeamDetailView.ViewData viewData;

		// Token: 0x04002F04 RID: 12036
		[SerializeField]
		private TextMeshProUGUI saveTxt;

		// Token: 0x04002F05 RID: 12037
		[SerializeField]
		private Button btnEditTeamName;

		// Token: 0x04002F06 RID: 12038
		[SerializeField]
		private RoninSpiritView roninSpiritView;

		// Token: 0x04002F07 RID: 12039
		[SerializeField]
		private TMP_InputField inputTeamName;

		// Token: 0x04002F08 RID: 12040
		[SerializeField]
		private StatefulButton btnSave;

		// Token: 0x04002F09 RID: 12041
		[SerializeField]
		private TooltipSource tooltipExclaimSave;

		// Token: 0x02000C8E RID: 3214
		public class ViewData
		{
			// Token: 0x04002F0A RID: 12042
			public TeamData teamData;
		}
	}
}
