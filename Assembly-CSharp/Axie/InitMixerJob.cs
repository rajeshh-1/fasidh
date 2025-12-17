using System;
using AxieMixerHelper;
using Core;
using SkyMavis.AxieMixer.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F91 RID: 3985
	[Serializable]
	public class InitMixerJob : Job
	{
		// Token: 0x06007E5F RID: 32351 RVA: 0x0011B653 File Offset: 0x00119853
		protected override void Execute()
		{
			Mixer.Init();
			MixerCache.axie2dBuilderV3 = Mixer.Builder;
			MixerCache.axieMixerMaterials = Mixer.Builder.axieMixerMaterials;
			Locator<Axie2dSpineGenerator>.Set(this._spineGenerator);
		}

		// Token: 0x040038BE RID: 14526
		[SerializeField]
		private Axie2dSpineGenerator _spineGenerator;
	}
}
