using System;
using System.Collections.Generic;
using System.Numerics;
using Axie;
using AxieCore.Singleton;
using AxieMixerHelper;
using Core;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;

namespace AxieMixer.Unity.Helper
{
	// Token: 0x02000673 RID: 1651
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{

	})]
	public class GeneStore : UnitySingleton<GeneStore>, IGeneStore
	{
		// Token: 0x06005444 RID: 21572 RVA: 0x0008A6B8 File Offset: 0x000888B8
		public void GetGenesAsync(string packedId, UnityAction<BigInteger> onCompleted)
		{
			if (string.IsNullOrEmpty(packedId))
			{
				if (onCompleted != null)
				{
					onCompleted(BigInteger.Zero);
				}
				return;
			}
			if (this.cache.ContainsKey(packedId))
			{
				GeneStore.GeneRequestInfo geneRequestInfo = this.cache[packedId];
				if (!geneRequestInfo.done)
				{
					GeneStore.GeneRequestInfo geneRequestInfo2 = geneRequestInfo;
					geneRequestInfo2.onCompleted = (UnityAction<BigInteger>)Delegate.Combine(geneRequestInfo2.onCompleted, onCompleted);
					return;
				}
				if (onCompleted != null)
				{
					onCompleted(geneRequestInfo.genes);
					return;
				}
			}
			else
			{
				if (packedId.IsStarterAxieId())
				{
					Debug.LogError("fix me: starter axie needs body stage");
					StarterAxieInfo starterAxieInfo = Locator<DataSystem>.Instance.Get<StarterAxieInfos>(null).Get((int)packedId.UnpackId().Item2);
					BigInteger? bigInteger = (starterAxieInfo != null) ? new BigInteger?(starterAxieInfo.GeneBigInt()) : null;
					if (bigInteger != null)
					{
						if (onCompleted != null)
						{
							onCompleted(bigInteger.Value);
						}
						return;
					}
				}
				AxieData axieData = GameServerAPI.AxiesData.Find(packedId);
				if (axieData != null)
				{
					if (onCompleted != null)
					{
						onCompleted(axieData.genesBigInt);
						return;
					}
				}
				else
				{
					GeneStore.GeneRequestInfo geneRequestInfo3 = new GeneStore.GeneRequestInfo
					{
						id = packedId,
						onCompleted = onCompleted,
						done = false
					};
					this.cache.Add(packedId, geneRequestInfo3);
					this.LoadGenes(geneRequestInfo3);
				}
			}
		}

		// Token: 0x06005445 RID: 21573 RVA: 0x0008A7DD File Offset: 0x000889DD
		public void Cache(string packedId, BigInteger genes)
		{
			this.cache[packedId] = new GeneStore.GeneRequestInfo
			{
				id = packedId,
				genes = genes,
				done = true
			};
		}

		// Token: 0x06005446 RID: 21574 RVA: 0x0008A808 File Offset: 0x00088A08
		private void LoadGenes(GeneStore.GeneRequestInfo info)
		{
			ValueTuple<AxieType, long, string> valueTuple = info.id.UnpackId();
			AxieType item = valueTuple.Item1;
			long item2 = valueTuple.Item2;
			string item3 = valueTuple.Item3;
			GameServerAPI.Dispatch(FluxActions.GetAxie(item, item2, item3), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					info.Complete(BigInteger.Zero);
					return;
				}
				AxieData axieData = JsonConvert.DeserializeObject<AxieData>(action.response);
				info.Complete(axieData.genesBigInt);
			});
		}

		// Token: 0x06005447 RID: 21575 RVA: 0x0008A864 File Offset: 0x00088A64
		public static BigInteger ParseGene(string str)
		{
			return MixerCache.GetGenesBigInt(str);
		}

		// Token: 0x04001766 RID: 5990
		private readonly Dictionary<string, GeneStore.GeneRequestInfo> cache = new Dictionary<string, GeneStore.GeneRequestInfo>();

		// Token: 0x02000674 RID: 1652
		private class GeneRequestInfo
		{
			// Token: 0x06005449 RID: 21577 RVA: 0x0008A87F File Offset: 0x00088A7F
			public void Complete(BigInteger theGenes)
			{
				this.genes = theGenes;
				this.done = true;
				UnityAction<BigInteger> unityAction = this.onCompleted;
				if (unityAction != null)
				{
					unityAction(theGenes);
				}
				this.onCompleted = null;
			}

			// Token: 0x04001767 RID: 5991
			public bool done;

			// Token: 0x04001768 RID: 5992
			public BigInteger genes;

			// Token: 0x04001769 RID: 5993
			public string id;

			// Token: 0x0400176A RID: 5994
			public UnityAction<BigInteger> onCompleted;
		}
	}
}
