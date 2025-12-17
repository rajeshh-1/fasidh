using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200085C RID: 2140
	public class ConsoleCheatListener : KeyCheater
	{
		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06005DD0 RID: 24016 RVA: 0x000B2166 File Offset: 0x000B0366
		protected override KeyCode[] keys
		{
			get
			{
				KeyCode[] array = new KeyCode[8];
				RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.47EB0966FD9E1A73B9539E9B69414A1FD0585BC0DBDAD41412E134663B19FD34).FieldHandle);
				return array;
			}
		}

		// Token: 0x06005DD1 RID: 24017 RVA: 0x000B2179 File Offset: 0x000B0379
		protected override bool ShouldCheckKey()
		{
			return !Application.isMobilePlatform && !(ConsoleCheat.instance == null);
		}

		// Token: 0x06005DD2 RID: 24018 RVA: 0x000B2194 File Offset: 0x000B0394
		protected override bool ShouldCheckSwipe()
		{
			return Application.isMobilePlatform && !(ConsoleCheat.instance == null);
		}

		// Token: 0x06005DD3 RID: 24019 RVA: 0x000B21AF File Offset: 0x000B03AF
		protected override void Execute()
		{
			ConsoleCheat.instance.SwitchActive();
		}
	}
}
