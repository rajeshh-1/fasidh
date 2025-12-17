using System;
using System.Threading.Tasks;

namespace Core
{
	// Token: 0x020013BB RID: 5051
	public interface IDataRepository
	{
		// Token: 0x0600916B RID: 37227
		bool CanGet(Type type, string key);

		// Token: 0x0600916C RID: 37228
		bool CanGetAsync(Type type, string key);

		// Token: 0x0600916D RID: 37229
		Data Get(Type type, string key);

		// Token: 0x0600916E RID: 37230
		Task<Data> GetAsync(Type type, string key);

		// Token: 0x0600916F RID: 37231
		void Init(DataSystem system);
	}
}
