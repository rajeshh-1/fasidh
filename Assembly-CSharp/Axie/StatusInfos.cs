using System;

namespace Axie
{
	// Token: 0x02000E71 RID: 3697
	public class StatusInfos : DataDict<StatusInfo>
	{
		// Token: 0x06007995 RID: 31125 RVA: 0x0010E42C File Offset: 0x0010C62C
		public void Upsert(StatusInfo status)
		{
			this._items.Add(status);
			this._itemDict[status.Id] = status;
		}
	}
}
