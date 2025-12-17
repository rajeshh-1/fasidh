using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000EE9 RID: 3817
	public class CharmPoint
	{
		// Token: 0x06007B6E RID: 31598 RVA: 0x00113AA9 File Offset: 0x00111CA9
		public void Clear()
		{
			this.charm = string.Empty;
			this.points.Clear();
		}

		// Token: 0x06007B6F RID: 31599 RVA: 0x00113AC4 File Offset: 0x00111CC4
		public bool IsEmpty()
		{
			if (!this.charm.IsNullOrEmpty() && !this.points.IsNullOrEmpty<AxieClass, int>())
			{
				return this.points.Sum((KeyValuePair<AxieClass, int> point) => point.Value) <= 0;
			}
			return true;
		}

		// Token: 0x06007B70 RID: 31600 RVA: 0x00113B20 File Offset: 0x00111D20
		public bool IsSame(CharmPoint other)
		{
			if (other == this)
			{
				return true;
			}
			if (other == null)
			{
				return false;
			}
			if (other.charm != this.charm)
			{
				return false;
			}
			if (this.points.Count != other.points.Count)
			{
				return false;
			}
			foreach (KeyValuePair<AxieClass, int> keyValuePair in this.points)
			{
				int num;
				if (!other.points.TryGetValue(keyValuePair.Key, out num) || num != keyValuePair.Value)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06007B71 RID: 31601 RVA: 0x00113BD0 File Offset: 0x00111DD0
		public CharmPoint Clone()
		{
			return JsonConvert.DeserializeObject<CharmPoint>(JsonConvert.SerializeObject(this));
		}

		// Token: 0x0400364A RID: 13898
		public string charm = string.Empty;

		// Token: 0x0400364B RID: 13899
		public Dictionary<AxieClass, int> points = new Dictionary<AxieClass, int>();
	}
}
