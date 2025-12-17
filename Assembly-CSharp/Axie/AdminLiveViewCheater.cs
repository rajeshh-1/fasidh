using System;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200085A RID: 2138
	public class AdminLiveViewCheater : KeyCheater
	{
		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06005DC7 RID: 24007 RVA: 0x000B207F File Offset: 0x000B027F
		protected override KeyCode[] keys
		{
			get
			{
				KeyCode[] array = new KeyCode[8];
				RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.BD2BBFB8B53730D22CE96FD8D692E58BD6BD34EE9EE58A27EB5C491557EF647F).FieldHandle);
				return array;
			}
		}

		// Token: 0x06005DC8 RID: 24008 RVA: 0x000B2094 File Offset: 0x000B0294
		protected override void Execute()
		{
			UnitySingleton<UIManager>.instance.Show("AdminLiveView", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}
	}
}
