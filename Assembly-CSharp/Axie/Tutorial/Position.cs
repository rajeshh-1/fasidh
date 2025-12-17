using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Axie.Tutorial
{
	// Token: 0x0200128C RID: 4748
	[Serializable]
	public class Position
	{
		// Token: 0x06008BA6 RID: 35750 RVA: 0x00148DC0 File Offset: 0x00146FC0
		public Vector3 getOffset()
		{
			if (string.IsNullOrEmpty(this.offset))
			{
				return Vector3.zero;
			}
			float[] array = (from x in this.offset.Split(',', StringSplitOptions.None)
			select float.Parse(x, CultureInfo.InvariantCulture)).ToArray<float>();
			return new Vector3(array[0], array[1], 0f);
		}

		// Token: 0x0400429D RID: 17053
		public string target;

		// Token: 0x0400429E RID: 17054
		public TextAnchor anchor;

		// Token: 0x0400429F RID: 17055
		public TextAnchor pivot;

		// Token: 0x040042A0 RID: 17056
		public string offset;
	}
}
