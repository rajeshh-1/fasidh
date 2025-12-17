using System;
using Core;
using SkyMavis.AxieMixer.Unity;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C9F RID: 3231
	public class AxieAvatarView : MonoBehaviour
	{
		// Token: 0x060071A5 RID: 29093 RVA: 0x000F8538 File Offset: 0x000F6738
		public void Setup(AxieData axieData)
		{
			if (axieData == null)
			{
				return;
			}
			Color color = ColorConstants.ColorFromHex(GameDefines.GetColorHexAxieBgFromClass(axieData.@class));
			this.background.SafeColor(color);
			Locator<Axie2dSpineGenerator>.Instance.RenderAxieAsync(this.figure, axieData.PackedId, axieData.genesBigInt, null, delegate(string s, Axie2dBuilderResult result)
			{
				this.figure.AnimationState.ClearTracks();
			}, false, "", false);
		}

		// Token: 0x04002F50 RID: 12112
		[SerializeField]
		private Image background;

		// Token: 0x04002F51 RID: 12113
		[SerializeField]
		private SkeletonGraphic figure;
	}
}
