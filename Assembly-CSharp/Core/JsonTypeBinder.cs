using System;
using Newtonsoft.Json.Serialization;

namespace Core
{
	// Token: 0x020013AF RID: 5039
	public class JsonTypeBinder : ISerializationBinder
	{
		// Token: 0x06009128 RID: 37160 RVA: 0x0015BBC8 File Offset: 0x00159DC8
		public void BindToName(Type serializedType, out string assemblyName, out string typeName)
		{
			typeName = serializedType.FullName;
			assemblyName = null;
		}

		// Token: 0x06009129 RID: 37161 RVA: 0x0015BBD5 File Offset: 0x00159DD5
		public Type BindToType(string assemblyName, string typeName)
		{
			return Type.GetType(typeName);
		}
	}
}
