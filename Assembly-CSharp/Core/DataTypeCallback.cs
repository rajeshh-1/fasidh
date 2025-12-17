using System;
using System.Collections.Generic;

namespace Core
{
	// Token: 0x020013AE RID: 5038
	public class DataTypeCallback
	{
		// Token: 0x06009122 RID: 37154 RVA: 0x0015BAFF File Offset: 0x00159CFF
		public void Emit(Data data)
		{
			if (data == null)
			{
				return;
			}
			IDataCallback dataCallback = this.Get(data.GetType());
			if (dataCallback != null)
			{
				dataCallback.Emit(data);
			}
			IDataCallback dataCallback2 = this.Get(typeof(Data));
			if (dataCallback2 == null)
			{
				return;
			}
			dataCallback2.Emit(data);
		}

		// Token: 0x06009123 RID: 37155 RVA: 0x0015BB38 File Offset: 0x00159D38
		public void Connect<T>(Action<T> action) where T : Data
		{
			this.Ensure<T>().Connect(action);
		}

		// Token: 0x06009124 RID: 37156 RVA: 0x0015BB46 File Offset: 0x00159D46
		public void Disconnect<T>(Action<T> action) where T : Data
		{
			this.Ensure<T>().Disconnect(action);
		}

		// Token: 0x06009125 RID: 37157 RVA: 0x0015BB54 File Offset: 0x00159D54
		private DataCallback<T> Ensure<T>() where T : Data
		{
			Type typeFromHandle = typeof(T);
			IDataCallback dataCallback;
			if (!this._callbacks.TryGetValue(typeFromHandle, out dataCallback))
			{
				dataCallback = (this._callbacks[typeFromHandle] = new DataCallback<T>());
			}
			return (DataCallback<T>)dataCallback;
		}

		// Token: 0x06009126 RID: 37158 RVA: 0x0015BB98 File Offset: 0x00159D98
		private IDataCallback Get(Type type)
		{
			IDataCallback result;
			this._callbacks.TryGetValue(type, out result);
			return result;
		}

		// Token: 0x0400469F RID: 18079
		private Dictionary<Type, IDataCallback> _callbacks = new Dictionary<Type, IDataCallback>();
	}
}
