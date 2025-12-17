using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011CA RID: 4554
	public class AnchorVector
	{
		// Token: 0x0400401B RID: 16411
		public static readonly Dictionary<TextAnchor, Vector2> vectors = new Dictionary<TextAnchor, Vector2>
		{
			{
				TextAnchor.UpperLeft,
				new Vector2(-1f, 1f)
			},
			{
				TextAnchor.UpperCenter,
				new Vector2(0f, 1f)
			},
			{
				TextAnchor.UpperRight,
				new Vector2(1f, 1f)
			},
			{
				TextAnchor.MiddleLeft,
				new Vector2(-1f, 0f)
			},
			{
				TextAnchor.MiddleCenter,
				new Vector2(0f, 0f)
			},
			{
				TextAnchor.MiddleRight,
				new Vector2(1f, 0f)
			},
			{
				TextAnchor.LowerLeft,
				new Vector2(-1f, -1f)
			},
			{
				TextAnchor.LowerCenter,
				new Vector2(0f, -1f)
			},
			{
				TextAnchor.LowerRight,
				new Vector2(1f, -1f)
			}
		};
	}
}
