using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Axie
{
	// Token: 0x02000FCC RID: 4044
	public static class LoginCaptcha
	{
		// Token: 0x06007F0D RID: 32525 RVA: 0x0011D20C File Offset: 0x0011B40C
		public static Task<string> CheckCaptcha()
		{
			LoginCaptcha.<CheckCaptcha>d__0 <CheckCaptcha>d__;
			<CheckCaptcha>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
			<CheckCaptcha>d__.<>1__state = -1;
			<CheckCaptcha>d__.<>t__builder.Start<LoginCaptcha.<CheckCaptcha>d__0>(ref <CheckCaptcha>d__);
			return <CheckCaptcha>d__.<>t__builder.Task;
		}

		// Token: 0x06007F0E RID: 32526 RVA: 0x0011D248 File Offset: 0x0011B448
		private static Task<LoginCaptcha.CaptchaInfo> GetCaptchaInfo()
		{
			LoginCaptcha.<GetCaptchaInfo>d__1 <GetCaptchaInfo>d__;
			<GetCaptchaInfo>d__.<>t__builder = AsyncTaskMethodBuilder<LoginCaptcha.CaptchaInfo>.Create();
			<GetCaptchaInfo>d__.<>1__state = -1;
			<GetCaptchaInfo>d__.<>t__builder.Start<LoginCaptcha.<GetCaptchaInfo>d__1>(ref <GetCaptchaInfo>d__);
			return <GetCaptchaInfo>d__.<>t__builder.Task;
		}

		// Token: 0x06007F0F RID: 32527 RVA: 0x0011D284 File Offset: 0x0011B484
		private static Task<int> ShowCaptcha(LoginCaptcha.CaptchaInfo info)
		{
			LoginCaptcha.<ShowCaptcha>d__2 <ShowCaptcha>d__;
			<ShowCaptcha>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<ShowCaptcha>d__.info = info;
			<ShowCaptcha>d__.<>1__state = -1;
			<ShowCaptcha>d__.<>t__builder.Start<LoginCaptcha.<ShowCaptcha>d__2>(ref <ShowCaptcha>d__);
			return <ShowCaptcha>d__.<>t__builder.Task;
		}

		// Token: 0x06007F10 RID: 32528 RVA: 0x0011D2C8 File Offset: 0x0011B4C8
		private static Task<LoginCaptcha.CaptchaResult> SubmitCaptcha(LoginCaptcha.CaptchaInfo info, int angle)
		{
			LoginCaptcha.<SubmitCaptcha>d__3 <SubmitCaptcha>d__;
			<SubmitCaptcha>d__.<>t__builder = AsyncTaskMethodBuilder<LoginCaptcha.CaptchaResult>.Create();
			<SubmitCaptcha>d__.info = info;
			<SubmitCaptcha>d__.angle = angle;
			<SubmitCaptcha>d__.<>1__state = -1;
			<SubmitCaptcha>d__.<>t__builder.Start<LoginCaptcha.<SubmitCaptcha>d__3>(ref <SubmitCaptcha>d__);
			return <SubmitCaptcha>d__.<>t__builder.Task;
		}

		// Token: 0x06007F11 RID: 32529 RVA: 0x0011D314 File Offset: 0x0011B514
		public static FluxAction FluxActionCheckCaptcha()
		{
			Env.LoginCaptcha loginCaptcha = HttpConstants.Current.loginCaptcha;
			string url = loginCaptcha.host + "/captcha-srv/check";
			var data = new
			{
				app_key = loginCaptcha.appKey,
				context = "login"
			};
			return new FluxAction(134)
			{
				url = url,
				method = HttpMethod.Post,
				data = data
			};
		}

		// Token: 0x06007F12 RID: 32530 RVA: 0x0011D36C File Offset: 0x0011B56C
		public static FluxAction FluxActionSubmitCaptcha(string captchaId, int result)
		{
			Env.LoginCaptcha loginCaptcha = HttpConstants.Current.loginCaptcha;
			string url = loginCaptcha.host + "/captcha-srv/submit";
			var data = new
			{
				app_key = loginCaptcha.appKey,
				id = captchaId,
				result = result
			};
			return new FluxAction(135)
			{
				url = url,
				method = HttpMethod.Post,
				data = data
			};
		}

		// Token: 0x06007F13 RID: 32531 RVA: 0x0011D3C0 File Offset: 0x0011B5C0
		public static Task WaitUntil(Func<bool> condition, int frequency = 16)
		{
			LoginCaptcha.<WaitUntil>d__6 <WaitUntil>d__;
			<WaitUntil>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<WaitUntil>d__.condition = condition;
			<WaitUntil>d__.frequency = frequency;
			<WaitUntil>d__.<>1__state = -1;
			<WaitUntil>d__.<>t__builder.Start<LoginCaptcha.<WaitUntil>d__6>(ref <WaitUntil>d__);
			return <WaitUntil>d__.<>t__builder.Task;
		}

		// Token: 0x02000FCD RID: 4045
		private class CaptchaInfo
		{
			// Token: 0x1700166F RID: 5743
			// (get) Token: 0x06007F14 RID: 32532 RVA: 0x0011D40B File Offset: 0x0011B60B
			public bool IsValid
			{
				get
				{
					return string.IsNullOrEmpty(this.error) && !string.IsNullOrEmpty(this.image);
				}
			}

			// Token: 0x04003924 RID: 14628
			public string id;

			// Token: 0x04003925 RID: 14629
			public string image;

			// Token: 0x04003926 RID: 14630
			public string error;
		}

		// Token: 0x02000FCE RID: 4046
		public class CaptchaResult
		{
			// Token: 0x04003927 RID: 14631
			public string token;

			// Token: 0x04003928 RID: 14632
			public string error;

			// Token: 0x04003929 RID: 14633
			public Dictionary<string, string> result;
		}
	}
}
