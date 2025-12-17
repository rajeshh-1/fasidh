using System;
using System.Collections;
using System.Collections.Generic;
using Analytic;
using Axie.UITransition;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000DA7 RID: 3495
	public class RpsSelectRpsView : BaseUIView
	{
		// Token: 0x060077BC RID: 30652 RVA: 0x0010B558 File Offset: 0x00109758
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (RpsSelectRpsView.ViewData)initData;
			this.lastDraw.SafeActive(this.viewData.isLastDraw);
			this.toggles.ForEach(delegate(Toggle toggle)
			{
				toggle.SetIsOnWithoutNotify(false);
				toggle.interactable = true;
			});
			this.toggleGroup.allowSwitchOff = true;
			this.rpsViews.ForEach(delegate(RpsView x)
			{
				x.isOn = false;
			});
			ValueTuple<TeamData, TeamData> teams = this.viewData.rpsData.GetTeams();
			TeamData item = teams.Item1;
			TeamData item2 = teams.Item2;
			this.leftTeam.InitWithMorphGene(item, true, this.viewData.rpsData.queueMode);
			this.rightTeam.InitWithMorphGene(item2, false, this.viewData.rpsData.queueMode);
			UnitySingleton<AudioManager>.instance.PlaySfxSound("rps_start", null);
		}

		// Token: 0x060077BD RID: 30653 RVA: 0x0010B64E File Offset: 0x0010984E
		protected override void OnShown()
		{
			base.OnShown();
			this.transitionController.TriggerTransition("transition_in");
		}

		// Token: 0x060077BE RID: 30654 RVA: 0x0010B666 File Offset: 0x00109866
		public IEnumerator startClock()
		{
			WaitForSeconds wait = new WaitForSeconds(1f);
			int counter;
			int num;
			for (counter = HttpConstants.Current.rps.timeoutSelectRps; counter > 0; counter = num - 1)
			{
				this.tmpTimer.SafeText(counter.ToString());
				yield return wait;
				num = counter;
			}
			this.tmpTimer.SafeText(counter.ToString());
			yield break;
		}

		// Token: 0x060077BF RID: 30655 RVA: 0x0010B678 File Offset: 0x00109878
		public void OnSelectRPS(RpsView rps)
		{
			if (!rps.isOn)
			{
				return;
			}
			this.toggles.ForEach(delegate(Toggle toggle)
			{
				if (!toggle.isOn)
				{
					toggle.interactable = false;
				}
			});
			this.toggleGroup.allowSwitchOff = false;
			Action<RequestJson> requester = this.viewData.requester;
			if (requester != null)
			{
				requester(RequestJsons.RpsSelectRps(rps.rps.ToString()));
			}
			UnitySingleton<AnalyticManager>.instance.AddEvent(EventTypes.track, new
			{
				choice = rps.rps,
				rank = GameServerAPI.ProfileState.rank,
				tier = GameServerAPI.ProfileState.tier
			}, AnalyticEvents.RpsSelectRps, "lobby_arena");
		}

		// Token: 0x04003299 RID: 12953
		public GameObject lastDraw;

		// Token: 0x0400329A RID: 12954
		public TextMeshProUGUI tmpTimer;

		// Token: 0x0400329B RID: 12955
		public List<Toggle> toggles = new List<Toggle>();

		// Token: 0x0400329C RID: 12956
		public ToggleGroup toggleGroup;

		// Token: 0x0400329D RID: 12957
		public TeamAvatarView leftTeam;

		// Token: 0x0400329E RID: 12958
		public TeamAvatarView rightTeam;

		// Token: 0x0400329F RID: 12959
		public List<RpsView> rpsViews = new List<RpsView>();

		// Token: 0x040032A0 RID: 12960
		public UITransitionController transitionController;

		// Token: 0x040032A1 RID: 12961
		private RpsSelectRpsView.ViewData viewData;

		// Token: 0x02000DA8 RID: 3496
		public class ViewData
		{
			// Token: 0x040032A2 RID: 12962
			public Action<RequestJson> requester;

			// Token: 0x040032A3 RID: 12963
			public RpsStartedData rpsData;

			// Token: 0x040032A4 RID: 12964
			public bool isLastDraw;
		}
	}
}
