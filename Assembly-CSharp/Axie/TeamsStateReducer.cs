using System;
using AxieCore.Singleton;
using AxieMixer.Unity.Helper;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200105A RID: 4186
	public class TeamsStateReducer : TheReducer<TeamsData>
	{
		// Token: 0x06008194 RID: 33172 RVA: 0x001277A8 File Offset: 0x001259A8
		protected override TeamsData Reduce(TeamsData state, FluxAction action)
		{
			switch (action.GetActionType())
			{
			case FluxActions.Type.CreateTeam:
			case FluxActions.Type.UpdateTeam:
			case FluxActions.Type.CreateFakeTeam:
			case FluxActions.Type.UpdateFakeTeam:
			case FluxActions.Type.GetMyTeam:
				if (action.response.IsOk())
				{
					TeamData teamData = JsonConvert.DeserializeObject<TeamData>(action.response);
					if (teamData != null)
					{
						teamData.fighters.ForEach(delegate(TeamMemberData x)
						{
							x.userID = GameServerAPI.LoginState.userID;
						});
						TeamsData teamsData = new TeamsData();
						teamsData.Add(teamData);
						teamsData.MergeOld(state);
						foreach (TeamData teamData2 in teamsData.Items)
						{
							foreach (TeamMemberData teamMemberData in teamData2.fighters)
							{
								UnitySingleton<GeneStore>.instance.Cache(teamMemberData.PackedId, teamMemberData.genesBigInt);
							}
						}
						return teamsData;
					}
				}
				break;
			case FluxActions.Type.DeleteTeam:
				if (action.response.IsOk() && action.ContainsKey("teamID"))
				{
					int teamID = int.Parse(action["teamID"].ToString());
					TeamsData teamsData2 = new TeamsData();
					teamsData2.MergeOld(state);
					teamsData2.RemoveAll((TeamData x) => x.id == teamID);
					ClientData.CommonData.DeleteMyTeam(teamID);
					ClientData.CommonData.SetActiveTeamIfNeed();
					Runner.RunAfterFrames(1, new Action(ClientData.CheckSave), null);
					return teamsData2;
				}
				break;
			case FluxActions.Type.GetMyTeams:
				if (action.response.IsOk())
				{
					TeamsData teamsData3 = JsonConvert.DeserializeObject<TeamsData>(action.response);
					if (teamsData3 != null)
					{
						teamsData3.Items.ForEach(delegate(TeamData t)
						{
							t.fighters.ForEach(delegate(TeamMemberData x)
							{
								x.userID = GameServerAPI.LoginState.userID;
							});
						});
						teamsData3.MergeOld(state);
						return teamsData3;
					}
				}
				break;
			}
			return state;
		}
	}
}
