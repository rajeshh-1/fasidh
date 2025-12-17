using System;
using System.Threading.Tasks;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001094 RID: 4244
	public class MorphVfxRenderHandler : ISpineRenderHandler
	{
		// Token: 0x170016AA RID: 5802
		// (get) Token: 0x06008282 RID: 33410 RVA: 0x0012A9AA File Offset: 0x00128BAA
		// (set) Token: 0x06008283 RID: 33411 RVA: 0x0012A9B2 File Offset: 0x00128BB2
		public bool Enable { get; set; } = true;

		// Token: 0x06008284 RID: 33412 RVA: 0x0012A9BC File Offset: 0x00128BBC
		public bool CanHandle(SpineRenderer renderer)
		{
			if (!HttpConstants.Current.metamorph.enableMorphAuraInUI)
			{
				return false;
			}
			if (!this.Enable)
			{
				return false;
			}
			AxieData roninAxieData = this.GetRoninAxieData(renderer.Data);
			if (roninAxieData == null || roninAxieData.IsStarter())
			{
				return false;
			}
			FighterAxieData fighterAxieData = renderer.Data as FighterAxieData;
			if (fighterAxieData != null)
			{
				return fighterAxieData.isMoprhed;
			}
			return roninAxieData.IsMorphed();
		}

		// Token: 0x06008285 RID: 33413 RVA: 0x0012AA1F File Offset: 0x00128C1F
		public Task Prepare(SpineRenderer renderer)
		{
			return Task.CompletedTask;
		}

		// Token: 0x06008286 RID: 33414 RVA: 0x0012AA28 File Offset: 0x00128C28
		public void Render(SpineRenderer renderer)
		{
			MorphAuraDrawerRT instance = Locator<MorphAuraDrawerRT>.Instance;
			if (instance == null)
			{
				return;
			}
			MorphAuraPresenter morphAuraPresenter;
			if (!renderer.gameObject.TryGetComponent<MorphAuraPresenter>(out morphAuraPresenter))
			{
				morphAuraPresenter = renderer.gameObject.AddComponent<MorphAuraPresenter>();
				morphAuraPresenter.ImgAura = UnityEngine.Object.Instantiate<RawImage>(instance.PrefabRawAura, renderer.BelowGraphic);
				morphAuraPresenter.ImgStar = UnityEngine.Object.Instantiate<RawImage>(instance.PrefabRawStar, renderer.AboveGraphic);
				renderer.Extras["morph_presenter"] = morphAuraPresenter;
			}
			instance.Register(morphAuraPresenter);
		}

		// Token: 0x06008287 RID: 33415 RVA: 0x0012AAA8 File Offset: 0x00128CA8
		public void Cleanup(SpineRenderer renderer)
		{
			MorphAuraPresenter extra = renderer.GetExtra<MorphAuraPresenter>("morph_presenter");
			if (extra != null)
			{
				MorphAuraDrawerRT instance = Locator<MorphAuraDrawerRT>.Instance;
				if (instance != null)
				{
					instance.Deregister(extra);
				}
			}
		}

		// Token: 0x06008288 RID: 33416 RVA: 0x0012AAE0 File Offset: 0x00128CE0
		private AxieData GetRoninAxieData(object data)
		{
			AxieData axieData = data as AxieData;
			if (axieData != null && axieData.axieType.IsRonin())
			{
				return axieData;
			}
			return null;
		}

		// Token: 0x04003BE9 RID: 15337
		private const string kMorphPresenter = "morph_presenter";
	}
}
