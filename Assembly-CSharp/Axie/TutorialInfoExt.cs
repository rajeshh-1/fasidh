using System;
using Axie.Tutorial;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000EB3 RID: 3763
	public static class TutorialInfoExt
	{
		// Token: 0x06007A51 RID: 31313 RVA: 0x0010FF99 File Offset: 0x0010E199
		public static TutorialConfig GetConfig(this TutorialInfo info)
		{
			TutorialConfig tutorialConfig = JsonConvert.DeserializeObject<TutorialConfig>(Locator<DataSystem>.Instance.Get<RawTextInfos>(null).Get("first_tutorial_1").text);
			if (tutorialConfig == null)
			{
				return tutorialConfig;
			}
			tutorialConfig.Preprocess(info);
			return tutorialConfig;
		}
	}
}
