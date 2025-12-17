using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Axie
{
	// Token: 0x0200119D RID: 4509
	public class PubNubMessage
	{
		// Token: 0x04003F8C RID: 16268
		public string type;

		// Token: 0x04003F8D RID: 16269
		public JObject payload;

		// Token: 0x0200119E RID: 4510
		public class PushData
		{
			// Token: 0x04003F8E RID: 16270
			public string context;

			// Token: 0x04003F8F RID: 16271
			public string showType;

			// Token: 0x04003F90 RID: 16272
			public UserDataChanges userData;

			// Token: 0x04003F91 RID: 16273
			public JObject data;

			// Token: 0x04003F92 RID: 16274
			public JObject payload;

			// Token: 0x0200119F RID: 4511
			public static class ShowType
			{
				// Token: 0x04003F93 RID: 16275
				public const string Nothing = "nothing";

				// Token: 0x04003F94 RID: 16276
				public const string Toast = "Toast";

				// Token: 0x04003F95 RID: 16277
				public const string Popup = "Popup";
			}
		}

		// Token: 0x020011A0 RID: 4512
		public class PullData
		{
			// Token: 0x04003F96 RID: 16278
			public List<string> types = new List<string>();
		}

		// Token: 0x020011A1 RID: 4513
		public class XPData
		{
			// Token: 0x1700174A RID: 5962
			// (get) Token: 0x060086D7 RID: 34519 RVA: 0x00139801 File Offset: 0x00137A01
			[JsonIgnore]
			public bool isMax
			{
				get
				{
					return this.status.Contains("Over") || this.status.Contains("Max");
				}
			}

			// Token: 0x04003F97 RID: 16279
			public int axieID;

			// Token: 0x04003F98 RID: 16280
			public int level;

			// Token: 0x04003F99 RID: 16281
			public int nextLevel;

			// Token: 0x04003F9A RID: 16282
			public long timestamp;

			// Token: 0x04003F9B RID: 16283
			public int requestedXP;

			// Token: 0x04003F9C RID: 16284
			public int gainedXP;

			// Token: 0x04003F9D RID: 16285
			public string status;

			// Token: 0x04003F9E RID: 16286
			public PubNubMessage.XPData.Metadata metadata = new PubNubMessage.XPData.Metadata();

			// Token: 0x020011A2 RID: 4514
			public class Metadata
			{
				// Token: 0x04003F9F RID: 16287
				public string battleID;

				// Token: 0x04003FA0 RID: 16288
				public string potionID;

				// Token: 0x04003FA1 RID: 16289
				public int quantity;
			}
		}

		// Token: 0x020011A3 RID: 4515
		public class AxieTransferred
		{
			// Token: 0x04003FA2 RID: 16290
			public long axie_id;

			// Token: 0x04003FA3 RID: 16291
			public string owner_address;
		}

		// Token: 0x020011A4 RID: 4516
		public class AxieDelegation
		{
			// Token: 0x04003FA4 RID: 16292
			public string type = "";

			// Token: 0x04003FA5 RID: 16293
			public long axieID;

			// Token: 0x04003FA6 RID: 16294
			public string delegator = "";

			// Token: 0x04003FA7 RID: 16295
			public string delegatee = "";

			// Token: 0x04003FA8 RID: 16296
			public const string TYPE_REVOKED = "revoked";

			// Token: 0x04003FA9 RID: 16297
			public const string TYPE_DELEGATED = "delegated";

			// Token: 0x04003FAA RID: 16298
			public const string TYPE_EXPIRED = "expired";
		}

		// Token: 0x020011A5 RID: 4517
		public class AxieEvolution
		{
			// Token: 0x04003FAB RID: 16299
			public string type;

			// Token: 0x04003FAC RID: 16300
			public long axieID;

			// Token: 0x04003FAD RID: 16301
			public const string TYPE_DEVOLVED = "axie_devolved";

			// Token: 0x04003FAE RID: 16302
			public const string TYPE_EVOLVED = "axie_evolved";
		}

		// Token: 0x020011A6 RID: 4518
		public class ChangeNameData
		{
			// Token: 0x04003FAF RID: 16303
			public string name;
		}

		// Token: 0x020011A7 RID: 4519
		public class BlessingData
		{
			// Token: 0x04003FB0 RID: 16304
			public string blessingID;

			// Token: 0x04003FB1 RID: 16305
			public int stack;
		}
	}
}
