using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;

namespace Axie
{
	// Token: 0x0200111F RID: 4383
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{

	})]
	public class StageManager : UnitySingleton<StageManager>
	{
		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x060084AE RID: 33966 RVA: 0x00132104 File Offset: 0x00130304
		public GameStage stage
		{
			get
			{
				return this.stageQueue.LastOrDefault<GameStage>();
			}
		}

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x060084AF RID: 33967 RVA: 0x00132111 File Offset: 0x00130311
		public GameStage lastStage
		{
			get
			{
				if (this.stageQueue.Count < 2)
				{
					return null;
				}
				return this.stageQueue[this.stageQueue.Count - 2];
			}
		}

		// Token: 0x060084B0 RID: 33968 RVA: 0x0013213B File Offset: 0x0013033B
		protected override void InitManager()
		{
			this.PushStage(new HomeStage());
		}

		// Token: 0x060084B1 RID: 33969 RVA: 0x00132148 File Offset: 0x00130348
		public bool HasLastStage()
		{
			bool flag = StageManager.currentUserId == GameServerAPI.LoginState.userID;
			bool flag2 = this.lastStage != null;
			return flag && flag2;
		}

		// Token: 0x060084B2 RID: 33970 RVA: 0x00132175 File Offset: 0x00130375
		public void PushStage(GameStage stage1)
		{
			this.UpdateCurrentUserId();
			this.stageQueue.Add(stage1);
			while (this.stageQueue.Count > 3)
			{
				this.stageQueue.RemoveAt(0);
			}
		}

		// Token: 0x060084B3 RID: 33971 RVA: 0x001321A5 File Offset: 0x001303A5
		public T GetLastStageAs<T>() where T : GameStage
		{
			return this.lastStage as T;
		}

		// Token: 0x060084B4 RID: 33972 RVA: 0x001321B7 File Offset: 0x001303B7
		public T GetStageAs<T>() where T : GameStage
		{
			return this.stage as T;
		}

		// Token: 0x060084B5 RID: 33973 RVA: 0x001321C9 File Offset: 0x001303C9
		public void ClearAllStage()
		{
			this.UpdateCurrentUserId();
			this.stageQueue.Clear();
		}

		// Token: 0x060084B6 RID: 33974 RVA: 0x001321DC File Offset: 0x001303DC
		private void UpdateCurrentUserId()
		{
			StageManager.currentUserId = GameServerAPI.LoginState.userID;
		}

		// Token: 0x04003E28 RID: 15912
		private readonly List<GameStage> stageQueue = new List<GameStage>();

		// Token: 0x04003E29 RID: 15913
		private static string currentUserId;
	}
}
