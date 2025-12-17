using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Core
{
	// Token: 0x020013DD RID: 5085
	public class ComponentLinker : MonoBehaviour
	{
		// Token: 0x060091F5 RID: 37365 RVA: 0x0015DCD8 File Offset: 0x0015BED8
		public T Get<T>(string id) where T : Component
		{
			ComponentLinker.ComponentRef componentRef = this._componentRefs.Find((ComponentLinker.ComponentRef compRef) => compRef.Id == id);
			return ((componentRef != null) ? componentRef.Component : null) as T;
		}

		// Token: 0x060091F6 RID: 37366 RVA: 0x0015DD1F File Offset: 0x0015BF1F
		public T UnsafeGet<T>(int index) where T : Component
		{
			return (T)((object)this._componentRefs[index].Component);
		}

		// Token: 0x170018C0 RID: 6336
		// (get) Token: 0x060091F7 RID: 37367 RVA: 0x0015DD37 File Offset: 0x0015BF37
		public ReadOnlyCollection<ComponentLinker.ComponentRef> ComponentRefs
		{
			get
			{
				return this._componentRefs.AsReadOnly();
			}
		}

		// Token: 0x0400470E RID: 18190
		[SerializeField]
		private List<ComponentLinker.ComponentRef> _componentRefs;

		// Token: 0x020013DE RID: 5086
		[Serializable]
		public class ComponentRef
		{
			// Token: 0x170018C1 RID: 6337
			// (get) Token: 0x060091F9 RID: 37369 RVA: 0x0015DD44 File Offset: 0x0015BF44
			public string Id
			{
				get
				{
					return this._id;
				}
			}

			// Token: 0x170018C2 RID: 6338
			// (get) Token: 0x060091FA RID: 37370 RVA: 0x0015DD4C File Offset: 0x0015BF4C
			public Component Component
			{
				get
				{
					return this._component;
				}
			}

			// Token: 0x0400470F RID: 18191
			[SerializeField]
			private string _id;

			// Token: 0x04004710 RID: 18192
			[SerializeField]
			private Component _component;
		}
	}
}
