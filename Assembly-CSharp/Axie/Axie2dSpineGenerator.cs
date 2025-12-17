using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using AxieCore.Singleton;
using AxieMixer.Unity.Helper;
using AxieMixerHelper;
using Core;
using SkyMavis.AxieMixer.Unity;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

namespace Axie
{
	// Token: 0x02000676 RID: 1654
	[Serializable]
	public class Axie2dSpineGenerator
	{
		// Token: 0x0600544D RID: 21581 RVA: 0x0008A8EB File Offset: 0x00088AEB
		private IEnumerator CustomizeAccessories(string axiePackedId, SkeletonGraphic graphic, bool withAccessory)
		{
			yield return Axie2dSpineGenerator.RemoveCustomAccessories(graphic);
			if (!HttpConstants.Current.customAccessory.enable)
			{
				yield break;
			}
			if (HttpConstants.Current.customAccessory.collectibleOnly)
			{
				if (GameServerAPI.AxiesData.Items.All((AxieData x) => !x.IsCollectible()))
				{
					yield break;
				}
			}
			if (withAccessory)
			{
				yield return this.AddCustomAccessories(axiePackedId, graphic);
			}
			yield break;
		}

		// Token: 0x0600544E RID: 21582 RVA: 0x0008A90F File Offset: 0x00088B0F
		private static IEnumerator RemoveCustomAccessories(Component graphic)
		{
			for (;;)
			{
				Transform transform = graphic.transform.Find("Accessory");
				if (!(transform != null))
				{
					break;
				}
				UnityEngine.Object.Destroy(transform.gameObject);
				yield return null;
			}
			yield break;
		}

		// Token: 0x0600544F RID: 21583 RVA: 0x0008A91E File Offset: 0x00088B1E
		private IEnumerator AddCustomAccessories(string axiePackedId, SkeletonGraphic graphic)
		{
			HashSet<string> customAccessories = this.GetCustomAccessories(axiePackedId);
			if (customAccessories == null || customAccessories.Count == 0)
			{
				yield break;
			}
			using (HashSet<string>.Enumerator enumerator = customAccessories.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string address = enumerator.Current;
					Axie2dSpineGenerator.InstanceCustomAccessory(graphic, address);
				}
				yield break;
			}
			yield break;
		}

