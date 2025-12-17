using System;
using Newtonsoft.Json.Converters;

namespace Axie
{
	// Token: 0x02001172 RID: 4466
	public class DateTimeConverterYYYYMMDD : IsoDateTimeConverter
	{
		// Token: 0x0600861B RID: 34331 RVA: 0x001368D1 File Offset: 0x00134AD1
		public DateTimeConverterYYYYMMDD()
		{
			base.DateTimeFormat = "yyyy-MM-dd";
		}
	}
}
