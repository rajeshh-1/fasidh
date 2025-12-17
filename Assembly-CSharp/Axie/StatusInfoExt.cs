using System;
using System.IO;

namespace Axie
{
	// Token: 0x02000EAF RID: 3759
	public static class StatusInfoExt
	{
		// Token: 0x06007A46 RID: 31302 RVA: 0x0010FE90 File Offset: 0x0010E090
		public static string TMPSpriteIcon(this StatusInfo info)
		{
			string image = info.image;
			if (image != null && image.StartsWith("status"))
			{
				return "<sprite name=\"status#" + Path.GetFileNameWithoutExtension(info.image) + "\"> ";
			}
			return string.Empty;
		}
	}
}
