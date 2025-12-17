using System;
using System.Linq;
using Axie.UITransition;
using UIManagement;

namespace Axie
{
	// Token: 0x02000DA4 RID: 3492
	public class RpsResultView : BaseUIView
	{
		// Token: 0x060077B3 RID: 30643 RVA: 0x0010B398 File Offset: 0x00109598
		protected override void OnBeforeShow(object initData)
		{
			this.rpsData = (RpsStartedData)initData;
			if (this.rpsData != null && this.rpsData.client_ids.Length == 2)
			{
				this.leftAvatarView.SetInfo(GameServerAPI.ProfileState);
				string id = this.rpsData.client_ids.FirstOrDefault((string x) => x != GameServerAPI.LoginState.userID);
				AddressBookStateCache.GetProfile(id, delegate(IProfileData profileData)
				{
					IProfileData profileData2 = profileData;
					if (profileData == null)
					{
						ProfileData profileData3 = new ProfileData();
						profileData3.userID = id;
						profileData2 = profileData3;
						profileData3.name = id;
					}
					IProfileData profileData4 = profileData2;
					if (!HttpConstants.Current.battle.rpsName)
					{
						profileData4.name = string.Empty;
					}
					this.rightAvatarView.SetInfo(profileData4);
				});
				ValueTuple<TeamData, TeamData> teams = this.rpsData.GetTeams();
				TeamData item = teams.Item1;
				TeamData item2 = teams.Item2;
				this.leftTeam.InitWithMorphGene(item, true, this.rpsData.queueMode);
				this.rightTeam.InitWithMorphGene(item2, false, this.rpsData.queueMode);
			}
		}

		// Token: 0x060077B4 RID: 30644 RVA: 0x0010B480 File Offset: 0x00109680
		protected override void OnShown()
		{
			base.OnShown();
			this.transitionController.TriggerTransition("transition_in");
		}

		// Token: 0x060077B5 RID: 30645 RVA: 0x0010B498 File Offset: 0x00109698
		public void Show(string left, string right)
		{
			RPS rps;
			Enum.TryParse<RPS>(left.ToLower(), out rps);
			RPS rps2;
			Enum.TryParse<RPS>(right.ToLower(), out rps2);
			this.leftRpsView.rps = rps;
			this.rightRpsView.rps = rps2;
		}

		// Token: 0x0400328D RID: 12941
		public PlayerProfileView leftAvatarView;

		// Token: 0x0400328E RID: 12942
		public RpsView leftRpsView;

		// Token: 0x0400328F RID: 12943
		public TeamAvatarView leftTeam;

		// Token: 0x04003290 RID: 12944
		public PlayerProfileView rightAvatarView;

		// Token: 0x04003291 RID: 12945
		public RpsView rightRpsView;

		// Token: 0x04003292 RID: 12946
		public TeamAvatarView rightTeam;

		// Token: 0x04003293 RID: 12947
		public UITransitionController transitionController;

		// Token: 0x04003294 RID: 12948
		private RpsStartedData rpsData;
	}
}
