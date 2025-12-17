using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000EDA RID: 3802
	public class RpsStartedData
	{
		// Token: 0x06007B15 RID: 31509 RVA: 0x00112530 File Offset: 0x00110730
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
						genes = keyValuePair.Value,
						genesMetamorph = this.genesMetamorph[keyValuePair.Key]
					});
				}
				else
				{
					teamData2.fighters.Add(new TeamMemberData
					{
						position = teamData2.fighters.Count + 1,
						id = item2,
						axieType = item,
						genes = keyValuePair.Value,
						genesMetamorph = this.genesMetamorph[keyValuePair.Key]
					});
				}
			}
			return new ValueTuple<TeamData, TeamData>(teamData, teamData2);
		}

		// Token: 0x0400361C RID: 13852
		[JsonProperty]
		public string[] client_ids = new string[0];

		// Token: 0x0400361D RID: 13853
		[JsonProperty]
		public Dictionary<string, string> genes = new Dictionary<string, string>();

		// Token: 0x0400361E RID: 13854
		[JsonProperty("genes_metamorph")]
		public Dictionary<string, string> genesMetamorph = new Dictionary<string, string>();

		// Token: 0x0400361F RID: 13855
		[JsonIgnore]
		public string queueMode;
	}
}
