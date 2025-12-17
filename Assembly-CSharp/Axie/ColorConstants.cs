using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000995 RID: 2453
	public class ColorConstants
	{
		// Token: 0x060062FE RID: 25342 RVA: 0x000C5244 File Offset: 0x000C3444
		public static Color ColorFromHex(string hexColor)
		{
			Color result;
			ColorUtility.TryParseHtmlString(hexColor, out result);
			return result;
		}

		// Token: 0x060062FF RID: 25343 RVA: 0x000C525B File Offset: 0x000C345B
		public static Color GetColorAvatar(string axieId, bool isEnemy)
		{
			if (isEnemy)
			{
				if (axieId.IsStarterAxieId())
				{
					return ColorConstants.StarterAvatarFrameEnemy;
				}
				return ColorConstants.AvatarFrameEnemy;
			}
			else
			{
				if (axieId.IsStarterAxieId())
				{
					return ColorConstants.StarterAvatarFrameAlly;
				}
				return ColorConstants.AvatarFrameAlly;
			}
		}

		// Token: 0x0400250A RID: 9482
		public static Color AvatarFrameAlly = ColorConstants.ColorFromHex("#31BCEC");

		// Token: 0x0400250B RID: 9483
		public static Color AvatarFrameEnemy = ColorConstants.ColorFromHex("#FF6572");

		// Token: 0x0400250C RID: 9484
		public static Color StarterAvatarFrameAlly = ColorConstants.ColorFromHex("#808080");

		// Token: 0x0400250D RID: 9485
		public static Color StarterAvatarFrameEnemy = ColorConstants.ColorFromHex("#808080");

		// Token: 0x0400250E RID: 9486
		public static Color LineLight = ColorConstants.ColorFromHex("#475D69");

		// Token: 0x0400250F RID: 9487
		public static Color LineBold = ColorConstants.ColorFromHex("#3B4F5A");

		// Token: 0x04002510 RID: 9488
		public static Color DefaultText = ColorConstants.ColorFromHex(ColorCodeConstants.DefaultTextCode);

		// Token: 0x04002511 RID: 9489
		public static Color[] AxieClassColors = new Color[]
		{
			ColorConstants.ColorFromHex("#f39230"),
			ColorConstants.ColorFromHex("#1e8bc2"),
			ColorConstants.ColorFromHex("#459a10"),
			ColorConstants.ColorFromHex("#e9567b"),
			ColorConstants.ColorFromHex("#cf2d37"),
			ColorConstants.ColorFromHex("#7442b3"),
			ColorConstants.ColorFromHex("#8a7ab5"),
			ColorConstants.ColorFromHex("#236f71"),
			ColorConstants.ColorFromHex("#236f71"),
			Color.clear
		};
	}
}
