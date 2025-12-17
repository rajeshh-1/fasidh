using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200115C RID: 4444
	[Serializable]
	public class CursorInfo
	{
		// Token: 0x04003EF6 RID: 16118
		public Texture2D texture;

		// Token: 0x04003EF7 RID: 16119
		public CursorMode mode;

		// Token: 0x04003EF8 RID: 16120
		public Vector2 hotspot = Vector2.zero;
	}
}
