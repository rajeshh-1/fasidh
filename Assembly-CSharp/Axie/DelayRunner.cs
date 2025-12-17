using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x0200071A RID: 1818
	public static class DelayRunner
	{
		// Token: 0x060057DC RID: 22492 RVA: 0x000990F3 File Offset: 0x000972F3
		public static void Clear()
		{
			DelayRunner.nextFrameInvokes.Clear();
		}

		// Token: 0x060057DD RID: 22493 RVA: 0x000990FF File Offset: 0x000972FF
		public static void RunNextFrame(Action action)
		{
			DelayRunner.nextFrameInvokes.Enqueue(action);
		}

		// Token: 0x060057DE RID: 22494 RVA: 0x0009910C File Offset: 0x0009730C
		public static void Update()
		{
			while (DelayRunner.nextFrameInvokes.Count > 0)
			{
				DelayRunner.nextFrameInvokes.Dequeue()();
			}
		}

		// Token: 0x0400199F RID: 6559
		private static readonly Queue<Action> nextFrameInvokes = new Queue<Action>();
	}
}
