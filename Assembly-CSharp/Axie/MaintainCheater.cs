using System;
using System.Runtime.CompilerServices;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200085F RID: 2143
	public class MaintainCheater : KeyCheater
	{
		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06005DE4 RID: 24036 RVA: 0x000B23D8 File Offset: 0x000B05D8
		protected override KeyCode[] keys
		{
			get
			{
				KeyCode[] array = new KeyCode[8];
				RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.3ED3F94B2032589FD31C6DD55D9DBF75C357A02AC0CD4E614361202171FB9C66).FieldHandle);
				return array;
			}
		}

		// Token: 0x06005DE5 RID: 24037 RVA: 0x000B23EB File Offset: 0x000B05EB
		protected override bool ShouldCheckKey()
		{
			return !MaintainCheater.passed && !Application.isMobilePlatform;
		}

		// Token: 0x06005DE6 RID: 24038 RVA: 0x000B2400 File Offset: 0x000B0600
		protected override bool ShouldCheckSwipe()
		{
			return !MaintainCheater.passed && Application.isMobilePlatform;
		}

		// Token: 0x06005DE7 RID: 24039 RVA: 0x000B2415 File Offset: 0x000B0615
		protected override void Execute()
		{
			MaintainCheater.passed = true;
			SignalHub.Emit<BypassMaintenanceScreen>(new BypassMaintenanceScreen());
		}

		// Token: 0x04001EBC RID: 7868
		public static bool passed;
	}
}
