using System;
using System.Collections;
using AxieCore.Singleton;
using Core;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x020011B9 RID: 4537
	public class Summoner2dFetcher
	{
		// Token: 0x0600872F RID: 34607 RVA: 0x0013A385 File Offset: 0x00138585
		public static IEnumerator Request(string fighterCode, Action<SkeletonAsset> callback)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			SummonerInfo summoner = instance.Get<SummonerInfos>(null).Get(fighterCode);
			if (summoner == null)
			{
				Action<SkeletonAsset> callback2 = callback;
				if (callback2 != null)
				{
					callback2(null);
				}
				yield break;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<SkeletonDataAsset>(summoner.asset, delegate(string s, SkeletonDataAsset dataAsset)
			{
				dataAsset.name = summoner.tag + "_SkeletonData";
				SkeletonAsset obj = new SkeletonAsset(dataAsset, null, new MaterialPropertyBlock());
				Action<SkeletonAsset> callback3 = callback;
				if (callback3 == null)
				{
					return;
				}
				callback3(obj);
			}, null);
			yield break;
		}

		// Token: 0x06008730 RID: 34608 RVA: 0x0013A39B File Offset: 0x0013859B
		public static void RenderAsync(SkeletonGraphic graphic, string fighterCode, Action<string, SkeletonAsset> callback, bool flipX = false)
		{
			Runner.StartCoroutine(Summoner2dFetcher.InitRender(graphic, fighterCode, callback, flipX), null);
		}

		// Token: 0x06008731 RID: 34609 RVA: 0x0013A3AD File Offset: 0x001385AD
		private static IEnumerator InitRender(SkeletonGraphic graphic, string fighterCode, Action<string, SkeletonAsset> callback, bool flipX = false)
		{
			yield return Summoner2dFetcher.RemoveAccessories(graphic.transform);
			Runner.StartCoroutine(Summoner2dFetcher.Request(fighterCode, delegate(SkeletonAsset asset)
			{
				if (asset == null)
				{
					graphic.SafeActive(false);
					Action<string, SkeletonAsset> callback2 = callback;
					if (callback2 == null)
					{
						return;
					}
					callback2(fighterCode, null);
					return;
				}
				else
				{
					graphic.SafeActive(true);
					graphic.Clear();
					graphic.initialFlipX = flipX;
					graphic.skeletonDataAsset = asset.skeletonData;
					graphic.material = asset.material;
					graphic.Initialize(true);
					graphic.Skeleton.SetSkin("default");
					graphic.Skeleton.SetSlotsToSetupPose();
					Action<string, SkeletonAsset> callback3 = callback;
					if (callback3 == null)
					{
						return;
					}
					callback3(fighterCode, asset);
					return;
				}
			}), null);
			yield break;
		}

		// Token: 0x06008732 RID: 34610 RVA: 0x0013A3D1 File Offset: 0x001385D1
		private static IEnumerator RemoveAccessories(Transform transform)
		{
			for (;;)
			{
				Transform transform2 = transform.Find("Accessory");
				if (!(transform2 != null))
				{
					break;
				}
				UnityEngine.Object.Destroy(transform2.gameObject);
				yield return null;
			}
			yield break;
		}
	}
}