		// Token: 0x06005450 RID: 21584 RVA: 0x0008A93C File Offset: 0x00088B3C
		private static void InstanceCustomAccessory(SkeletonGraphic graphic, string address)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<GameObject>(address, delegate(string s, GameObject prefab)
			{
				if (prefab == null)
				{
					return;
				}
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab, Vector3.one, Quaternion.identity, graphic.transform);
				if (gameObject == null)
				{
					return;
				}
				BoneFollowerGraphic component = gameObject.GetComponent<BoneFollowerGraphic>();
				if (component == null)
				{
					return;
				}
				component.name = "Accessory";
				component.SkeletonGraphic = graphic;
			}, null);
		}

		// Token: 0x06005451 RID: 21585 RVA: 0x0001F930 File Offset: 0x0001DB30
		private HashSet<string> GetCustomAccessories(string axiePackedId)
		{
			return null;
		}

		// Token: 0x06005452 RID: 21586 RVA: 0x0008A96E File Offset: 0x00088B6E
		public void ClearCache(string id)
		{
			this.cached.Remove(id);
		}

		// Token: 0x06005453 RID: 21587 RVA: 0x0008A97D File Offset: 0x00088B7D
		public void Clear()
		{
			this.cached.Clear();
		}

		// Token: 0x06005454 RID: 21588 RVA: 0x0008A98C File Offset: 0x00088B8C
		public void RequestAxie(string packedId, BigInteger genes = default(BigInteger), Dictionary<string, string> meta = null, Action<string, Axie2dBuilderResult> onComplete = null, bool isMorphed = false)
		{
			Axie2dSpineGenerator.<>c__DisplayClass10_0 CS$<>8__locals1 = new Axie2dSpineGenerator.<>c__DisplayClass10_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.packedId = packedId;
			CS$<>8__locals1.meta = meta;
			CS$<>8__locals1.onComplete = onComplete;
			if (CS$<>8__locals1.packedId.IsStarterAxieId() && !isMorphed)
			{
				int bodyStage = StarterStageParser.Parse(genes.ToString("X")).bodyStage;
				Runner.StartCoroutine(this.RequestAxieStarter(CS$<>8__locals1.packedId, bodyStage, CS$<>8__locals1.onComplete), null);
				return;
			}
			if (genes == default(BigInteger))
			{
				UnitySingleton<GeneStore>.instance.GetGenesAsync(CS$<>8__locals1.packedId, new UnityAction<BigInteger>(CS$<>8__locals1.<RequestAxie>g__loaded|0));
				return;
			}
			this.RequestAxieWithGenes(CS$<>8__locals1.packedId, genes, CS$<>8__locals1.meta, 0.003125f, CS$<>8__locals1.onComplete);
		}

		// Token: 0x06005455 RID: 21589 RVA: 0x0008AA4C File Offset: 0x00088C4C
		private void RequestAxieWithGenes(string packedId, BigInteger genes, Dictionary<string, string> meta, float scale, Action<string, Axie2dBuilderResult> onComplete)
		{
			string key = Axie2dSpineGenerator.CombineKey(packedId, genes, meta);
			Axie2dSpineGenerator.RequestInfo requestInfo = this.cached.SafeGet(key, null);
			if (requestInfo != null)
			{
				if (!requestInfo.done)
				{
					Axie2dSpineGenerator.RequestInfo requestInfo2 = requestInfo;
					requestInfo2.onComplete = (Action<string, Axie2dBuilderResult>)Delegate.Combine(requestInfo2.onComplete, onComplete);
					return;
				}
				if (requestInfo.result == null && requestInfo.tryCount <= 3)
				{
					requestInfo.tryCount++;
					Axie2dSpineGenerator.RequestInfo requestInfo3 = requestInfo;
					requestInfo3.onComplete = (Action<string, Axie2dBuilderResult>)Delegate.Combine(requestInfo3.onComplete, onComplete);
					requestInfo.done = false;
					return;
				}
				if (onComplete != null)
				{
					onComplete(requestInfo.packedId, requestInfo.result);
					return;
				}
			}
			else
			{
				requestInfo = new Axie2dSpineGenerator.RequestInfo
				{
					packedId = packedId,
					genes = genes,
					meta = meta,
					scale = scale,
					onComplete = onComplete,
					done = false,
					result = null,
					tryCount = 0
				};
				this.cached.Add(key, requestInfo);
				Axie2dSpineGenerator.ExecuteRequest(requestInfo);
			}
		}

		// Token: 0x06005456 RID: 21590 RVA: 0x0008AB44 File Offset: 0x00088D44
		private static void ExecuteRequest(Axie2dSpineGenerator.RequestInfo requestInfo)
		{
			float scale = requestInfo.scale * 0.81f;
			ValueTuple<AxieType, long, string> valueTuple = requestInfo.packedId.UnpackId();
			Dictionary<string, string> dictionary = HttpConstants.Current.accessory.enable ? requestInfo.meta : new Dictionary<string, string>();
			Axie2dBuilderResult axie2dBuilderResult = MixerCache.axie2dBuilderV3.BuildSpineFromGene(valueTuple.Item2.ToString(), "0x" + requestInfo.genes.ToString("X"), dictionary ?? new Dictionary<string, string>(), scale, true);
			requestInfo.done = true;
			requestInfo.result = axie2dBuilderResult;
			Action<string, Axie2dBuilderResult> onComplete = requestInfo.onComplete;
			if (onComplete == null)
			{
				return;
			}
			onComplete(requestInfo.packedId, axie2dBuilderResult);
		}

		// Token: 0x06005457 RID: 21591 RVA: 0x0008ABEC File Offset: 0x00088DEC
		public static string CombineKey(string packedId, BigInteger genes, Dictionary<string, string> meta)
		{
			StringBuilder stringBuilder;
			string result;
			using (GenericPool<StringBuilder>.Get(out stringBuilder))
			{
				stringBuilder.Clear();
				stringBuilder.Append(packedId).Append(genes);
				if (meta != null && meta.Count > 0)
				{
					foreach (string text in from key in meta.Keys
					orderby key
					select key)
					{
						stringBuilder.Append(text + ":" + meta[text]);
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06005458 RID: 21592 RVA: 0x0008ACC4 File Offset: 0x00088EC4
		public void RenderAxieAsync(SkeletonGraphic graphic, string axiePackedId, string genes = null, Dictionary<string, string> meta = null, Action<string, Axie2dBuilderResult> onComplete = null, bool flipX = false, string anim = "", bool isMorphed = false)
		{
			this.RenderAxieAsync(graphic, axiePackedId, GeneStore.ParseGene(genes), meta, onComplete, flipX, anim, isMorphed);
		}

		// Token: 0x06005459 RID: 21593 RVA: 0x0008ACEC File Offset: 0x00088EEC
		public void RenderAxieAsync(SkeletonGraphic graphic, string axiePackedId, BigInteger genes = default(BigInteger), Dictionary<string, string> meta = null, Action<string, Axie2dBuilderResult> onComplete = null, bool flipX = false, string anim = "", bool isMorphed = false)
		{
			this.RequestAxie(axiePackedId, genes, meta, delegate(string id, Axie2dBuilderResult result)
			{
				if (!(graphic == null) && !(graphic.gameObject == null) && result != null && !(result.skeletonDataAsset == null))
				{
					graphic.SafeActive(true);
					graphic.initialFlipX = flipX;
					graphic.skeletonDataAsset = result.skeletonDataAsset;
					graphic.material = result.sharedGraphicMaterial;
					graphic.Initialize(true);
					graphic.Skeleton.SetSkin("default");
					graphic.Skeleton.SetSlotsToSetupPose();
					graphic.AnimationState.SetAnimation(0, anim.IsOk() ? anim : "action/idle/normal", true);
					string bodyClass;
					string bodyId;
					if (result.adultCombo != null && result.adultCombo.ContainsKey("body") && result.adultCombo["body"].Contains("mystic") && result.adultCombo.TryGetValue("body-class", out bodyClass) && result.adultCombo.TryGetValue("body-id", out bodyId))
					{
						graphic.gameObject.GetOrAddComponent<MysticIdGraphicController>().Init(bodyClass, bodyId);
					}
					Axie2dSpineGenerator.StarterAxie2DBuilderResult starterAxie2DBuilderResult = result as Axie2dSpineGenerator.StarterAxie2DBuilderResult;
					if (starterAxie2DBuilderResult != null)
					{
						StarterSpineAnimMixConfig mixAnimConfig = starterAxie2DBuilderResult.starterInfo.GetMixAnimConfig();
						if (mixAnimConfig != null)
						{
							foreach (StarterSpineAnimMixConfig.MixAnim mixAnim in mixAnimConfig.mixAnims)
							{
								graphic.AnimationState.SetAnimation(mixAnim.channel, mixAnim.anim, true);
							}
						}
					}
					graphic.SafeActive(false);
					graphic.SafeActive(true);
					graphic.gameObject.GetOrAddComponent<AutoBlendAnimGraphicController>();
					bool flag = meta != null && meta.Count > 0;
					AccessoryGraphicController accessoryGraphicController = graphic.GetComponentInChildren<AccessoryGraphicController>(true);
					if (accessoryGraphicController != null)
					{
						accessoryGraphicController.gameObject.SetActive(false);
					}
					if (flag)
					{
						if (accessoryGraphicController == null)
						{
							GameObject gameObject = new GameObject("AccessoryController");
							gameObject.transform.SetParent(graphic.transform, false);
							accessoryGraphicController = gameObject.AddComponent<AccessoryGraphicController>();
						}
						accessoryGraphicController.Init(HttpConstants.Current.accessory.ingameDefaultScale);
						accessoryGraphicController.gameObject.SetActive(true);
						foreach (string accessoryName in meta.Values)
						{
							accessoryGraphicController.Equip(accessoryName);
						}
					}
					Action<string, Axie2dBuilderResult> onComplete2 = onComplete;
					if (onComplete2 != null)
					{
						onComplete2(id, result);
					}
					Runner.StartCoroutine(this.CustomizeAccessories(axiePackedId, graphic, meta != null), null);
					return;
				}
				Runner.StartCoroutine(this.CustomizeAccessories(axiePackedId, graphic, meta != null), null);
				Action<string, Axie2dBuilderResult> onComplete3 = onComplete;
				if (onComplete3 == null)
				{
					return;
				}
				onComplete3(id, result);
			}, isMorphed);
		}

		// Token: 0x0600545A RID: 21594 RVA: 0x0008AD55 File Offset: 0x00088F55
		private IEnumerator RequestAxieStarter(string packedId, int bodyStage, Action<string, Axie2dBuilderResult> onComplete = null)
		{
			int axieId = (int)packedId.UnpackId().Item2;
			StarterAxiesStageInfos starterAxiesStageInfos = Locator<DataSystem>.Instance.Get<StarterAxiesStageInfos>(null);
			StarterAxiesStageInfo starterAxieStageInfo = starterAxiesStageInfos.Get(axieId, bodyStage);
			if (starterAxieStageInfo == null)
			{
				starterAxieStageInfo = starterAxiesStageInfos.FirstOrDefault((StarterAxiesStageInfo r) => r.axieId == axieId);
			}
			StarterAxiesStageInfo starterAxieStageInfo2 = starterAxieStageInfo;
			string text = (starterAxieStageInfo2 != null) ? starterAxieStageInfo2.asset : null;
			if (text == null)
			{
				Action<string, Axie2dBuilderResult> onComplete2 = onComplete;
				if (onComplete2 != null)
				{
					onComplete2(packedId, null);
				}
				yield break;
			}
			UnitySingleton<MasterAssetDB>.instance.LoadAsync<SkeletonDataAsset>(text, delegate(string s, SkeletonDataAsset dataAsset)
			{
				AtlasAssetBase atlasAssetBase = dataAsset.atlasAssets.FirstOrDefault<AtlasAssetBase>();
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
				Material sharedGraphicMaterial = material;
				dataAsset.name = packedId + "_SkeletonData";
				Axie2dSpineGenerator.StarterAxie2DBuilderResult arg = new Axie2dSpineGenerator.StarterAxie2DBuilderResult
				{
					skeletonDataAsset = dataAsset,
					sharedGraphicMaterial = sharedGraphicMaterial,
					starterInfo = starterAxieStageInfo
				};
				Action<string, Axie2dBuilderResult> onComplete3 = onComplete;
				if (onComplete3 == null)
				{
					return;
				}
				onComplete3(packedId, arg);
			}, null);
			yield break;
		}

		// Token: 0x0400176C RID: 5996
		private readonly Dictionary<string, HashSet<string>> accessories = new Dictionary<string, HashSet<string>>();

		// Token: 0x0400176D RID: 5997
		private const float DEFAULT_SCALE = 0.003125f;

		// Token: 0x0400176E RID: 5998
		private readonly Dictionary<string, Axie2dSpineGenerator.RequestInfo> cached = new Dictionary<string, Axie2dSpineGenerator.RequestInfo>();

		// Token: 0x02000677 RID: 1655
		private class RequestInfo
		{
			// Token: 0x0400176F RID: 5999
			public string packedId;

			// Token: 0x04001770 RID: 6000
			public bool done;

			// Token: 0x04001771 RID: 6001
			public BigInteger genes;

			// Token: 0x04001772 RID: 6002
			public Dictionary<string, string> meta = new Dictionary<string, string>();

			// Token: 0x04001773 RID: 6003
			public Action<string, Axie2dBuilderResult> onComplete;

			// Token: 0x04001774 RID: 6004
			public Axie2dBuilderResult result;

			// Token: 0x04001775 RID: 6005
			public float scale;

			// Token: 0x04001776 RID: 6006
			public int tryCount;
		}

		// Token: 0x02000678 RID: 1656
		public class StarterAxie2DBuilderResult : Axie2dBuilderResult
		{
			// Token: 0x04001777 RID: 6007
			public StarterAxiesStageInfo starterInfo;
		}
	}
}
