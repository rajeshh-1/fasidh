using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200109D RID: 4253
	public class StarterAxieRenderHandler : ISpineRenderHandler
	{
		// Token: 0x170016B3 RID: 5811
		// (get) Token: 0x060082B3 RID: 33459 RVA: 0x000B55A0 File Offset: 0x000B37A0
		private AssetDB AssetDB
		{
			get
			{
				return Locator<AssetDB>.Instance;
			}
		}

		// Token: 0x060082B4 RID: 33460 RVA: 0x0012B692 File Offset: 0x00129892
		public bool CanHandle(SpineRenderer renderer)
		{
			return this.GetStarterInfo(renderer.Data) != null;
		}

		// Token: 0x060082B5 RID: 33461 RVA: 0x0012B6A4 File Offset: 0x001298A4
		public Task Prepare(SpineRenderer renderer)
		{
			StarterAxieRenderHandler.<Prepare>d__4 <Prepare>d__;
			<Prepare>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<Prepare>d__.<>4__this = this;
			<Prepare>d__.renderer = renderer;
			<Prepare>d__.<>1__state = -1;
			<Prepare>d__.<>t__builder.Start<StarterAxieRenderHandler.<Prepare>d__4>(ref <Prepare>d__);
			return <Prepare>d__.<>t__builder.Task;
		}

		// Token: 0x060082B6 RID: 33462 RVA: 0x0012B6F0 File Offset: 0x001298F0
		public void Render(SpineRenderer renderer)
		{
			StarterAxiesStageInfo starterInfo = this.GetStarterInfo(renderer.Data);
			if (!this.AssetDB.IsLoaded(starterInfo.asset))
			{
				Log.Error("Starter assets [" + starterInfo.asset + "] is not loaded, fallback to async function", null);
				return;
			}
			SkeletonDataAsset skeletonDataAsset;
			if (!this._cacheAssets.TryGetValue(starterInfo.asset, out skeletonDataAsset))
			{
				skeletonDataAsset = this.AssetDB.Get<SkeletonDataAsset>(starterInfo.asset);
				skeletonDataAsset = UnityEngine.Object.Instantiate<SkeletonDataAsset>(skeletonDataAsset);
				skeletonDataAsset.scale = 1f;
				this._cacheAssets[starterInfo.asset] = skeletonDataAsset;
			}
			AtlasAssetBase atlasAssetBase = skeletonDataAsset.atlasAssets.FirstOrDefault<AtlasAssetBase>();
			Material material;
			if (atlasAssetBase == null)
			{
				material = null;
			}
			else
			{
				IEnumerable<Material> materials = atlasAssetBase.Materials;
				material = ((materials != null) ? materials.FirstOrDefault<Material>() : null);
			}
			Material material2 = material;
			SkeletonGraphic spine = renderer.Spine;
			spine.skeletonDataAsset = skeletonDataAsset;
			spine.material = material2;
			spine.Initialize(true);
			spine.AnimationState.SetAnimation(0, "action/idle/normal", true);
			StarterSpineAnimMixConfig mixAnimConfig = starterInfo.GetMixAnimConfig();
			if (mixAnimConfig != null)
			{
				foreach (StarterSpineAnimMixConfig.MixAnim mixAnim in mixAnimConfig.mixAnims)
				{
					spine.AnimationState.SetAnimation(mixAnim.channel, mixAnim.anim, true);
				}
			}
		}

		// Token: 0x060082B7 RID: 33463 RVA: 0x0012B840 File Offset: 0x00129A40
		private StarterAxiesStageInfo GetStarterInfo(object data)
		{
			AxieData axieData = data as AxieData;
			if (axieData == null || axieData.axieType != AxieType.starter)
			{
				return null;
			}
			return axieData.GetStarterStageInfo();
		}

		// Token: 0x060082B8 RID: 33464 RVA: 0x000072EE File Offset: 0x000054EE
		public void Cleanup(SpineRenderer renderer)
		{
		}

		// Token: 0x04003C07 RID: 15367
		private Dictionary<string, SkeletonDataAsset> _cacheAssets = new Dictionary<string, SkeletonDataAsset>();
	}
}
