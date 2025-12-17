using System;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02001107 RID: 4359
	public class UserMissionData : DataDict<Mission>
	{
		// Token: 0x06008460 RID: 33888 RVA: 0x00131A7F File Offset: 0x0012FC7F
		public bool AnyExpireMission()
		{
			if (base.Count == 0)
			{
				return false;
			}
			return this._items.Any((Mission mission) => DateTime.UtcNow > mission.endTime);
		}

		// Token: 0x06008461 RID: 33889 RVA: 0x00131AB8 File Offset: 0x0012FCB8
		public void Replace(Mission mission)
		{
			if (mission == null)
			{
				return;
			}
			int num = this._items.FindIndex((Mission item) => item.id == mission.id);
			if (num == -1)
			{
				return;
			}
			mission.SortQuestsAndMilestones();
			this._items[num] = mission;
			SignalHub.Emit<MissionDataUpdated>(new MissionDataUpdated());
			this.UpdateDict();
		}
	}
}
