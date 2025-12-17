using System;
using System.Linq;

namespace Axie
{
	// Token: 0x02000E48 RID: 3656
	public class PotentialPointInfos : DataList<PotentialPointInfo>
	{
		// Token: 0x06007946 RID: 31046 RVA: 0x0010DF70 File Offset: 0x0010C170
		public PotentialPointInfo GetFromPureness(int pureness)
		{
			return this._items.FirstOrDefault((PotentialPointInfo item) => item.pureness == pureness);
		}
	}
}
