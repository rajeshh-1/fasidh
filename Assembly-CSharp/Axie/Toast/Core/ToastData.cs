using System;
using UnityEngine;

namespace Axie.Toast.Core
{
	// Token: 0x020012B8 RID: 4792
	public abstract class ToastData : IToastData
	{
		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x06008C68 RID: 35944 RVA: 0x0014C6C7 File Offset: 0x0014A8C7
		public string SessionId { get; }

		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x06008C69 RID: 35945 RVA: 0x0014C6CF File Offset: 0x0014A8CF
		// (set) Token: 0x06008C6A RID: 35946 RVA: 0x0014C6D7 File Offset: 0x0014A8D7
		public float Duration { get; protected set; } = 1f;

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x06008C6B RID: 35947 RVA: 0x0014C6E0 File Offset: 0x0014A8E0
		// (set) Token: 0x06008C6C RID: 35948 RVA: 0x0014C6E8 File Offset: 0x0014A8E8
		public float ExpiredTime { get; set; }

		// Token: 0x1700180F RID: 6159
		// (get) Token: 0x06008C6D RID: 35949 RVA: 0x0014C6F1 File Offset: 0x0014A8F1
		// (set) Token: 0x06008C6E RID: 35950 RVA: 0x0014C6F9 File Offset: 0x0014A8F9
		public Type ContainerType { get; set; }

		// Token: 0x06008C6F RID: 35951 RVA: 0x0014C704 File Offset: 0x0014A904
		protected ToastData()
		{
			this.SessionId = ((char)UnityEngine.Random.Range(65, 91)).ToString() + ((char)UnityEngine.Random.Range(65, 91)).ToString();
		}
	}
}
