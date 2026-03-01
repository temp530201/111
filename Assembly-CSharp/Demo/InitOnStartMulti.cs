using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Demo
{
	// Token: 0x0200026B RID: 619
	[RequireComponent(typeof(LoopScrollRectMulti))]
	[DisallowMultipleComponent]
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class InitOnStartMulti : MonoBehaviour, tl, tk
	{
		// Token: 0x060033C1 RID: 13249 RVA: 0x0018FE78 File Offset: 0x0018E078
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		protected virtual void Awake()
		{
			this.m_LoopScrollRect.prefabSource = this;
			this.m_LoopScrollRect.dataSource = this;
			this.m_LoopScrollRect.totalCount = this.m_LoopListBank.fgk();
			this.m_LoopScrollRect.ivd(0, 0f);
		}

		// Token: 0x060033C2 RID: 13250 RVA: 0x0018FEC4 File Offset: 0x0018E0C4
		public virtual ScrollIndexCallbackBase ocf(int a)
		{
			foreach (ScrollIndexCallbackBase scrollIndexCallbackBase in this.m_LoopScrollRect.ohe.GetComponentsInChildren<ScrollIndexCallbackBase>())
			{
				if (scrollIndexCallbackBase.fhk() == a)
				{
					return scrollIndexCallbackBase;
				}
			}
			return null;
		}

		// Token: 0x060033C3 RID: 13251 RVA: 0x0018FF00 File Offset: 0x0018E100
		public virtual GameObject evc(int a)
		{
			InitOnStartMulti.@in @in = new InitOnStartMulti.@in();
			@in.lme = this;
			@in.lmg = a;
			@in.lmf = null;
			Transform transform;
			if (!this.m_IsUseMultiPrefabs)
			{
				if (this.lmh.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<Transform>(this.m_Item.transform);
				}
				else
				{
					transform = this.lmh.Pop();
				}
				@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
				if (null != @in.lmf)
				{
					@in.lmf.fhn(this.m_Item.name);
					if (this.m_LoopScrollRect.ohf)
					{
						float x = this.m_LoopListBank.fgt(@in.lmg).x;
						@in.lmf.fhr(x);
					}
					if (this.m_LoopScrollRect.ohg)
					{
						float y = this.m_LoopListBank.fgt(@in.lmg).y;
						@in.lmf.fhs(y);
					}
				}
			}
			else
			{
				int num = this.m_LoopListBank.fgs(@in.lmg);
				if (this.m_ItemList.Count <= num)
				{
					Debug.LogWarningFormat(a.xcn(), new object[] { num });
					return null;
				}
				GameObject gameObject = this.m_ItemList[num];
				Stack<Transform> stack = null;
				if (!this.lmi.TryGetValue(gameObject.name, out stack))
				{
					stack = new Stack<Transform>();
					this.lmi.Add(gameObject.name, stack);
				}
				if (stack.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<GameObject>(gameObject).GetComponent<Transform>();
					@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
					if (null != @in.lmf)
					{
						@in.lmf.fhn(gameObject.name);
					}
				}
				else
				{
					transform = stack.Pop();
					transform.gameObject.SetActive(true);
				}
			}
			@in.lmf = transform.gameObject.GetComponent<ScrollIndexCallbackBase>();
			if (null != @in.lmf)
			{
				@in.lmf.fhm(this.m_LoopListBank.fgl(@in.lmg).lmk);
				@in.lmf.oah.RemoveAllListeners();
				@in.lmf.oah.AddListener(new UnityAction(@in.fgu));
			}
			return transform.gameObject;
		}

		// Token: 0x060033C4 RID: 13252 RVA: 0x00190148 File Offset: 0x0018E348
		private void ouc(ScrollIndexCallbackBase a, int b, object c, string d)
		{
			this.m_ClickUniqueID = d;
			this.m_ClickObject = c;
			ScrollIndexCallbackBase[] componentsInChildren = this.m_LoopScrollRect.ohe.GetComponentsInChildren<ScrollIndexCallbackBase>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].fht(d, this.m_ClickObject);
			}
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x00190194 File Offset: 0x0018E394
		public virtual void evd(Transform a)
		{
			a.SendMessage(a.vzj(), SendMessageOptions.DontRequireReceiver);
			a.gameObject.SetActive(false);
			a.SetParent(base.transform, false);
			if (!this.m_IsUseMultiPrefabs)
			{
				this.lmh.Push(a);
				return;
			}
			ScrollIndexCallbackBase component = a.GetComponent<ScrollIndexCallbackBase>();
			if (null == component)
			{
				global::UnityEngine.Object.DestroyImmediate(a.gameObject);
				return;
			}
			Stack<Transform> stack = null;
			if (this.lmi.TryGetValue(component.fho(), out stack))
			{
				stack.Push(a);
				return;
			}
			stack = new Stack<Transform>();
			stack.Push(a);
			this.lmi.Add(component.fho(), stack);
		}

		// Token: 0x060033C6 RID: 13254 RVA: 0x000049F8 File Offset: 0x00002BF8
		protected virtual void edh()
		{
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x00190238 File Offset: 0x0018E438
		private void fgw(ScrollIndexCallbackBase a, int b, object c, string d)
		{
			this.m_ClickUniqueID = d;
			this.m_ClickObject = c;
			ScrollIndexCallbackBase[] componentsInChildren = this.m_LoopScrollRect.ohe.GetComponentsInChildren<ScrollIndexCallbackBase>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].fht(d, this.m_ClickObject);
			}
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x000049F8 File Offset: 0x00002BF8
		protected virtual void ftv()
		{
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x00190284 File Offset: 0x0018E484
		public virtual GameObject eym(int a)
		{
			InitOnStartMulti.@in @in = new InitOnStartMulti.@in();
			@in.lme = this;
			@in.lmg = a;
			@in.lmf = null;
			Transform transform;
			if (!this.m_IsUseMultiPrefabs)
			{
				if (this.lmh.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<Transform>(this.m_Item.transform);
				}
				else
				{
					transform = this.lmh.Pop();
				}
				@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
				if (null != @in.lmf)
				{
					@in.lmf.fhn(this.m_Item.name);
					if (this.m_LoopScrollRect.ohf)
					{
						float x = this.m_LoopListBank.fgt(@in.lmg).x;
						@in.lmf.fhr(x);
					}
					if (this.m_LoopScrollRect.ohg)
					{
						float y = this.m_LoopListBank.fgt(@in.lmg).y;
						@in.lmf.fhs(y);
					}
				}
			}
			else
			{
				int num = this.m_LoopListBank.fgs(@in.lmg);
				if (this.m_ItemList.Count <= num)
				{
					Debug.LogWarningFormat(a.xco(), new object[] { num });
					return null;
				}
				GameObject gameObject = this.m_ItemList[num];
				Stack<Transform> stack = null;
				if (!this.lmi.TryGetValue(gameObject.name, out stack))
				{
					stack = new Stack<Transform>();
					this.lmi.Add(gameObject.name, stack);
				}
				if (stack.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<GameObject>(gameObject).GetComponent<Transform>();
					@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
					if (null != @in.lmf)
					{
						@in.lmf.fhn(gameObject.name);
					}
				}
				else
				{
					transform = stack.Pop();
					transform.gameObject.SetActive(true);
				}
			}
			@in.lmf = transform.gameObject.GetComponent<ScrollIndexCallbackBase>();
			if (null != @in.lmf)
			{
				@in.lmf.fhm(this.m_LoopListBank.fgl(@in.lmg).lmk);
				@in.lmf.oah.RemoveAllListeners();
				@in.lmf.oah.AddListener(new UnityAction(@in.fgu));
			}
			return transform.gameObject;
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x000049F8 File Offset: 0x00002BF8
		protected virtual void ltc()
		{
		}

		// Token: 0x060033CC RID: 13260 RVA: 0x001904FF File Offset: 0x0018E6FF
		public virtual void fgv(Transform a, int b)
		{
			ScrollIndexCallbackBase component = a.GetComponent<ScrollIndexCallbackBase>();
			if (component == null)
			{
				return;
			}
			component.ScrollCellIndex(b, this.m_LoopListBank.fgl(b).lmj, this.m_ClickUniqueID, this.m_ClickObject);
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x00190530 File Offset: 0x0018E730
		public virtual GameObject bkr(int a)
		{
			InitOnStartMulti.@in @in = new InitOnStartMulti.@in();
			@in.lme = this;
			@in.lmg = a;
			@in.lmf = null;
			Transform transform;
			if (!this.m_IsUseMultiPrefabs)
			{
				if (this.lmh.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<Transform>(this.m_Item.transform);
				}
				else
				{
					transform = this.lmh.Pop();
				}
				@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
				if (null != @in.lmf)
				{
					@in.lmf.fhn(this.m_Item.name);
					if (this.m_LoopScrollRect.ohf)
					{
						float x = this.m_LoopListBank.fgt(@in.lmg).x;
						@in.lmf.fhr(x);
					}
					if (this.m_LoopScrollRect.ohg)
					{
						float y = this.m_LoopListBank.fgt(@in.lmg).y;
						@in.lmf.fhs(y);
					}
				}
			}
			else
			{
				int num = this.m_LoopListBank.fgs(@in.lmg);
				if (this.m_ItemList.Count <= num)
				{
					Debug.LogWarningFormat(a.xcp(), new object[] { num });
					return null;
				}
				GameObject gameObject = this.m_ItemList[num];
				Stack<Transform> stack = null;
				if (!this.lmi.TryGetValue(gameObject.name, out stack))
				{
					stack = new Stack<Transform>();
					this.lmi.Add(gameObject.name, stack);
				}
				if (stack.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<GameObject>(gameObject).GetComponent<Transform>();
					@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
					if (null != @in.lmf)
					{
						@in.lmf.fhn(gameObject.name);
					}
				}
				else
				{
					transform = stack.Pop();
					transform.gameObject.SetActive(true);
				}
			}
			@in.lmf = transform.gameObject.GetComponent<ScrollIndexCallbackBase>();
			if (null != @in.lmf)
			{
				@in.lmf.fhm(this.m_LoopListBank.fgl(@in.lmg).lmk);
				@in.lmf.oah.RemoveAllListeners();
				@in.lmf.oah.AddListener(new UnityAction(@in.fgu));
			}
			return transform.gameObject;
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x00190778 File Offset: 0x0018E978
		public virtual GameObject jfz(int a)
		{
			InitOnStartMulti.@in @in = new InitOnStartMulti.@in();
			@in.lme = this;
			@in.lmg = a;
			@in.lmf = null;
			Transform transform;
			if (!this.m_IsUseMultiPrefabs)
			{
				if (this.lmh.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<Transform>(this.m_Item.transform);
				}
				else
				{
					transform = this.lmh.Pop();
				}
				@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
				if (null != @in.lmf)
				{
					@in.lmf.fhn(this.m_Item.name);
					if (this.m_LoopScrollRect.ohf)
					{
						float x = this.m_LoopListBank.fgt(@in.lmg).x;
						@in.lmf.fhr(x);
					}
					if (this.m_LoopScrollRect.ohg)
					{
						float y = this.m_LoopListBank.fgt(@in.lmg).y;
						@in.lmf.fhs(y);
					}
				}
			}
			else
			{
				int num = this.m_LoopListBank.fgs(@in.lmg);
				if (this.m_ItemList.Count <= num)
				{
					Debug.LogWarningFormat(a.xcq(), new object[] { num });
					return null;
				}
				GameObject gameObject = this.m_ItemList[num];
				Stack<Transform> stack = null;
				if (!this.lmi.TryGetValue(gameObject.name, out stack))
				{
					stack = new Stack<Transform>();
					this.lmi.Add(gameObject.name, stack);
				}
				if (stack.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<GameObject>(gameObject).GetComponent<Transform>();
					@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
					if (null != @in.lmf)
					{
						@in.lmf.fhn(gameObject.name);
					}
				}
				else
				{
					transform = stack.Pop();
					transform.gameObject.SetActive(true);
				}
			}
			@in.lmf = transform.gameObject.GetComponent<ScrollIndexCallbackBase>();
			if (null != @in.lmf)
			{
				@in.lmf.fhm(this.m_LoopListBank.fgl(@in.lmg).lmk);
				@in.lmf.oah.RemoveAllListeners();
				@in.lmf.oah.AddListener(new UnityAction(@in.fgu));
			}
			return transform.gameObject;
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x001909C0 File Offset: 0x0018EBC0
		public virtual ScrollIndexCallbackBase fgx(int a)
		{
			foreach (ScrollIndexCallbackBase scrollIndexCallbackBase in this.m_LoopScrollRect.ohe.GetComponentsInChildren<ScrollIndexCallbackBase>())
			{
				if (scrollIndexCallbackBase.fhk() == a)
				{
					return scrollIndexCallbackBase;
				}
			}
			return null;
		}

		// Token: 0x060033D0 RID: 13264 RVA: 0x000049F8 File Offset: 0x00002BF8
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		protected virtual void Start()
		{
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x001909FC File Offset: 0x0018EBFC
		public virtual GameObject fpu(int a)
		{
			InitOnStartMulti.@in @in = new InitOnStartMulti.@in();
			@in.lme = this;
			@in.lmg = a;
			@in.lmf = null;
			Transform transform;
			if (!this.m_IsUseMultiPrefabs)
			{
				if (this.lmh.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<Transform>(this.m_Item.transform);
				}
				else
				{
					transform = this.lmh.Pop();
				}
				@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
				if (null != @in.lmf)
				{
					@in.lmf.fhn(this.m_Item.name);
					if (this.m_LoopScrollRect.ohf)
					{
						float x = this.m_LoopListBank.fgt(@in.lmg).x;
						@in.lmf.fhr(x);
					}
					if (this.m_LoopScrollRect.ohg)
					{
						float y = this.m_LoopListBank.fgt(@in.lmg).y;
						@in.lmf.fhs(y);
					}
				}
			}
			else
			{
				int num = this.m_LoopListBank.fgs(@in.lmg);
				if (this.m_ItemList.Count <= num)
				{
					Debug.LogWarningFormat(a.xcr(), new object[] { num });
					return null;
				}
				GameObject gameObject = this.m_ItemList[num];
				Stack<Transform> stack = null;
				if (!this.lmi.TryGetValue(gameObject.name, out stack))
				{
					stack = new Stack<Transform>();
					this.lmi.Add(gameObject.name, stack);
				}
				if (stack.Count == 0)
				{
					transform = global::UnityEngine.Object.Instantiate<GameObject>(gameObject).GetComponent<Transform>();
					@in.lmf = transform.GetComponent<ScrollIndexCallbackBase>();
					if (null != @in.lmf)
					{
						@in.lmf.fhn(gameObject.name);
					}
				}
				else
				{
					transform = stack.Pop();
					transform.gameObject.SetActive(true);
				}
			}
			@in.lmf = transform.gameObject.GetComponent<ScrollIndexCallbackBase>();
			if (null != @in.lmf)
			{
				@in.lmf.fhm(this.m_LoopListBank.fgl(@in.lmg).lmk);
				@in.lmf.oah.RemoveAllListeners();
				@in.lmf.oah.AddListener(new UnityAction(@in.fgu));
			}
			return transform.gameObject;
		}

		// Token: 0x04000F21 RID: 3873
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public LoopScrollRectMulti m_LoopScrollRect;

		// Token: 0x04000F22 RID: 3874
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public LoopListBankBase m_LoopListBank;

		// Token: 0x04000F23 RID: 3875
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public bool m_IsUseMultiPrefabs;

		// Token: 0x04000F24 RID: 3876
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public GameObject m_Item;

		// Token: 0x04000F25 RID: 3877
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public List<GameObject> m_ItemList = new List<GameObject>();

		// Token: 0x04000F26 RID: 3878
		[HideInInspector]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public string m_ClickUniqueID = a.s();

		// Token: 0x04000F27 RID: 3879
		[HideInInspector]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public object m_ClickObject;

		// Token: 0x04000F28 RID: 3880
		private Stack<Transform> lmh = new Stack<Transform>();

		// Token: 0x04000F29 RID: 3881
		private Dictionary<string, Stack<Transform>> lmi = new Dictionary<string, Stack<Transform>>();

		// Token: 0x0200026C RID: 620
		[CompilerGenerated]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class @in
		{
			// Token: 0x060033D2 RID: 13266 RVA: 0x00190C43 File Offset: 0x0018EE43
			internal void omu()
			{
				this.lme.fgw(this.lmf, this.lmg, this.lmf.fhq(), this.lmf.fhl());
			}

			// Token: 0x060033D3 RID: 13267 RVA: 0x00190C43 File Offset: 0x0018EE43
			internal void fgu()
			{
				this.lme.fgw(this.lmf, this.lmg, this.lmf.fhq(), this.lmf.fhl());
			}

			// Token: 0x060033D4 RID: 13268 RVA: 0x00190C43 File Offset: 0x0018EE43
			internal void mew()
			{
				this.lme.fgw(this.lmf, this.lmg, this.lmf.fhq(), this.lmf.fhl());
			}

			// Token: 0x060033D6 RID: 13270 RVA: 0x00190C43 File Offset: 0x0018EE43
			internal void ecg()
			{
				this.lme.fgw(this.lmf, this.lmg, this.lmf.fhq(), this.lmf.fhl());
			}

			// Token: 0x04000F2A RID: 3882
			public InitOnStartMulti lme;

			// Token: 0x04000F2B RID: 3883
			public ScrollIndexCallbackBase lmf;

			// Token: 0x04000F2C RID: 3884
			public int lmg;
		}
	}
}
