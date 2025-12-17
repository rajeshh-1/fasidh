using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Axie.Tutorial
{
	// Token: 0x0200128A RID: 4746
	[Serializable]
	public class Sizeable : Position
	{
		// Token: 0x06008BA1 RID: 35745 RVA: 0x00148D34 File Offset: 0x00146F34
		public Vector2 getSize()
		{
			if (string.IsNullOrEmpty(this.size))
			{
				return Vector2.zero;
			}
			float[] array = (from x in this.size.Split(',', StringSplitOptions.None)
			select float.Parse(x, CultureInfo.InvariantCulture)).ToArray<float>();
			return new Vector3(array[0], array[1]);
		}

		// Token: 0x0400429A RID: 17050
		public string size;
	}
}
