using System;
using System.Collections.Generic;
using System.Linq;

namespace Core
{
	// Token: 0x02001393 RID: 5011
	public class APIService
	{
		// Token: 0x060090C5 RID: 37061 RVA: 0x0015B20E File Offset: 0x0015940E
		public APIService(string domain)
		{
			this._domain = domain.Trim('/');
		}

		// Token: 0x060090C6 RID: 37062 RVA: 0x0015B22F File Offset: 0x0015942F
		public void AddMiddleware(IAPIMiddleware middleWare)
		{
			this._middlewares.Add(middleWare);
		}

		// Token: 0x060090C7 RID: 37063 RVA: 0x0015B23D File Offset: 0x0015943D
		public T GetMiddleWare<T>() where T : IAPIMiddleware
		{
			return (T)((object)this._middlewares.FirstOrDefault((IAPIMiddleware m) => m.GetType() == typeof(T)));
		}

		// Token: 0x060090C8 RID: 37064 RVA: 0x0015B26E File Offset: 0x0015946E
		public APIRequest Get(string tag, string relativePath)
		{
			return this.CreateRequest(tag, relativePath).SetMethod(RequestMethod.Get);
		}

		// Token: 0x060090C9 RID: 37065 RVA: 0x0015B27E File Offset: 0x0015947E
		public APIRequest Post(string tag, string relativePath)
		{
			return this.CreateRequest(tag, relativePath).SetMethod(RequestMethod.Post);
		}

		// Token: 0x060090CA RID: 37066 RVA: 0x0015B28E File Offset: 0x0015948E
		public APIRequest Head(string tag, string relativePath)
		{
			return this.CreateRequest(tag, relativePath).SetMethod(RequestMethod.Head);
		}

		// Token: 0x060090CB RID: 37067 RVA: 0x0015B29E File Offset: 0x0015949E
		public APIRequest Put(string tag, string relativePath)
		{
			return this.CreateRequest(tag, relativePath).SetMethod(RequestMethod.Put);
		}

		// Token: 0x060090CC RID: 37068 RVA: 0x0015B2AE File Offset: 0x001594AE
		public APIRequest Patch(string tag, string relativePath)
		{
			return this.CreateRequest(tag, relativePath).SetMethod(RequestMethod.Patch);
		}

		// Token: 0x060090CD RID: 37069 RVA: 0x0015B2BE File Offset: 0x001594BE
		private APIRequest CreateRequest(string tag, string relativePath)
		{
			return this.CreateRawRequest(tag, this._domain + "/" + relativePath.Trim('/'));
		}

		// Token: 0x060090CE RID: 37070 RVA: 0x0015B2E0 File Offset: 0x001594E0
		public APIRequest CreateRawRequest(string tag, string url)
		{
			return new APIRequest(url)
			{
				Tag = tag,
				OnPreBuild = new Action<APIRequest>(this.OnRequestPreBuild),
				onPreSend = new Action<APIRequest>(this.OnRequestPreSend),
				onPostSend = new Action<APIRequest>(this.OnRequestPostSend),
				onCompleted = new Action<APIRequest>(this.OnRequestCompleted)
			};
		}

		// Token: 0x060090CF RID: 37071 RVA: 0x0015B344 File Offset: 0x00159544
		private void OnRequestPreBuild(APIRequest request)
		{
			this._middlewares.ForEach(delegate(IAPIMiddleware middleware)
			{
				middleware.OnRequestPreBuild(request);
			});
		}

		// Token: 0x060090D0 RID: 37072 RVA: 0x0015B378 File Offset: 0x00159578
		private void OnRequestPreSend(APIRequest request)
		{
			this._middlewares.ForEach(delegate(IAPIMiddleware middleware)
			{
				middleware.OnRequestPreSend(request);
			});
		}

		// Token: 0x060090D1 RID: 37073 RVA: 0x0015B3AC File Offset: 0x001595AC
		private void OnRequestPostSend(APIRequest request)
		{
			this._middlewares.ForEach(delegate(IAPIMiddleware middleware)
			{
				middleware.OnRequestPostSend(request);
			});
		}

		// Token: 0x060090D2 RID: 37074 RVA: 0x0015B3E0 File Offset: 0x001595E0
		private void OnRequestCompleted(APIRequest request)
		{
			this._middlewares.ForEach(delegate(IAPIMiddleware middleware)
			{
				middleware.OnRequestCompleted(request);
			});
		}

		// Token: 0x04004689 RID: 18057
		private string _domain;

		// Token: 0x0400468A RID: 18058
		private List<IAPIMiddleware> _middlewares = new List<IAPIMiddleware>();
	}
}
