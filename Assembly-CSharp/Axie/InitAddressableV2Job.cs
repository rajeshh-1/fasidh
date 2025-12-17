using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F7F RID: 3967
	public class InitAddressableV2Job : AsyncJob
	{
		// Token: 0x17001650 RID: 5712
		// (get) Token: 0x06007E2D RID: 32301 RVA: 0x0011A916 File Offset: 0x00118B16
		public override float Weight
		{
			get
			{
				return 10f;
			}
		}

		// Token: 0x06007E2E RID: 32302 RVA: 0x0011A920 File Offset: 0x00118B20
		protected override Task ExecuteAsync()
		{
			InitAddressableV2Job.<ExecuteAsync>d__2 <ExecuteAsync>d__;
			<ExecuteAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteAsync>d__.<>4__this = this;
			<ExecuteAsync>d__.<>1__state = -1;
			<ExecuteAsync>d__.<>t__builder.Start<InitAddressableV2Job.<ExecuteAsync>d__2>(ref <ExecuteAsync>d__);
			return <ExecuteAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06007E2F RID: 32303 RVA: 0x0011A964 File Offset: 0x00118B64
		private Task<AddressableSystem> SafeInitSystem(string baseUrl)
		{
			InitAddressableV2Job.<SafeInitSystem>d__3 <SafeInitSystem>d__;
			<SafeInitSystem>d__.<>t__builder = AsyncTaskMethodBuilder<AddressableSystem>.Create();
			<SafeInitSystem>d__.<>4__this = this;
			<SafeInitSystem>d__.baseUrl = baseUrl;
			<SafeInitSystem>d__.<>1__state = -1;
			<SafeInitSystem>d__.<>t__builder.Start<InitAddressableV2Job.<SafeInitSystem>d__3>(ref <SafeInitSystem>d__);
			return <SafeInitSystem>d__.<>t__builder.Task;
		}

		// Token: 0x06007E30 RID: 32304 RVA: 0x0011A9B0 File Offset: 0x00118BB0
		private Task<AssetMap> SafeLoadAssetMap(AddressableSystem system)
		{
			InitAddressableV2Job.<SafeLoadAssetMap>d__4 <SafeLoadAssetMap>d__;
			<SafeLoadAssetMap>d__.<>t__builder = AsyncTaskMethodBuilder<AssetMap>.Create();
			<SafeLoadAssetMap>d__.<>4__this = this;
			<SafeLoadAssetMap>d__.system = system;
			<SafeLoadAssetMap>d__.<>1__state = -1;
			<SafeLoadAssetMap>d__.<>t__builder.Start<InitAddressableV2Job.<SafeLoadAssetMap>d__4>(ref <SafeLoadAssetMap>d__);
			return <SafeLoadAssetMap>d__.<>t__builder.Task;
		}

		// Token: 0x06007E31 RID: 32305 RVA: 0x0011A9FB File Offset: 0x00118BFB
		private AssetMap GetLocalAssetMap()
		{
			return Resources.Load<AssetMap>("AssetMap/AssetMap");
		}

		// Token: 0x06007E32 RID: 32306 RVA: 0x0011AA08 File Offset: 0x00118C08
		private Task ShowError()
		{
			InitAddressableV2Job.<ShowError>d__6 <ShowError>d__;
			<ShowError>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ShowError>d__.<>1__state = -1;
			<ShowError>d__.<>t__builder.Start<InitAddressableV2Job.<ShowError>d__6>(ref <ShowError>d__);
			return <ShowError>d__.<>t__builder.Task;
		}

		// Token: 0x06007E33 RID: 32307 RVA: 0x0011AA44 File Offset: 0x00118C44
		private Task ConfirmDownload(float totalSize)
		{
			InitAddressableV2Job.<ConfirmDownload>d__7 <ConfirmDownload>d__;
			<ConfirmDownload>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ConfirmDownload>d__.totalSize = totalSize;
			<ConfirmDownload>d__.<>1__state = -1;
			<ConfirmDownload>d__.<>t__builder.Start<InitAddressableV2Job.<ConfirmDownload>d__7>(ref <ConfirmDownload>d__);
			return <ConfirmDownload>d__.<>t__builder.Task;
		}
	}
}
