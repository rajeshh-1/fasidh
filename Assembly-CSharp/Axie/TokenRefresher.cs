using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200107B RID: 4219
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class TokenRefresher : UnitySingleton<TokenRefresher>
	{
		// Token: 0x0600820D RID: 33293 RVA: 0x00128F04 File Offset: 0x00127104
		private void Start()
		{
			base.StartCoroutine(this.Schedule());
		}

		// Token: 0x0600820E RID: 33294 RVA: 0x00128F13 File Offset: 0x00127113
		private IEnumerator Schedule()
		{
			WaitForSeconds wait = new WaitForSeconds((float)HttpConstants.Current.refreshToken.interval);
			for (;;)
			{
				yield return wait;
				LoginData loginState = GameServerAPI.LoginState;
				if (loginState.userID.IsOk() && loginState.refreshToken.IsOk())
				{
					DateTime utcNow = DateTime.UtcNow;
					if ((loginState.accessTokenExpiresAt - utcNow).TotalSeconds <= (double)HttpConstants.Current.refreshToken.beforeRefresh)
					{
						this.RefreshToken(null);
					}
				}
			}
			yield break;
		}

		// Token: 0x0600820F RID: 33295 RVA: 0x00128F22 File Offset: 0x00127122
		public void RefreshToken(Action<bool> callback)
		{
			base.StartCoroutine(this.WaitRefreshToken(callback));
		}

		// Token: 0x06008210 RID: 33296 RVA: 0x00128F32 File Offset: 0x00127132
		private IEnumerator WaitRefreshToken(Action<bool> onComplete)
		{
			this.callbacks.Add(onComplete);
			if (this.callbacks.Count > 1)
			{
				yield break;
			}
			float num = this.CheckRateLimit();
			if (num > 0f)
			{
				yield return new WaitForSeconds(num);
			}
			if (!GameServerAPI.LoginState.refreshToken.IsOk() || !GameServerAPI.LoginState.accessToken.IsOk())
			{
				this.Finish(false);
				yield break;
			}
			GameServerAPI.Dispatch(FluxActions.RefreshToken(), delegate(FluxAction action)
			{
				if (action.error != null)
				{
					if ((action.error.errorCode == 401019 || action.error.errorStatus == "ERR_REFRESH_TOKEN_EXPIRED" || action.error.errorCode == 401024 || action.error.errorStatus == "ERR_REFRESH_TOKEN_INVALID") && GameServerAPI.LoginState.userID.IsOk())
					{
						HomeController.Logout(null);
					}
					this.Finish(false);
					return;
				}
				this.Finish(true);
			});
			yield break;
		}

		// Token: 0x06008211 RID: 33297 RVA: 0x00128F48 File Offset: 0x00127148
		private void Finish(bool success)
		{
			this.callbacks.ForEach(delegate(Action<bool> x)
			{
				if (x != null)
				{
					x(success);
				}
			});
			this.callbacks.Clear();
		}

		// Token: 0x17001698 RID: 5784
		// (get) Token: 0x06008212 RID: 33298 RVA: 0x00128F85 File Offset: 0x00127185
		private static Dictionary<int, int> rateLimits
		{
			get
			{
				return HttpConstants.Current.refreshToken.rateLimits;
			}
		}

		// Token: 0x06008213 RID: 33299 RVA: 0x00128F98 File Offset: 0x00127198
		private float CheckRateLimit()
		{
			if (TokenRefresher.rateLimits.Count <= 0)
			{
				return -1f;
			}
			if (this.requestedTimes.Count == 0)
			{
				this.requestedTimes.Add(Time.realtimeSinceStartup);
				return -1f;
			}
			List<int> source = TokenRefresher.rateLimits.Keys.Reverse<int>().ToList<int>();
			for (int i = 0; i < this.requestedTimes.Count; i++)
			{
				int nextTimes = i + 2;
				int num = source.FirstOrDefault((int x) => x == nextTimes);
				if (num != 0)
				{
					float num2 = Time.realtimeSinceStartup - this.requestedTimes[i];
					if ((float)TokenRefresher.rateLimits[num] > num2)
					{
						Debug.LogError(string.Format("Rate limited: {0} times in {1:F}s", nextTimes, num2));
						return (float)TokenRefresher.rateLimits[num] - num2;
					}
				}
			}
			this.requestedTimes.Insert(0, Time.realtimeSinceStartup);
			if (this.requestedTimes.Count > TokenRefresher.rateLimits.Keys.Max() + 2)
			{
				this.requestedTimes.RemoveAt(this.requestedTimes.Count - 1);
			}
			return -1f;
		}

		// Token: 0x04003B9A RID: 15258
		private readonly HashSet<Action<bool>> callbacks = new HashSet<Action<bool>>();

		// Token: 0x04003B9B RID: 15259
		private readonly List<float> requestedTimes = new List<float>();
	}
}
