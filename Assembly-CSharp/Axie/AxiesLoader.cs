using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Axie
{
	// Token: 0x0200100E RID: 4110
	public class AxiesLoader
	{
		// Token: 0x06008071 RID: 32881 RVA: 0x00123788 File Offset: 0x00121988
		public static Task<bool> LoadAll(bool showLoading = false, Action<bool> onComplete = null)
		{
			AxiesLoader.<LoadAll>d__0 <LoadAll>d__;
			<LoadAll>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<LoadAll>d__.showLoading = showLoading;
			<LoadAll>d__.onComplete = onComplete;
			<LoadAll>d__.<>1__state = -1;
			<LoadAll>d__.<>t__builder.Start<AxiesLoader.<LoadAll>d__0>(ref <LoadAll>d__);
			return <LoadAll>d__.<>t__builder.Task;
		}

		// Token: 0x06008072 RID: 32882 RVA: 0x001237D4 File Offset: 0x001219D4
		public static Task<FluxAction> LoadStarterAxies()
		{
			AxiesLoader.<LoadStarterAxies>d__1 <LoadStarterAxies>d__;
			<LoadStarterAxies>d__.<>t__builder = AsyncTaskMethodBuilder<FluxAction>.Create();
			<LoadStarterAxies>d__.<>1__state = -1;
			<LoadStarterAxies>d__.<>t__builder.Start<AxiesLoader.<LoadStarterAxies>d__1>(ref <LoadStarterAxies>d__);
			return <LoadStarterAxies>d__.<>t__builder.Task;
		}

		// Token: 0x06008073 RID: 32883 RVA: 0x00123810 File Offset: 0x00121A10
		public static Task<Dictionary<int, FluxAction>> LoadAllRoninAxies()
		{
			AxiesLoader.<LoadAllRoninAxies>d__2 <LoadAllRoninAxies>d__;
			<LoadAllRoninAxies>d__.<>t__builder = AsyncTaskMethodBuilder<Dictionary<int, FluxAction>>.Create();
			<LoadAllRoninAxies>d__.<>1__state = -1;
			<LoadAllRoninAxies>d__.<>t__builder.Start<AxiesLoader.<LoadAllRoninAxies>d__2>(ref <LoadAllRoninAxies>d__);
			return <LoadAllRoninAxies>d__.<>t__builder.Task;
		}

		// Token: 0x06008074 RID: 32884 RVA: 0x0012384C File Offset: 0x00121A4C
		public static Task<Dictionary<int, FluxAction>> LoadAllAxieConfigs()
		{
			AxiesLoader.<LoadAllAxieConfigs>d__3 <LoadAllAxieConfigs>d__;
			<LoadAllAxieConfigs>d__.<>t__builder = AsyncTaskMethodBuilder<Dictionary<int, FluxAction>>.Create();
			<LoadAllAxieConfigs>d__.<>1__state = -1;
			<LoadAllAxieConfigs>d__.<>t__builder.Start<AxiesLoader.<LoadAllAxieConfigs>d__3>(ref <LoadAllAxieConfigs>d__);
			return <LoadAllAxieConfigs>d__.<>t__builder.Task;
		}

		// Token: 0x06008075 RID: 32885 RVA: 0x00123888 File Offset: 0x00121A88
		public static Task LoadAccessories()
		{
			AxiesLoader.<LoadAccessories>d__4 <LoadAccessories>d__;
			<LoadAccessories>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<LoadAccessories>d__.<>1__state = -1;
			<LoadAccessories>d__.<>t__builder.Start<AxiesLoader.<LoadAccessories>d__4>(ref <LoadAccessories>d__);
			return <LoadAccessories>d__.<>t__builder.Task;
		}
	}
}
