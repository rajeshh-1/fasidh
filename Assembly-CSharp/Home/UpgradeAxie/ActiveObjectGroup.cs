using System;
using System.Collections.Generic;

namespace Home.UpgradeAxie
{
	// Token: 0x02000137 RID: 311
	[Serializable]
	public class ActiveObjectGroup
	{
		// Token: 0x0600087F RID: 2175 RVA: 0x0001770C File Offset: 0x0001590C
		public void Execute(bool reverse = false)
		{
			foreach (ActiveObject activeObject in this.objects)
			{
				if (activeObject.obj != null)
				{
					bool active = reverse ? (!activeObject.active) : activeObject.active;
					activeObject.obj.SetActive(active);
				}
			}
		}

		// Token: 0x040004EC RID: 1260
		public List<ActiveObject> objects = new List<ActiveObject>();
	}
}
