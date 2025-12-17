using System;
using UnityEngine;

namespace Core
{
	// Token: 0x020013E1 RID: 5089
	public class MonoBehaviourPool : MonoBehaviour
	{
		// Token: 0x170018C3 RID: 6339
		// (get) Token: 0x06009201 RID: 37377 RVA: 0x0015DD67 File Offset: 0x0015BF67
		public Transform Root
		{
			get
			{
				return this._tfRoot;
			}
		}

		// Token: 0x170018C4 RID: 6340
		// (get) Token: 0x06009202 RID: 37378 RVA: 0x0015DD6F File Offset: 0x0015BF6F
		public Transform Prefab
		{
			get
			{
				return this._tfPrefab;
			}
		}

		// Token: 0x06009203 RID: 37379 RVA: 0x0015DD77 File Offset: 0x0015BF77
		private void Awake()
		{
			this._tfPrefab.gameObject.SetActive(false);
		}

		// Token: 0x06009204 RID: 37380 RVA: 0x0015DD8A File Offset: 0x0015BF8A
		public Transform Get()
		{
			return this.EnsurePool().Get();
		}

		// Token: 0x06009205 RID: 37381 RVA: 0x0015DD97 File Offset: 0x0015BF97
		public T Get<T>() where T : Component
		{
			return this.EnsurePool().Get().GetComponent<T>();
		}

		// Token: 0x06009206 RID: 37382 RVA: 0x0015DDA9 File Offset: 0x0015BFA9
		public void Clear()
		{
			this.EnsurePool().ReleaseActiveItems();
		}

		// Token: 0x06009207 RID: 37383 RVA: 0x0015DDB6 File Offset: 0x0015BFB6
		private MonoPool<Transform> EnsurePool()
		{
			if (this._pools == null)
			{
				this._pools = new MonoPool<Transform>(() => UnityEngine.Object.Instantiate<Transform>(this._tfPrefab, this._tfRoot));
			}
			return this._pools;
		}

		// Token: 0x04004712 RID: 18194
		[SerializeField]
		private Transform _tfRoot;

		// Token: 0x04004713 RID: 18195
		[SerializeField]
		private Transform _tfPrefab;

		// Token: 0x04004714 RID: 18196
		private MonoPool<Transform> _pools;
	}
}
