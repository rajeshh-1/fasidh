using System;
using Spine.Unity;
using UnityEngine;

namespace SkyMavis.AxieMixer.Unity
{
	// Token: 0x0200066C RID: 1644
	public interface IAxieMixerMaterials
	{
		// Token: 0x06005428 RID: 21544
		SpineAtlasAsset GetFullSplatAtlasAsset(AxieFormType formType);

		// Token: 0x06005429 RID: 21545
		SpineAtlasAsset GetSingleSplatAtlasAsset(AxieFormType formType);

		// Token: 0x0600542A RID: 21546
		IAxieGenesStuff GetGenesStuff(AxieFormType formType);

		// Token: 0x0600542B RID: 21547
		IAxieMixerStuff GetMixerStuff(AxieFormType formType);

		// Token: 0x0600542C RID: 21548
		Material GetSampleGraphicMaterial(AxieFormType formType);

		// Token: 0x0600542D RID: 21549
		Material GetSampleLinearGraphicMaterial(AxieFormType formType, byte colorVariant, byte colorShift);
	}
}
