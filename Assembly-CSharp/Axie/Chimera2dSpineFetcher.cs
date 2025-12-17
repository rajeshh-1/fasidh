using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200113B RID: 4411
	public class Chimera2dSpineFetcher
	{
		// Token: 0x06008548 RID: 34120 RVA: 0x00133EA0 File Offset: 0x001320A0
		public static void RenderAsync(SkeletonGraphic graphic, string chimeraId, Action<string, SkeletonAsset> callback)
		{
			Chimera2dSpineFetcher.<RenderAsync>d__0 <RenderAsync>d__;
			<RenderAsync>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<RenderAsync>d__.graphic = graphic;
			<RenderAsync>d__.chimeraId = chimeraId;
			<RenderAsync>d__.callback = callback;
			<RenderAsync>d__.<>1__state = -1;
			<RenderAsync>d__.<>t__builder.Start<Chimera2dSpineFetcher.<RenderAsync>d__0>(ref <RenderAsync>d__);
		}

		// Token: 0x06008549 RID: 34121 RVA: 0x00133EE8 File Offset: 0x001320E8
		public static string GetChimeraId(string packedId)
		{
			string result = packedId;
			int num = packedId.IndexOf(":", StringComparison.Ordinal);
			if (num > 0)
			{
				result = packedId.Substring(0, num);
			}
			return result;
		}

		// Token: 0x0600854A RID: 34122 RVA: 0x00133F14 File Offset: 0x00132114
		private static Task<SkeletonAsset> InitRender(SkeletonGraphic graphic, string chimeraId)
		{
			Chimera2dSpineFetcher.<InitRender>d__2 <InitRender>d__;
			<InitRender>d__.<>t__builder = AsyncTaskMethodBuilder<SkeletonAsset>.Create();
			<InitRender>d__.graphic = graphic;
			<InitRender>d__.chimeraId = chimeraId;
			<InitRender>d__.<>1__state = -1;
			<InitRender>d__.<>t__builder.Start<Chimera2dSpineFetcher.<InitRender>d__2>(ref <InitRender>d__);
			return <InitRender>d__.<>t__builder.Task;
		}

		// Token: 0x0600854B RID: 34123 RVA: 0x00133F60 File Offset: 0x00132160
		private static Task<SkeletonAsset> RequestAsync(string packedId)
		{
			Chimera2dSpineFetcher.<RequestAsync>d__3 <RequestAsync>d__;
			<RequestAsync>d__.<>t__builder = AsyncTaskMethodBuilder<SkeletonAsset>.Create();
			<RequestAsync>d__.packedId = packedId;
			<RequestAsync>d__.<>1__state = -1;
			<RequestAsync>d__.<>t__builder.Start<Chimera2dSpineFetcher.<RequestAsync>d__3>(ref <RequestAsync>d__);
			return <RequestAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600854C RID: 34124 RVA: 0x00133FA4 File Offset: 0x001321A4
		private static void RemoveAccessories(Transform transform)
		{
			for (int i = 0; i < 10; i++)
			{
				Transform transform2 = transform.Find("Accessory");
				if (!(transform2 != null))
				{
					break;
				}
				UnityEngine.Object.Destroy(transform2.gameObject);
			}
		}
	}
}
