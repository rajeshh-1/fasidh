using System;
using System.Text;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000F2E RID: 3886
	public class LoginData : ResponseData
	{
		// Token: 0x06007CC4 RID: 31940 RVA: 0x00116440 File Offset: 0x00114640
		public bool needRefreshToken()
		{
			DateTime utcNow = DateTime.UtcNow;
			return (this.accessTokenExpiresAt - utcNow).TotalSeconds <= (double)HttpConstants.Current.refreshToken.beforeRefresh;
		}

		// Token: 0x06007CC5 RID: 31941 RVA: 0x0011647C File Offset: 0x0011467C
		public static TokenPayload GetPayload(string accessToken)
		{
			if (!accessToken.IsOk())
			{
				return new TokenPayload();
			}
			string text = accessToken.Split('.', StringSplitOptions.None)[1];
			while (text.Length % 4 != 0)
			{
				text += "=";
			}
			byte[] array = Convert.FromBase64String(text);
			return JsonConvert.DeserializeObject<TokenPayload>(Encoding.UTF8.GetString(array, 0, array.Length));
		}

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x06007CC6 RID: 31942 RVA: 0x001164D6 File Offset: 0x001146D6
		public TokenPayload payload
		{
			get
			{
				return LoginData.GetPayload(this.accessToken);
			}
		}

		// Token: 0x06007CC7 RID: 31943 RVA: 0x001164E4 File Offset: 0x001146E4
		public bool isTokenValid()
		{
			if (this.payload == null)
			{
				return false;
			}
			if (string.IsNullOrEmpty(this.refreshToken))
			{
				return this.payload.exp - DateTime.UtcNow.ToUnixTimeS() > (long)(10 * HttpConstants.Current.refreshToken.beforeRefresh);
			}
			return this.payload.exp - DateTime.UtcNow.ToUnixTimeS() > (long)(2 * HttpConstants.Current.refreshToken.beforeRefresh);
		}

		// Token: 0x04003793 RID: 14227
		public string accessToken;

		// Token: 0x04003794 RID: 14228
		public DateTime accessTokenExpiresAt;

		// Token: 0x04003795 RID: 14229
		public int accessTokenExpiresIn;

		// Token: 0x04003796 RID: 14230
		public string refreshToken;

		// Token: 0x04003797 RID: 14231
		public string userID;
	}
}
