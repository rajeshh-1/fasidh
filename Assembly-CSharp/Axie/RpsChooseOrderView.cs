using System;
using System.Collections;
using System.Collections.Generic;
using Analytic;
using AxieCore.Singleton;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D9F RID: 3487
	public class RpsChooseOrderView : BaseUIView
	{
		// Token: 0x060077A2 RID: 30626 RVA: 0x0010B0E8 File Offset: 0x001092E8
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (RpsChooseOrderView.ViewData)initData;
			this.toggleGroup.allowSwitchOff = true;
			this.toggles.ForEach(delegate(Toggle toggle)
			{
				toggle.SetIsOnWithoutNotify(false);
				toggle.interactable = true;
			});
			ValueTuple<TeamData, TeamData> teams = this.viewData.rpsData.GetTeams();
			TeamData item = teams.Item1;
			TeamData item2 = teams.Item2;
			this.leftTeam.InitWithMorphVfx(item, true, this.viewData.rpsData.queueMode);
			this.rightTeam.InitWithMorphVfx(item2, false, this.viewData.rpsData.queueMode);
			UnitySingleton<AudioManager>.instance.PlaySfxSound("rps_start", null);
		}

		// Token: 0x060077A3 RID: 30627 RVA: 0x0010B19E File Offset: 0x0010939E
		public IEnumerator startClock()
		{
			WaitForSeconds wait = new WaitForSeconds(1f);
			int counter;
			int num;
			for (counter = HttpConstants.Current.rps.timeoutSelectOrder; counter > 0; counter = num - 1)
			{
				this.tmpTimer.SafeText(counter.ToString());
				yield return wait;
				num = counter;
			}
			this.tmpTimer.SafeText(counter.ToString());
			yield break;
		}

		// Token: 0x060077A4 RID: 30628 RVA: 0x0010B1B0 File Offset: 0x001093B0
		public void OnSelectOrder(bool goFirst)
		{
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
				requester(RequestJsons.RpsSelectOrder(goFirst));
			}
			UnitySingleton<AnalyticManager>.instance.AddEvent(EventTypes.track, new
			{
				order = (goFirst ? "go_first" : "go_second")
			}, AnalyticEvents.RpsChooseOrder, "lobby_arena");
		}

		// Token: 0x060077A5 RID: 30629 RVA: 0x0010B238 File Offset: 0x00109438
		public void OnSelectNoPreference()
		{
			this.toggleGroup.allowSwitchOff = false;
			Action<RequestJson> requester = this.viewData.requester;
			if (requester != null)
			{
				requester(RequestJsons.RpsSelectNoPreference());
			}
			UnitySingleton<AnalyticManager>.instance.AddEvent(EventTypes.track, new
			{
				order = "no_preference"
			}, AnalyticEvents.RpsChooseOrder, "lobby_arena");
		}

		// Token: 0x0400327A RID: 12922
		public TextMeshProUGUI tmpTimer;

		// Token: 0x0400327B RID: 12923
		public List<Toggle> toggles = new List<Toggle>();

		// Token: 0x0400327C RID: 12924
		public ToggleGroup toggleGroup;

		// Token: 0x0400327D RID: 12925
		public TeamAvatarView leftTeam;

		// Token: 0x0400327E RID: 12926
		public TeamAvatarView rightTeam;

		// Token: 0x0400327F RID: 12927
		private RpsChooseOrderView.ViewData viewData;

		// Token: 0x02000DA0 RID: 3488
		public class ViewData
		{
			// Token: 0x04003280 RID: 12928
			public Action<RequestJson> requester;

			// Token: 0x04003281 RID: 12929
			public RpsStartedData rpsData;
		}
	}
}
