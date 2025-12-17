using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Axie
{
	// Token: 0x02001080 RID: 4224
	public class AddressableSystem
	{
		// Token: 0x1700169D RID: 5789
		// (get) Token: 0x06008226 RID: 33318 RVA: 0x0012933E File Offset: 0x0012753E
		// (set) Token: 0x06008227 RID: 33319 RVA: 0x00129346 File Offset: 0x00127546
		public bool HasUpdate { get; private set; }

		// Token: 0x06008228 RID: 33320 RVA: 0x0012934F File Offset: 0x0012754F
		public AddressableSystem(string baseUrl)
		{
			this._baseUrl = baseUrl;
		}

		// Token: 0x06008229 RID: 33321 RVA: 0x00129360 File Offset: 0x00127560
		public Task<long> InitAsync()
		{
			AddressableSystem.<InitAsync>d__8 <InitAsync>d__;
			<InitAsync>d__.<>t__builder = AsyncTaskMethodBuilder<long>.Create();
			<InitAsync>d__.<>4__this = this;
			<InitAsync>d__.<>1__state = -1;
			<InitAsync>d__.<>t__builder.Start<AddressableSystem.<InitAsync>d__8>(ref <InitAsync>d__);
			return <InitAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600822A RID: 33322 RVA: 0x001293A4 File Offset: 0x001275A4
		public Task<AssetMap> GetAssetMapAsync(Action<float> onProgress = null)
		{
			AddressableSystem.<GetAssetMapAsync>d__9 <GetAssetMapAsync>d__;
			<GetAssetMapAsync>d__.<>t__builder = AsyncTaskMethodBuilder<AssetMap>.Create();
			<GetAssetMapAsync>d__.onProgress = onProgress;
			<GetAssetMapAsync>d__.<>1__state = -1;
			<GetAssetMapAsync>d__.<>t__builder.Start<AddressableSystem.<GetAssetMapAsync>d__9>(ref <GetAssetMapAsync>d__);
			return <GetAssetMapAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600822B RID: 33323 RVA: 0x001293E8 File Offset: 0x001275E8
		public Task<bool> CheckForUpdateAsync()
		{
			AddressableSystem.<CheckForUpdateAsync>d__10 <CheckForUpdateAsync>d__;
			<CheckForUpdateAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<CheckForUpdateAsync>d__.<>4__this = this;
			<CheckForUpdateAsync>d__.<>1__state = -1;
			<CheckForUpdateAsync>d__.<>t__builder.Start<AddressableSystem.<CheckForUpdateAsync>d__10>(ref <CheckForUpdateAsync>d__);
			return <CheckForUpdateAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600822C RID: 33324 RVA: 0x0012942C File Offset: 0x0012762C
		public Task UpdateCatalogAsync()
		{
			AddressableSystem.<UpdateCatalogAsync>d__11 <UpdateCatalogAsync>d__;
			<UpdateCatalogAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<UpdateCatalogAsync>d__.<>4__this = this;
			<UpdateCatalogAsync>d__.<>1__state = -1;
			<UpdateCatalogAsync>d__.<>t__builder.Start<AddressableSystem.<UpdateCatalogAsync>d__11>(ref <UpdateCatalogAsync>d__);
			return <UpdateCatalogAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600822D RID: 33325 RVA: 0x0012946F File Offset: 0x0012766F
		private string IdTransform(IResourceLocation res)
		{
			return res.InternalId.Replace("http://remote_url", this._baseUrl);
		}

		// Token: 0x0600822E RID: 33326 RVA: 0x00129487 File Offset: 0x00127687
		private void WebRequestOverride(UnityWebRequest wr)
		{
			if (wr.url.Contains("catalog_1.0"))
			{
				wr.url = wr.url.NoCache();
			}
		}

		// Token: 0x04003BA6 RID: 15270
		private const string kAssetMap = "AssetMap";

		// Token: 0x04003BA7 RID: 15271
		private const string kCatalogName = "catalog_1.0";

		// Token: 0x04003BA8 RID: 15272
		private string _baseUrl;
	}
}
