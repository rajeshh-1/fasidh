using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010CF RID: 4303
	public class DelegationData
	{
		// Token: 0x06008395 RID: 33685 RVA: 0x0012FB50 File Offset: 0x0012DD50
		public void SyncAndCheckAxieGeneMorphs()
		{
			AxiesData axiesData = GameServerAPI.AxiesData;
			AxieConfigsData axieConfigs = GameServerAPI.AxieConfigs;
			IEnumerable<AxieData> enumerable = from axie in axiesData.Items
			where axie.IsDelegated()
			select axie;
			foreach (string text in this.cacheGeneInfos.Keys.ToList<string>())
			{
				if (axiesData.Find(text) == null)
				{
					this.cacheGeneInfos.Remove(text);
				}
			}
			foreach (AxieData axie2 in enumerable)
			{
				if (this.HasDiff(axie2))
				{
					this.MarkWarning(axie2, true);
				}
				this.AddOrUpdate(axie2);
			}
			ClientData.CheckSave();
		}

		// Token: 0x06008396 RID: 33686 RVA: 0x0012FC4C File Offset: 0x0012DE4C
		public List<AxieData> GetWarningButNotNotifyAxies()
		{
			AxiesData axies = GameServerAPI.AxiesData;
			return (from kv in this.cacheGeneInfos
			where kv.Value.hasWarning && !kv.Value.hasNotify
			select axies.Find(kv.Key) into axie
			where axie != null
			select axie).ToList<AxieData>();
		}

		// Token: 0x06008397 RID: 33687 RVA: 0x0012FCCE File Offset: 0x0012DECE
		public void MarkAllAsNotified()
		{
			this.cacheGeneInfos.Values.ForEach(delegate(CacheMorphGeneInfo info)
			{
				info.hasNotify = true;
			});
		}

		// Token: 0x06008398 RID: 33688 RVA: 0x0012FD00 File Offset: 0x0012DF00
		private bool HasDiff(AxieData axie)
		{
			CacheMorphGeneInfo cacheMorphGeneInfo;
			if (!this.cacheGeneInfos.TryGetValue(axie.Id, out cacheMorphGeneInfo))
			{
				return false;
			}
			AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(axie.Id);
			long num = (axieConfig != null) ? axieConfig.id : 0L;
			return cacheMorphGeneInfo.axieConfigId != num || cacheMorphGeneInfo.geneMorph != axie.genesMetamorph;
		}

		// Token: 0x06008399 RID: 33689 RVA: 0x0012FD64 File Offset: 0x0012DF64
		public bool HasWarning(AxieData axie)
		{
			CacheMorphGeneInfo cacheMorphGeneInfo;
			return this.cacheGeneInfos.TryGetValue(axie.Id, out cacheMorphGeneInfo) && cacheMorphGeneInfo.hasWarning;
		}

		// Token: 0x0600839A RID: 33690 RVA: 0x0012FD90 File Offset: 0x0012DF90
		public void MarkWarning(AxieData axie, bool value)
		{
			CacheMorphGeneInfo cacheMorphGeneInfo;
			if (!this.cacheGeneInfos.TryGetValue(axie.Id, out cacheMorphGeneInfo))
			{
				return;
			}
			cacheMorphGeneInfo.hasWarning = value;
			cacheMorphGeneInfo.hasNotify = false;
		}

		// Token: 0x0600839B RID: 33691 RVA: 0x0012FDC1 File Offset: 0x0012DFC1
		public bool HasCache(AxieData axie)
		{
			return this.cacheGeneInfos.ContainsKey(axie.Id);
		}

		// Token: 0x0600839C RID: 33692 RVA: 0x0012FDD4 File Offset: 0x0012DFD4
		public void AddOrUpdate(AxieData axie)
		{
			CacheMorphGeneInfo cacheMorphGeneInfo;
			if (!this.cacheGeneInfos.TryGetValue(axie.Id, out cacheMorphGeneInfo))
			{
				cacheMorphGeneInfo = (this.cacheGeneInfos[axie.Id] = new CacheMorphGeneInfo());
			}
			AxieConfig axieConfig = GameServerAPI.AxieConfigs.Find(axie.Id);
			long axieConfigId = (axieConfig != null) ? axieConfig.id : 0L;
			cacheMorphGeneInfo.axieConfigId = axieConfigId;
			cacheMorphGeneInfo.geneMorph = axie.genesMetamorph;
		}

		// Token: 0x04003D29 RID: 15657
		[JsonProperty]
		private Dictionary<string, CacheMorphGeneInfo> cacheGeneInfos = new Dictionary<string, CacheMorphGeneInfo>();
	}
}
