using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
	// Token: 0x0200026A RID: 618
	[RequireComponent(typeof(LoopScrollRect))]
	[DisallowMultipleComponent]
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class InitOnStart : MonoBehaviour, tl, tj
	{
		// Token: 0x060033B2 RID: 13234 RVA: 0x0018FC9A File Offset: 0x0018DE9A
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			LoopScrollRect component = base.GetComponent<LoopScrollRect>();
			component.prefabSource = this;
			component.dataSource = this;
			component.totalCount = this.totalCount;
			component.ivd(0, 0f);
		}

		// Token: 0x060033B3 RID: 13235 RVA: 0x0018FCC7 File Offset: 0x0018DEC7
		private void jsi()
		{
			LoopScrollRect component = base.GetComponent<LoopScrollRect>();
			component.prefabSource = this;
			component.dataSource = this;
			component.totalCount = this.totalCount;
			component.ivd(0, 8589f);
		}

		// Token: 0x060033B4 RID: 13236 RVA: 0x0018FCF4 File Offset: 0x0018DEF4
		public void lnr(Transform a)
		{
			a.SendMessage(a.xcl(), SendMessageOptions.DontRequireReceiver);
			a.gameObject.SetActive(false);
			a.SetParent(base.transform, false);
			this.lmd.Push(a);
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x0018FD27 File Offset: 0x0018DF27
		public GameObject heg(int a)
		{
			if (this.lmd.Count == 0)
			{
				return global::UnityEngine.Object.Instantiate<GameObject>(this.item);
			}
			Transform transform = this.lmd.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x0018FD27 File Offset: 0x0018DF27
		public GameObject fgx(int a)
		{
			if (this.lmd.Count == 0)
			{
				return global::UnityEngine.Object.Instantiate<GameObject>(this.item);
			}
			Transform transform = this.lmd.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x0018FD5E File Offset: 0x0018DF5E
		private void dvr()
		{
			LoopScrollRect component = base.GetComponent<LoopScrollRect>();
			component.prefabSource = this;
			component.dataSource = this;
			component.totalCount = this.totalCount;
			component.ivd(0, -7739f);
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x0018FD8B File Offset: 0x0018DF8B
		public void evd(Transform a)
		{
			a.SendMessage(a.vzj(), SendMessageOptions.DontRequireReceiver);
			a.gameObject.SetActive(false);
			a.SetParent(base.transform, false);
			this.lmd.Push(a);
		}

		// Token: 0x060033B9 RID: 13241 RVA: 0x0018FD27 File Offset: 0x0018DF27
		public GameObject maf(int a)
		{
			if (this.lmd.Count == 0)
			{
				return global::UnityEngine.Object.Instantiate<GameObject>(this.item);
			}
			Transform transform = this.lmd.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x0018FD27 File Offset: 0x0018DF27
		public GameObject cxl(int a)
		{
			if (this.lmd.Count == 0)
			{
				return global::UnityEngine.Object.Instantiate<GameObject>(this.item);
			}
			Transform transform = this.lmd.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}

		// Token: 0x060033BC RID: 13244 RVA: 0x0018FDD8 File Offset: 0x0018DFD8
		public void jwi(Transform a)
		{
			a.SendMessage(a.xcm(), SendMessageOptions.DontRequireReceiver);
			a.gameObject.SetActive(false);
			a.SetParent(base.transform, false);
			this.lmd.Push(a);
		}

		// Token: 0x060033BD RID: 13245 RVA: 0x0018FE0B File Offset: 0x0018E00B
		public void eve(Transform a, int b)
		{
			a.SendMessage(a.wak(), b);
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x0018FE1E File Offset: 0x0018E01E
		private void gxh()
		{
			LoopScrollRect component = base.GetComponent<LoopScrollRect>();
			component.prefabSource = this;
			component.dataSource = this;
			component.totalCount = this.totalCount;
			component.ivd(0, -8612f);
		}

		// Token: 0x060033BF RID: 13247 RVA: 0x0018FD27 File Offset: 0x0018DF27
		public GameObject evc(int a)
		{
			if (this.lmd.Count == 0)
			{
				return global::UnityEngine.Object.Instantiate<GameObject>(this.item);
			}
			Transform transform = this.lmd.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x0018FE4B File Offset: 0x0018E04B
		private void mnj()
		{
			LoopScrollRect component = base.GetComponent<LoopScrollRect>();
			component.prefabSource = this;
			component.dataSource = this;
			component.totalCount = this.totalCount;
			component.ivd(0, 8436f);
		}

		// Token: 0x04000F1E RID: 3870
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public GameObject item;

		// Token: 0x04000F1F RID: 3871
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public int totalCount = -1;

		// Token: 0x04000F20 RID: 3872
		private Stack<Transform> lmd = new Stack<Transform>();
	}
}
