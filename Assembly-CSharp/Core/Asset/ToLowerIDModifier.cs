using System;

namespace Core.Asset
{
	// Token: 0x02001401 RID: 5121
	[Serializable]
	public class ToLowerIDModifier : IIDModifier
	{
		// Token: 0x060092B6 RID: 37558 RVA: 0x0015FB91 File Offset: 0x0015DD91
		public void Modify(ref string id)
		{
			id = id.ToLower();
		}
	}
}
