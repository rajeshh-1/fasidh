using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000F3D RID: 3901
	public class TeamsData : UserResponseData<TeamData>
	{
		// Token: 0x06007CFB RID: 31995 RVA: 0x001169AC File Offset: 0x00114BAC
		public List<TeamData> GetTeamsOf(string clientId)
		{
			return (from x in base.Items
			where x.owner == clientId
			select x).ToList<TeamData>();
		}

		// Token: 0x06007CFC RID: 31996 RVA: 0x001169E4 File Offset: 0x00114BE4
		public void UpdateTeamData(AxieData axieData)
		{
			bool flag = false;
			Predicate<TeamMemberData> <>9__0;
			foreach (TeamData teamData in this._items)
			{
				List<TeamMemberData> fighters = teamData.fighters;
				Predicate<TeamMemberData> match;
				if ((match = <>9__0) == null)
				{
					match = (<>9__0 = ((TeamMemberData data) => data.PackedId == axieData.PackedId));
				}
				TeamMemberData teamMemberData = fighters.Find(match);
				if (teamMemberData != null)
				{
					teamMemberData.UpdateData(axieData);
					flag = true;
				}
			}
			if (flag)
			{
				GameServerAPI.DispatchStateChanged(GameServerAPI.TeamsState);
			}
		}
	}
}
