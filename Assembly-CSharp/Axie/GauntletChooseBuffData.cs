using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Axie
{
	// Token: 0x02000ED8 RID: 3800
	public class GauntletChooseBuffData
	{
		// Token: 0x06007B11 RID: 31505 RVA: 0x0011233C File Offset: 0x0011053C
		[return: TupleElementNames(new string[]
		{
			"left",
			"right"
		})]
		public ValueTuple<TeamData, TeamData> GetTeams()
		{
			if (this.genes.Count < 2)
			{
				return new ValueTuple<TeamData, TeamData>(GameServerAPI.TeamsState.Find(ClientData.CommonData.CurrentTeam), null);
			}
			string myUserId = GameServerAPI.LoginState.userID;
			TeamData teamData = new TeamData
			{
				id = 1,
				name = "",
				owner = myUserId,
				fighters = new List<TeamMemberData>()
			};
			TeamData teamData2 = new TeamData
			{
				id = 2,
				name = "",
				owner = this.client_ids.FirstOrDefault((string x) => x != myUserId),
				fighters = new List<TeamMemberData>()
			};
			foreach (KeyValuePair<string, string> keyValuePair in this.genes)
			{
				ValueTuple<AxieType, long, string> valueTuple = keyValuePair.Key.UnpackId();
				AxieType item = valueTuple.Item1;
				long item2 = valueTuple.Item2;
				if (valueTuple.Item3 == myUserId)
				{
					teamData.fighters.Add(new TeamMemberData
					{
						position = teamData.fighters.Count + 1,
						id = item2,
						axieType = item,
						genes = keyValuePair.Value
					});
				}
				else
				{
					teamData2.fighters.Add(new TeamMemberData
					{
						position = teamData2.fighters.Count + 1,
						id = item2,
						axieType = item,
						genes = keyValuePair.Value
					});
				}
			}
			return new ValueTuple<TeamData, TeamData>(teamData, teamData2);
		}

		// Token: 0x04003617 RID: 13847
		public string[] client_ids = new string[0];

		// Token: 0x04003618 RID: 13848
		public Dictionary<string, string> genes = new Dictionary<string, string>();

		// Token: 0x04003619 RID: 13849
		public string[] game_buff_candidates = new string[0];

		// Token: 0x0400361A RID: 13850
		public int reroll_chances;
	}
}
