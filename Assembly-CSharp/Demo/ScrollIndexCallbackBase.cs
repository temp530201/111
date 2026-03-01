using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Demo
{
	// Token: 0x02000270 RID: 624
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class ScrollIndexCallbackBase : MonoBehaviour
	{
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600342E RID: 13358 RVA: 0x00191128 File Offset: 0x0018F328
		// (set) Token: 0x06003409 RID: 13321 RVA: 0x00190FC0 File Offset: 0x0018F1C0
		public ScrollIndexCallbackBase.ButtonClickedEvent oah
		{
			get
			{
				return this.m_OnClick_InitOnStart;
			}
			set
			{
				this.m_OnClick_InitOnStart = value;
			}
		}

		// Token: 0x0600340A RID: 13322 RVA: 0x00190FC9 File Offset: 0x0018F1C9
		public void gfi(string a)
		{
			this.lmo = a;
		}

		// Token: 0x0600340B RID: 13323 RVA: 0x00190FD2 File Offset: 0x0018F1D2
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		protected virtual void OnDestroy()
		{
			this.m_Button.onClick.RemoveAllListeners();
		}

		// Token: 0x0600340C RID: 13324 RVA: 0x00190FE4 File Offset: 0x0018F1E4
		public virtual void mua(float a)
		{
			this.m_Element.preferredHeight = a;
		}

		// Token: 0x0600340D RID: 13325 RVA: 0x00190FF2 File Offset: 0x0018F1F2
		public void eyq(ScrollIndexCallbackBase.ButtonClickedEvent a)
		{
			this.m_OnClick_Custom = a;
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x000049F8 File Offset: 0x00002BF8
		public virtual void gvd(string a, object b)
		{
		}

		// Token: 0x0600340F RID: 13327 RVA: 0x00190FFB File Offset: 0x0018F1FB
		public object fhq()
		{
			return this.lmq;
		}

		// Token: 0x06003410 RID: 13328 RVA: 0x00191003 File Offset: 0x0018F203
		public void fhp(bool a)
		{
			this.lmr = a;
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x00190FC9 File Offset: 0x0018F1C9
		public void dr(string a)
		{
			this.lmo = a;
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x00190FE4 File Offset: 0x0018F1E4
		public virtual void fhs(float a)
		{
			this.m_Element.preferredHeight = a;
		}

		// Token: 0x06003413 RID: 13331 RVA: 0x0019100C File Offset: 0x0018F20C
		protected virtual void bvf()
		{
			this.m_Button.onClick.AddListener(new UnityAction(this.fhj));
		}

		// Token: 0x06003414 RID: 13332 RVA: 0x0019102A File Offset: 0x0018F22A
		public string mat()
		{
			return this.lmo;
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06003415 RID: 13333 RVA: 0x00191032 File Offset: 0x0018F232
		// (set) Token: 0x0600343D RID: 13373 RVA: 0x00190FF2 File Offset: 0x0018F1F2
		public ScrollIndexCallbackBase.ButtonClickedEvent oai
		{
			get
			{
				return this.m_OnClick_Custom;
			}
			set
			{
				this.m_OnClick_Custom = value;
			}
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x00190FF2 File Offset: 0x0018F1F2
		public void lpl(ScrollIndexCallbackBase.ButtonClickedEvent a)
		{
			this.m_OnClick_Custom = a;
		}

		// Token: 0x06003417 RID: 13335 RVA: 0x0019103A File Offset: 0x0018F23A
		public virtual void fhr(float a)
		{
			this.m_Element.preferredWidth = a;
		}

		// Token: 0x06003418 RID: 13336 RVA: 0x0019103A File Offset: 0x0018F23A
		public virtual void kbg(float a)
		{
			this.m_Element.preferredWidth = a;
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x00191048 File Offset: 0x0018F248
		public int lnk()
		{
			return this.lmn;
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x00191032 File Offset: 0x0018F232
		public ScrollIndexCallbackBase.ButtonClickedEvent ieu()
		{
			return this.m_OnClick_Custom;
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x0019103A File Offset: 0x0018F23A
		public virtual void inq(float a)
		{
			this.m_Element.preferredWidth = a;
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x0019108B File Offset: 0x0018F28B
		private void dav()
		{
			this.m_OnClick_InitOnStart.Invoke();
			this.m_OnClick_Custom.Invoke();
		}

		// Token: 0x0600341E RID: 13342 RVA: 0x0019100C File Offset: 0x0018F20C
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		protected virtual void Awake()
		{
			this.m_Button.onClick.AddListener(new UnityAction(this.fhj));
		}

		// Token: 0x0600341F RID: 13343 RVA: 0x001910A3 File Offset: 0x0018F2A3
		public virtual void bfa(int idx, object content, string ClickUniqueID = "", object ClickObject = null)
		{
			this.lmn = idx;
			this.lmq = content;
			if (this.lmr)
			{
				base.gameObject.name = string.Format(a.xcs(), this.lmp, idx.ToString());
			}
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x0019100C File Offset: 0x0018F20C
		protected virtual void nou()
		{
			this.m_Button.onClick.AddListener(new UnityAction(this.fhj));
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x001910DD File Offset: 0x0018F2DD
		public void fpp(string a)
		{
			this.lmp = a;
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x00191048 File Offset: 0x0018F248
		public int jde()
		{
			return this.lmn;
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x001910E6 File Offset: 0x0018F2E6
		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		public virtual void ScrollCellIndex(int idx, object content, string ClickUniqueID = "", object ClickObject = null)
		{
			this.lmn = idx;
			this.lmq = content;
			if (this.lmr)
			{
				base.gameObject.name = string.Format(a.xct(), this.lmp, idx.ToString());
			}
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x0019100C File Offset: 0x0018F20C
		protected virtual void iia()
		{
			this.m_Button.onClick.AddListener(new UnityAction(this.fhj));
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x00191120 File Offset: 0x0018F320
		public string kpy()
		{
			return this.lmp;
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x0019100C File Offset: 0x0018F20C
		protected virtual void exm()
		{
			this.m_Button.onClick.AddListener(new UnityAction(this.fhj));
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x00190FF2 File Offset: 0x0018F1F2
		public void bae(ScrollIndexCallbackBase.ButtonClickedEvent a)
		{
			this.m_OnClick_Custom = a;
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x00191048 File Offset: 0x0018F248
		public int fhk()
		{
			return this.lmn;
		}

		// Token: 0x06003429 RID: 13353 RVA: 0x00190FD2 File Offset: 0x0018F1D2
		protected virtual void gvn()
		{
			this.m_Button.onClick.RemoveAllListeners();
		}

		// Token: 0x0600342A RID: 13354 RVA: 0x00190FD2 File Offset: 0x0018F1D2
		protected virtual void bv()
		{
			this.m_Button.onClick.RemoveAllListeners();
		}

		// Token: 0x0600342B RID: 13355 RVA: 0x00191128 File Offset: 0x0018F328
		public ScrollIndexCallbackBase.ButtonClickedEvent kke()
		{
			return this.m_OnClick_InitOnStart;
		}

		// Token: 0x0600342C RID: 13356 RVA: 0x00191120 File Offset: 0x0018F320
		public string fho()
		{
			return this.lmp;
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x00191048 File Offset: 0x0018F248
		public int fqj()
		{
			return this.lmn;
		}

		// Token: 0x0600342F RID: 13359 RVA: 0x000049F8 File Offset: 0x00002BF8
		public virtual void xr(string a, object b)
		{
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x00190FC9 File Offset: 0x0018F1C9
		public void eph(string a)
		{
			this.lmo = a;
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x00190FC0 File Offset: 0x0018F1C0
		public void jyg(ScrollIndexCallbackBase.ButtonClickedEvent a)
		{
			this.m_OnClick_InitOnStart = a;
		}

		// Token: 0x06003432 RID: 13362 RVA: 0x00190FC9 File Offset: 0x0018F1C9
		public void fhm(string a)
		{
			this.lmo = a;
		}

		// Token: 0x06003433 RID: 13363 RVA: 0x0019103A File Offset: 0x0018F23A
		public virtual void jpo(float a)
		{
			this.m_Element.preferredWidth = a;
		}

		// Token: 0x06003434 RID: 13364 RVA: 0x000049F8 File Offset: 0x00002BF8
		public virtual void cey(string a, object b)
		{
		}

		// Token: 0x06003435 RID: 13365 RVA: 0x00191120 File Offset: 0x0018F320
		public string bch()
		{
			return this.lmp;
		}

		// Token: 0x06003436 RID: 13366 RVA: 0x0019102A File Offset: 0x0018F22A
		public string fhl()
		{
			return this.lmo;
		}

		// Token: 0x06003437 RID: 13367 RVA: 0x00191003 File Offset: 0x0018F203
		public void mre(bool a)
		{
			this.lmr = a;
		}

		// Token: 0x06003438 RID: 13368 RVA: 0x00190FD2 File Offset: 0x0018F1D2
		protected virtual void oui()
		{
			this.m_Button.onClick.RemoveAllListeners();
		}

		// Token: 0x06003439 RID: 13369 RVA: 0x001910DD File Offset: 0x0018F2DD
		public void fhn(string a)
		{
			this.lmp = a;
		}

		// Token: 0x0600343A RID: 13370 RVA: 0x00190FD2 File Offset: 0x0018F1D2
		protected virtual void nyq()
		{
			this.m_Button.onClick.RemoveAllListeners();
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x00191120 File Offset: 0x0018F320
		public string ipa()
		{
			return this.lmp;
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x00191032 File Offset: 0x0018F232
		public ScrollIndexCallbackBase.ButtonClickedEvent ddr()
		{
			return this.m_OnClick_Custom;
		}

		// Token: 0x0600343E RID: 13374 RVA: 0x0019108B File Offset: 0x0018F28B
		private void fhj()
		{
			this.m_OnClick_InitOnStart.Invoke();
			this.m_OnClick_Custom.Invoke();
		}

		// Token: 0x0600343F RID: 13375 RVA: 0x00191130 File Offset: 0x0018F330
		public virtual void mnn(int idx, object content, string ClickUniqueID = "", object ClickObject = null)
		{
			this.lmn = idx;
			this.lmq = content;
			if (this.lmr)
			{
				base.gameObject.name = string.Format(a.xcu(), this.lmp, idx.ToString());
			}
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x000049F8 File Offset: 0x00002BF8
		public virtual void fht(string a, object b)
		{
		}

		// Token: 0x04000F32 RID: 3890
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public LayoutElement m_Element;

		// Token: 0x04000F33 RID: 3891
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_Button;

		// Token: 0x04000F34 RID: 3892
		private int lmn;

		// Token: 0x04000F35 RID: 3893
		private string lmo = a.s();

		// Token: 0x04000F36 RID: 3894
		private string lmp = a.s();

		// Token: 0x04000F37 RID: 3895
		private object lmq;

		// Token: 0x04000F38 RID: 3896
		private bool lmr = true;

		// Token: 0x04000F39 RID: 3897
		[FormerlySerializedAs("onClick_InitOnStart")]
		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private ScrollIndexCallbackBase.ButtonClickedEvent m_OnClick_InitOnStart = new ScrollIndexCallbackBase.ButtonClickedEvent();

		// Token: 0x04000F3A RID: 3898
		[FormerlySerializedAs("onClick_Custom")]
		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private ScrollIndexCallbackBase.ButtonClickedEvent m_OnClick_Custom = new ScrollIndexCallbackBase.ButtonClickedEvent();

		// Token: 0x02000271 RID: 625
		[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		[Serializable]
		public class ButtonClickedEvent : UnityEvent
		{
		}
	}
}
