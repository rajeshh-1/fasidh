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
	// Token: 0x02001092 RID: 4242
	public class ChimeraRenderHandler : ISpineRenderHandler
	{
		// Token: 0x170016A9 RID: 5801
		// (get) Token: 0x06008279 RID: 33401 RVA: 0x000B55A0 File Offset: 0x000B37A0
		private AssetDB AssetDB
		{
			get
			{
				return Locator<AssetDB>.Instance;
			}
		}

		// Token: 0x0600827A RID: 33402 RVA: 0x0012A752 File Offset: 0x00128952
		public bool CanHandle(SpineRenderer renderer)
		{
			return this.GetChimeraInfo(renderer.Data) != null;
		}

		// Token: 0x0600827B RID: 33403 RVA: 0x0012A764 File Offset: 0x00128964
		public Task Prepare(SpineRenderer renderer)
		{
			ChimeraRenderHandler.<Prepare>d__4 <Prepare>d__;
			<Prepare>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<Prepare>d__.<>4__this = this;
			<Prepare>d__.renderer = renderer;
			<Prepare>d__.<>1__state = -1;
			<Prepare>d__.<>t__builder.Start<ChimeraRenderHandler.<Prepare>d__4>(ref <Prepare>d__);
			return <Prepare>d__.<>t__builder.Task;
		}

		// Token: 0x0600827C RID: 33404 RVA: 0x0012A7B0 File Offset: 0x001289B0
		public void Render(SpineRenderer renderer)
		{
			ChimeraInfo chimeraInfo = this.GetChimeraInfo(renderer.Data);
			if (!this.AssetDB.IsLoaded(chimeraInfo.asset))
			{
				Log.Error("Chimera assets [" + chimeraInfo.asset + "] is not loaded, fallback to async function", null);
				return;
			}
			SkeletonDataAsset skeletonDataAsset;
			if (!this._cacheAssets.TryGetValue(chimeraInfo.asset, out skeletonDataAsset))
			{
				skeletonDataAsset = this.AssetDB.Get<SkeletonDataAsset>(chimeraInfo.asset);
				skeletonDataAsset = UnityEngine.Object.Instantiate<SkeletonDataAsset>(skeletonDataAsset);
				skeletonDataAsset.scale = 1f;
				this._cacheAssets[chimeraInfo.asset] = skeletonDataAsset;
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
		}

		// Token: 0x0600827D RID: 33405 RVA: 0x0012A898 File Offset: 0x00128A98
		private ChimeraInfo GetChimeraInfo(object data)
		{
			ChimeraInfo chimeraInfo = data as ChimeraInfo;
			if (chimeraInfo == null)
			{
				return null;
			}
			return chimeraInfo;
		}

		// Token: 0x0600827E RID: 33406 RVA: 0x000072EE File Offset: 0x000054EE
		public void Cleanup(SpineRenderer renderer)
		{
		}

		// Token: 0x04003BE3 RID: 15331
		private Dictionary<string, SkeletonDataAsset> _cacheAssets = new Dictionary<string, SkeletonDataAsset>();
	}
}
