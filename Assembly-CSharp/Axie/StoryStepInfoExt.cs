using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000EB0 RID: 3760
	public static class StoryStepInfoExt
	{
		// Token: 0x06007A47 RID: 31303 RVA: 0x0010FECC File Offset: 0x0010E0CC
		public static List<string> GetLeftAvatars(this StoryStepInfo info)
		{
			if (info.leftAvatars.IsNullOrEmpty())
			{
				return new List<string>();
			}
			return (from avt in info.leftAvatars.Split(',', StringSplitOptions.None)
			select "tutorial/" + avt + ".png").ToList<string>();
		}

		// Token: 0x06007A48 RID: 31304 RVA: 0x0010FF24 File Offset: 0x0010E124
		public static List<string> GetRightAvatars(this StoryStepInfo info)
		{
			if (info.rightAvatars.IsNullOrEmpty())
			{
				return new List<string>();
			}
			return (from avt in info.rightAvatars.Split(',', StringSplitOptions.None)
			select "tutorial/" + avt + ".png").ToList<string>();
		}
	}
}
