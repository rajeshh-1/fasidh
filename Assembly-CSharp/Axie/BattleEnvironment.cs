using System;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000950 RID: 2384
	[UnitySingleton(UnitySingletonAttribute.Type.ExistsInScene, true, "", false, new string[]
	{

	})]
	public sealed class BattleEnvironment : UnitySingleton<BattleEnvironment>
	{
		// Token: 0x06006291 RID: 25233 RVA: 0x000C1E8C File Offset: 0x000C008C
		protected override void InitManager()
		{
			base.InitManager();
			this.InitWorld(1f);
		}

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06006292 RID: 25234 RVA: 0x000C1E9F File Offset: 0x000C009F
		// (set) Token: 0x06006293 RID: 25235 RVA: 0x000C1EA7 File Offset: 0x000C00A7
		public float viewWidth { get; private set; }

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x06006294 RID: 25236 RVA: 0x000C1EB0 File Offset: 0x000C00B0
		// (set) Token: 0x06006295 RID: 25237 RVA: 0x000C1EB8 File Offset: 0x000C00B8
		public float viewHeight { get; private set; }

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06006296 RID: 25238 RVA: 0x000C1EC1 File Offset: 0x000C00C1
		// (set) Token: 0x06006297 RID: 25239 RVA: 0x000C1EC9 File Offset: 0x000C00C9
		public float gameUnit { get; private set; }

		// Token: 0x06006298 RID: 25240 RVA: 0x000C1ED4 File Offset: 0x000C00D4
		public void InitWorld(float extraScale = 1f)
		{
			this.gameUnit = 64f * extraScale;
			int width = Screen.width;
			int height = Screen.height;
			if (width * 16 < height * 9)
			{
				this.viewHeight = 720f / this.gameUnit;
				this.viewWidth = this.viewHeight * (float)width / (float)height;
				return;
			}
			this.viewWidth = 1280f / this.gameUnit;
			this.viewHeight = this.viewWidth * (float)height / (float)width;
		}

		// Token: 0x0400230C RID: 8972
		public const float BaseGameUnit = 64f;
	}
}
