using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Axie;
using AxieCore.Singleton;
using Core;
using MissionUI.Common;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MissionUIV2
{
	// Token: 0x020000BB RID: 187
	public class MissionHubView : BaseUIView
	{
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0000FFDF File Offset: 0x0000E1DF
		private UserMissionData MissionData
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<UserMissionData>(null);
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0000FFEC File Offset: 0x0000E1EC
		private void Awake()
		{
			this.buttonClose.onClick.AddListener(delegate
			{
				this.Hide();
			});
			this.groupTabManager.TabChanged = new Action<string>(this.OnGroupChanged);
			this.missionMainView.SetMissionClaimClick(new Action<Mission.Quest>(this.OnMissionClaimClicked));
			this.milestoneDetailView.SetClaimAction(new Action<Mission.Milestone>(this.OnMilestoneClaimClicked));
			this.buttonMissionClaimAll.gameObject.SetActive(HttpConstants.Current.mission.enableMissionClaimAll);
			this.buttonMissionClaimAll.onClick.AddListener(new UnityAction(this.OnMissionClaimAllClicked));
			this.buttonMilestoneClaimAll.gameObject.SetActive(HttpConstants.Current.mission.enableMilestoneClaimAll);
			this.buttonMilestoneClaimAll.onClick.AddListener(new UnityAction(this.OnMilestoneClaimAllClicked));
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x000100D0 File Offset: 0x0000E2D0
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			Env.Mission mission = HttpConstants.Current.mission;
			bool flag = Time.realtimeSinceStartup - (float)MissionHubView.lastReloadTime >= (float)mission.secondToReloadData | this.MissionData.Count > 0 | this.MissionData.AnyExpireMission();
			SequenceJobs sequenceJobs = new SequenceJobs("Fetch Mission Jobs");
			if (flag)
			{
				sequenceJobs.Add(new Job[]
				{
					new LambdaJob(new Action(this.HideAllUI))
				});
				sequenceJobs.Add(new Job[]
				{
					new GetMissionListJob()
				});
				sequenceJobs.Add(new Job[]
				{
					new LambdaJob(new Action(this.ReloadAllUI))
				});
			}
			else
			{
				sequenceJobs.Add(new Job[]
				{
					new MissionHubView.WaitForFramesJob(1)
				});
				sequenceJobs.Add(new Job[]
				{
					new LambdaJob(new Action(this.SortMissionData))
				});
				sequenceJobs.Add(new Job[]
				{
					new LambdaJob(new Action(this.ReloadAllUI))
				});
			}
			sequenceJobs.Start();
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000101E0 File Offset: 0x0000E3E0
		private void HideAllUI()
		{
			this.disableDuringLoadingGOs.ForEach(delegate(GameObject go)
			{
				go.SetActive(false);
			});
			UnitySingleton<UIManager>.instance.ShowLoading("", -1f, null);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00010230 File Offset: 0x0000E430
		private void ReloadAllUI()
		{
			try
			{
				this.disableDuringLoadingGOs.ForEach(delegate(GameObject go)
				{
					go.SetActive(true);
				});
				this.InitUI();
			}
			catch (Exception exception)
			{
				this.Hide();
				UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, I2L.error_resources_notFound, true, null, true);
				Debug.LogException(exception);
			}
			finally
			{
				UnitySingleton<UIManager>.instance.HideLoading("");
			}
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000102C0 File Offset: 0x0000E4C0
		private void SortMissionData()
		{
			this.MissionData.ForEach(delegate(Mission mission)
			{
				mission.SortQuestsAndMilestones();
			});
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000102ED File Offset: 0x0000E4ED
		protected override void OnBeforeHide()
		{
			base.OnBeforeHide();
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x000102F8 File Offset: 0x0000E4F8
		private void InitUI()
		{
			this.groupTabManager.ClearTabs();
			foreach (Mission mission in this.MissionData)
			{
				this.groupTabManager.CreateTab(mission.id).SetName(I2L.SafeGet("Mission/mission_tab_" + mission.id, mission.id.ToLower(), null));
			}
			this.groupTabManager.SelectTab(this.lastSelectTabIndex, true);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00010394 File Offset: 0x0000E594
		private void AutoChooseSelectingMilestoneId(bool force = false)
		{
			string id = this.groupTabManager.ActiveTab.Id;
			Mission mission = this.MissionData.Get(id);
			if (mission.milestones.Count == 0)
			{
				return;
			}
			if (!force && this.selectingMilestoneIds.ContainsKey(id))
			{
				return;
			}
			List<Mission.Milestone> milestones = mission.milestones;
			int num = milestones.FindLastIndex((Mission.Milestone milestone) => mission.GetState(milestone) == Mission.State.Claimed);
			int selectingId;
			this.selectingMilestoneIds.TryGetValue(id, out selectingId);
			int num2 = milestones.FindIndex((Mission.Milestone milestone) => milestone.index == selectingId);
			if (num >= 0 && num < milestones.Count - 1)
			{
				num2 = num + 1;
			}
			num2 = Mathf.Clamp(num2, 0, milestones.Count - 1);
			this.selectingMilestoneIds[id] = milestones[num2].index;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00010474 File Offset: 0x0000E674
		private void OnGroupChanged(string type)
		{
			string spritePointName = HttpConstants.Current.mission.GetSpritePointName(type);
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(spritePointName, delegate(string s, Sprite sprite)
			{
				this.currentSprPoint = sprite;
				this.UpdateMissionUI();
				this.UpdateTabBadges();
				this.UpdateMilestoneUI(false);
			}, spritePointName);
			this.lastSelectTabIndex = this.groupTabManager.ActiveTabIndex;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x000104BC File Offset: 0x0000E6BC
		private void OnMissionClaimClicked(Mission.Quest quest)
		{
			MissionHubView.<OnMissionClaimClicked>d__24 <OnMissionClaimClicked>d__;
			<OnMissionClaimClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnMissionClaimClicked>d__.<>4__this = this;
			<OnMissionClaimClicked>d__.quest = quest;
			<OnMissionClaimClicked>d__.<>1__state = -1;
			<OnMissionClaimClicked>d__.<>t__builder.Start<MissionHubView.<OnMissionClaimClicked>d__24>(ref <OnMissionClaimClicked>d__);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x000104FC File Offset: 0x0000E6FC
		private void OnMissionClaimAllClicked()
		{
			MissionHubView.<OnMissionClaimAllClicked>d__25 <OnMissionClaimAllClicked>d__;
			<OnMissionClaimAllClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnMissionClaimAllClicked>d__.<>4__this = this;
			<OnMissionClaimAllClicked>d__.<>1__state = -1;
			<OnMissionClaimAllClicked>d__.<>t__builder.Start<MissionHubView.<OnMissionClaimAllClicked>d__25>(ref <OnMissionClaimAllClicked>d__);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00010534 File Offset: 0x0000E734
		private void OnMilestoneClaimAllClicked()
		{
			MissionHubView.<OnMilestoneClaimAllClicked>d__26 <OnMilestoneClaimAllClicked>d__;
			<OnMilestoneClaimAllClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnMilestoneClaimAllClicked>d__.<>4__this = this;
			<OnMilestoneClaimAllClicked>d__.<>1__state = -1;
			<OnMilestoneClaimAllClicked>d__.<>t__builder.Start<MissionHubView.<OnMilestoneClaimAllClicked>d__26>(ref <OnMilestoneClaimAllClicked>d__);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001056C File Offset: 0x0000E76C
		private void OnMilestoneClicked(Mission.Milestone milestone)
		{
			string id = this.groupTabManager.ActiveTab.Id;
			this.selectingMilestoneIds[id] = milestone.index;
			this.UpdateMilestoneUI(false);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x000105A4 File Offset: 0x0000E7A4
		private void OnMilestoneClaimClicked(Mission.Milestone milestone)
		{
			MissionHubView.<OnMilestoneClaimClicked>d__28 <OnMilestoneClaimClicked>d__;
			<OnMilestoneClaimClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnMilestoneClaimClicked>d__.<>4__this = this;
			<OnMilestoneClaimClicked>d__.milestone = milestone;
			<OnMilestoneClaimClicked>d__.<>1__state = -1;
			<OnMilestoneClaimClicked>d__.<>t__builder.Start<MissionHubView.<OnMilestoneClaimClicked>d__28>(ref <OnMilestoneClaimClicked>d__);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000105E4 File Offset: 0x0000E7E4
		private void UpdateTabBadges()
		{
			UserMissionData missionData = this.MissionData;
			foreach (MissionTab missionTab in this.groupTabManager.Tabs)
			{
				Mission mission = missionData.Get(missionTab.Id);
				missionTab.ShowBadge(mission.HasAnyClaimableRewards());
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00010658 File Offset: 0x0000E858
		private void UpdateMissionUI()
		{
			string id = this.groupTabManager.ActiveTab.Id;
			Mission mission = this.MissionData.Get(id);
			this.missionMainView.SetData(mission);
			this.buttonMissionClaimAll.interactable = mission.HasAnyClaimableMissionRewards();
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x000106A0 File Offset: 0x0000E8A0
		private void UpdateMilestoneUI(bool force = false)
		{
			string id = this.groupTabManager.ActiveTab.Id;
			Mission mission = this.MissionData.Get(id);
			this.milestoneListView.SetData(mission, this.currentSprPoint, new Action<Mission.Milestone>(this.OnMilestoneClicked));
			this.AutoChooseSelectingMilestoneId(force);
			this.milestoneDetailView.SetData(mission, this.currentSprPoint);
			this.buttonMilestoneClaimAll.interactable = mission.HasAnyClaimableMilestoneRewards();
			int num;
			if (this.selectingMilestoneIds.TryGetValue(id, out num))
			{
				this.textNoMilestone.gameObject.SetActive(false);
				this.milestoneDetailView.gameObject.SetActive(true);
				this.milestoneListView.SelectMilestone(num);
				this.milestoneDetailView.SelectMilestone(num);
				if (force)
				{
					this.milestoneListView.FocusOnSelectingCell();
					return;
				}
			}
			else
			{
				this.textNoMilestone.text = I2L.mission_hub_no_milestone;
				this.textNoMilestone.gameObject.SetActive(true);
				this.milestoneDetailView.gameObject.SetActive(false);
			}
		}

		// Token: 0x04000331 RID: 817
		private static long lastReloadTime;

		// Token: 0x04000332 RID: 818
		[SerializeField]
		private Button buttonClose;

		// Token: 0x04000333 RID: 819
		[SerializeField]
		private Button buttonMissionClaimAll;

		// Token: 0x04000334 RID: 820
		[SerializeField]
		private Button buttonMilestoneClaimAll;

		// Token: 0x04000335 RID: 821
		[SerializeField]
		private TMP_Text textNoMilestone;

		// Token: 0x04000336 RID: 822
		[SerializeField]
		private MissionTabManager groupTabManager;

		// Token: 0x04000337 RID: 823
		[SerializeField]
		private MissionMainView missionMainView;

		// Token: 0x04000338 RID: 824
		[SerializeField]
		private MissionMilestoneDetailView milestoneDetailView;

		// Token: 0x04000339 RID: 825
		[SerializeField]
		private MissionMilestoneListView milestoneListView;

		// Token: 0x0400033A RID: 826
		[SerializeField]
		private List<GameObject> disableDuringLoadingGOs;

		// Token: 0x0400033B RID: 827
		private Sprite currentSprPoint;

		// Token: 0x0400033C RID: 828
		private int lastSelectTabIndex;

		// Token: 0x0400033D RID: 829
		private Dictionary<string, int> selectingMilestoneIds = new Dictionary<string, int>();

		// Token: 0x020000BC RID: 188
		private class WaitForFramesJob : CoroutineJob
		{
			// Token: 0x060005FD RID: 1533 RVA: 0x000107D5 File Offset: 0x0000E9D5
			public WaitForFramesJob(int numFrame)
			{
				this.numFrame = numFrame;
			}

			// Token: 0x060005FE RID: 1534 RVA: 0x000107E4 File Offset: 0x0000E9E4
			protected override IEnumerator ExecuteCoroutine()
			{
				int num;
				for (int i = 0; i < this.numFrame; i = num + 1)
				{
					yield return null;
					num = i;
				}
				yield break;
			}

			// Token: 0x0400033E RID: 830
			private readonly int numFrame;
		}
	}
}
