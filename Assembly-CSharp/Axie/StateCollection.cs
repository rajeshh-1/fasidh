using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02001028 RID: 4136
	public abstract class StateCollection : Dictionary<string, ResponseData>
	{
		// Token: 0x140002EF RID: 751
		// (add) Token: 0x060080CE RID: 32974 RVA: 0x00124C38 File Offset: 0x00122E38
		// (remove) Token: 0x060080CF RID: 32975 RVA: 0x00124C70 File Offset: 0x00122E70
		public event StateCollection.StateChangeCall eventStateChange;

		// Token: 0x060080D0 RID: 32976 RVA: 0x00124CA8 File Offset: 0x00122EA8
		public void SetState(string name, ResponseData data, bool notify)
		{
			ResponseData oldData;
			base.TryGetValue(name, out oldData);
			base[name] = data;
			if (notify)
			{
				StateCollection.StateChangeCall stateChangeCall = this.eventStateChange;
				if (stateChangeCall == null)
				{
					return;
				}
				stateChangeCall(oldData, data);
			}
		}

		// Token: 0x060080D1 RID: 32977 RVA: 0x00124CDC File Offset: 0x00122EDC
		public ResponseData GetState(string name)
		{
			if (base.ContainsKey(name))
			{
				return base[name];
			}
			return null;
		}

		// Token: 0x060080D2 RID: 32978
		public abstract StateCollection CreateNew();

		// Token: 0x02001029 RID: 4137
		// (Invoke) Token: 0x060080D5 RID: 32981
		public delegate void StateChangeCall(ResponseData oldData, ResponseData newData);
	}
}
