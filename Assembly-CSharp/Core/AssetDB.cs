using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core.Asset;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Core
{
	// Token: 0x020013F3 RID: 5107
	public class AssetDB
	{
		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x06009288 RID: 37512 RVA: 0x0015EDEF File Offset: 0x0015CFEF
		private LogChannel Logger
		{
			get
			{
				return Log.Get("AssetDB");
			}
		}

		// Token: 0x06009289 RID: 37513 RVA: 0x0015EDFB File Offset: 0x0015CFFB
		public void Add(AssetMap assetMap, bool remote = false)
		{
			if (remote)
			{
				this._remoteMaps.Add(assetMap);
			}
			this.AddPreloadAssets(assetMap.PreloadGroups);
			this.AddOnDemandAssets(assetMap.OnDemandGroups);
		}

		// Token: 0x0600928A RID: 37514 RVA: 0x0015EE24 File Offset: 0x0015D024
		private void AddPreloadAssets(IEnumerable<PreloadedAssetGroup> groups)
		{
			foreach (PreloadedAssetGroup preloadedAssetGroup in groups)
			{
				List<string> list = this.EnsureGroupAddress(preloadedAssetGroup.Id);
				foreach (AssetInfo assetInfo in preloadedAssetGroup.AssetInfos)
				{
					string text = preloadedAssetGroup.Id + "/" + assetInfo.id;
					list.Add(text);
					this._loadedAssets[text] = assetInfo.asset;
				}
			}
		}

		// Token: 0x0600928B RID: 37515 RVA: 0x0015EEE0 File Offset: 0x0015D0E0
		private void AddOnDemandAssets(IEnumerable<OnDemandAssetGroup> groups)
		{
			foreach (OnDemandAssetGroup onDemandAssetGroup in groups)
			{
				List<string> list = this.EnsureGroupAddress(onDemandAssetGroup.Id);
				foreach (AssetRefInfo assetRefInfo in onDemandAssetGroup.AssetRefInfos)
				{
					string text = onDemandAssetGroup.Id + "/" + assetRefInfo.id;
					list.Add(text);
					this._cacheAssetRefs[text] = assetRefInfo.assetRef;
				}
			}
		}

		// Token: 0x0600928C RID: 37516 RVA: 0x0015EF9C File Offset: 0x0015D19C
		public bool Exist(string address)
		{
			return this._loadedAssets.ContainsKey(address) || this._cacheAssetRefs.ContainsKey(address);
		}

		// Token: 0x0600928D RID: 37517 RVA: 0x0015EFBA File Offset: 0x0015D1BA
		public bool IsLoaded(string address)
		{
			if (address == null)
			{
				address = string.Empty;
			}
			return this._loadedAssets.ContainsKey(address ?? string.Empty);
		}

		// Token: 0x0600928E RID: 37518 RVA: 0x0015EFDB File Offset: 0x0015D1DB
		public bool TryGet<T>(string address, out T asset) where T : UnityEngine.Object
		{
			asset = this.Get<T>(address);
			return asset != null;
		}

		// Token: 0x0600928F RID: 37519 RVA: 0x0015EFFC File Offset: 0x0015D1FC
		public T Get<T>(string address) where T : UnityEngine.Object
		{
			UnityEngine.Object @object;
			if (!this._loadedAssets.TryGetValue(address ?? string.Empty, out @object))
			{
				this.Logger.Warning(string.Concat(new string[]
				{
					"Could not found asset [",
					address,
					"] [",
					typeof(T).Name,
					"]"
				}), null);
				return default(T);
			}
			return @object as T;
		}

		// Token: 0x06009290 RID: 37520 RVA: 0x0015F07C File Offset: 0x0015D27C
		public Task<T> GetAsync<T>(string address) where T : UnityEngine.Object
		{
			AssetDB.<GetAsync>d__14<T> <GetAsync>d__;
			<GetAsync>d__.<>t__builder = AsyncTaskMethodBuilder<T>.Create();
			<GetAsync>d__.<>4__this = this;
			<GetAsync>d__.address = address;
			<GetAsync>d__.<>1__state = -1;
			<GetAsync>d__.<>t__builder.Start<AssetDB.<GetAsync>d__14<T>>(ref <GetAsync>d__);
			return <GetAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06009291 RID: 37521 RVA: 0x0015F0C7 File Offset: 0x0015D2C7
		public void ReleaseGroup(string groupId)
		{
			this.ReleaseAssets(this.GetAddresses(groupId));
		}

		// Token: 0x06009292 RID: 37522 RVA: 0x0015F0D6 File Offset: 0x0015D2D6
		public void ReleaseAsset(string address)
		{
			this.ReleaseAssets(new string[]
			{
				address
			});
		}

		// Token: 0x06009293 RID: 37523 RVA: 0x0015F0E8 File Offset: 0x0015D2E8
		public void ReleaseAssets(IEnumerable<string> addresses)
		{
			foreach (string text in addresses)
			{
				AssetReference assetReference;
				if (this.IsLoaded(text) && this._cacheAssetRefs.TryGetValue(text, out assetReference))
				{
					assetReference.ReleaseAsset();
					this._loadedAssets.Remove(text);
				}
			}
		}

		// Token: 0x06009294 RID: 37524 RVA: 0x0015F158 File Offset: 0x0015D358
		public Task PreloadGroup(string groupId)
		{
			AssetDB.<PreloadGroup>d__18 <PreloadGroup>d__;
			<PreloadGroup>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<PreloadGroup>d__.<>4__this = this;
			<PreloadGroup>d__.groupId = groupId;
			<PreloadGroup>d__.<>1__state = -1;
			<PreloadGroup>d__.<>t__builder.Start<AssetDB.<PreloadGroup>d__18>(ref <PreloadGroup>d__);
			return <PreloadGroup>d__.<>t__builder.Task;
		}

		// Token: 0x06009295 RID: 37525 RVA: 0x0015F1A4 File Offset: 0x0015D3A4
		public Task PreloadAssets(IEnumerable<string> addresses)
		{
			AssetDB.<PreloadAssets>d__19 <PreloadAssets>d__;
			<PreloadAssets>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<PreloadAssets>d__.<>4__this = this;
			<PreloadAssets>d__.addresses = addresses;
			<PreloadAssets>d__.<>1__state = -1;
			<PreloadAssets>d__.<>t__builder.Start<AssetDB.<PreloadAssets>d__19>(ref <PreloadAssets>d__);
			return <PreloadAssets>d__.<>t__builder.Task;
		}

		// Token: 0x06009296 RID: 37526 RVA: 0x0015F1F0 File Offset: 0x0015D3F0
		public Task PreDownloadAsset(string address)
		{
			AssetDB.<PreDownloadAsset>d__20 <PreDownloadAsset>d__;
			<PreDownloadAsset>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<PreDownloadAsset>d__.<>4__this = this;
			<PreDownloadAsset>d__.address = address;
			<PreDownloadAsset>d__.<>1__state = -1;
			<PreDownloadAsset>d__.<>t__builder.Start<AssetDB.<PreDownloadAsset>d__20>(ref <PreDownloadAsset>d__);
			return <PreDownloadAsset>d__.<>t__builder.Task;
		}

		// Token: 0x06009297 RID: 37527 RVA: 0x0015F23C File Offset: 0x0015D43C
		public Task PreDownloadAssets(IEnumerable<string> addresses)
		{
			AssetDB.<PreDownloadAssets>d__21 <PreDownloadAssets>d__;
			<PreDownloadAssets>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<PreDownloadAssets>d__.<>4__this = this;
			<PreDownloadAssets>d__.addresses = addresses;
			<PreDownloadAssets>d__.<>1__state = -1;
			<PreDownloadAssets>d__.<>t__builder.Start<AssetDB.<PreDownloadAssets>d__21>(ref <PreDownloadAssets>d__);
			return <PreDownloadAssets>d__.<>t__builder.Task;
		}

		// Token: 0x06009298 RID: 37528 RVA: 0x0015F288 File Offset: 0x0015D488
		public IEnumerable<string> GetAddresses(string groupId)
		{
			List<string> result;
			this._groupAddresses.TryGetValue(groupId, out result);
			return result;
		}

		// Token: 0x06009299 RID: 37529 RVA: 0x0015F2A8 File Offset: 0x0015D4A8
		private List<string> EnsureGroupAddress(string groupId)
		{
			List<string> result;
			if (!this._groupAddresses.TryGetValue(groupId, out result))
			{
				result = (this._groupAddresses[groupId] = new List<string>());
			}
			return result;
		}

		// Token: 0x0600929A RID: 37530 RVA: 0x0015F2DC File Offset: 0x0015D4DC
		public void Destroy()
		{
			foreach (AssetMap obj in this._remoteMaps)
			{
				Addressables.Release<AssetMap>(obj);
			}
			foreach (AssetReference assetReference in this._cacheAssetRefs.Values)
			{
				if (assetReference.Asset != null)
				{
					assetReference.ReleaseAsset();
				}
			}
		}

		// Token: 0x0400474D RID: 18253
		private readonly Dictionary<string, UnityEngine.Object> _loadedAssets = new Dictionary<string, UnityEngine.Object>();

		// Token: 0x0400474E RID: 18254
		private readonly Dictionary<string, AssetReference> _cacheAssetRefs = new Dictionary<string, AssetReference>();

		// Token: 0x0400474F RID: 18255
		private readonly Dictionary<string, List<string>> _groupAddresses = new Dictionary<string, List<string>>();

		// Token: 0x04004750 RID: 18256
		private List<AssetMap> _remoteMaps = new List<AssetMap>();

		// Token: 0x04004751 RID: 18257
		private HashSet<string> _loadingAssets = new HashSet<string>();
	}
}
