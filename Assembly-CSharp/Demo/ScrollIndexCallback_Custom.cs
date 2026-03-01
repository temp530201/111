using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Demo
{
	// Token: 0x02000272 RID: 626
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class ScrollIndexCallback_Custom : ScrollIndexCallbackBase
	{
		// Token: 0x06003442 RID: 13378 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static void dfn(ScrollIndexCallback_Custom a, int b, object c)
		{
		}

		// Token: 0x06003443 RID: 13379 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static void bph(ScrollIndexCallback_Custom a, int b, object c)
		{
		}

		// Token: 0x06003444 RID: 13380 RVA: 0x00191172 File Offset: 0x0018F372
		public override void fht(string a, object b)
		{
			base.fht(a, b);
			if (base.fhl() == a)
			{
				this.fhw(true);
				return;
			}
			this.fhw(false);
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static void fhv(ScrollIndexCallback_Custom a, int b, object c)
		{
		}

		// Token: 0x06003447 RID: 13383 RVA: 0x001911A1 File Offset: 0x0018F3A1
		public void fhw(bool a)
		{
			if (a)
			{
				this.m_Button.image.color = Color.cyan;
				return;
			}
			this.m_Button.image.color = Color.white;
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x00191172 File Offset: 0x0018F372
		public virtual void za(string a, object b)
		{
			base.fht(a, b);
			if (base.fhl() == a)
			{
				this.fhw(true);
				return;
			}
			this.fhw(false);
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static void kif(ScrollIndexCallback_Custom a, int b, object c)
		{
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x001911D4 File Offset: 0x0018F3D4
		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		public override void ScrollCellIndex(int idx, object content, string ClickUniqueID = "", object ClickObject = null)
		{
			ScrollIndexCallback_Custom.ip ip = new ScrollIndexCallback_Custom.ip();
			ip.lms = this;
			ip.lmt = idx;
			ip.lmu = content;
			base.ScrollCellIndex(ip.lmt, ip.lmu, ClickUniqueID, ClickObject);
			base.oai.RemoveAllListeners();
			base.oai.AddListener(new UnityAction(ip.fhu));
			int num = (int)ip.lmu;
			string text = a.fp() + ip.lmt.ToString();
			if (this.m_CellText != null)
			{
				this.m_CellText.text = text;
			}
			if (this.m_ValueText != null)
			{
				this.m_ValueText.text = string.Format(a.xcv(), num);
			}
			if (base.fhl() == ClickUniqueID)
			{
				this.fhw(true);
				return;
			}
			this.fhw(false);
		}

		// Token: 0x0600344B RID: 13387 RVA: 0x001911A1 File Offset: 0x0018F3A1
		public void djc(bool a)
		{
			if (a)
			{
				this.m_Button.image.color = Color.cyan;
				return;
			}
			this.m_Button.image.color = Color.white;
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static void ncr(ScrollIndexCallback_Custom a, int b, object c)
		{
		}

		// Token: 0x0600344D RID: 13389 RVA: 0x00191172 File Offset: 0x0018F372
		public virtual void iil(string a, object b)
		{
			base.fht(a, b);
			if (base.fhl() == a)
			{
				this.fhw(true);
				return;
			}
			this.fhw(false);
		}

		// Token: 0x04000F3B RID: 3899
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Text m_CellText;

		// Token: 0x04000F3C RID: 3900
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Text m_ValueText;

		// Token: 0x02000273 RID: 627
		[CompilerGenerated]
		[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class ip
		{
			// Token: 0x0600344E RID: 13390 RVA: 0x001912B5 File Offset: 0x0018F4B5
			internal void fhu()
			{
				ScrollIndexCallback_Custom.fhv(this.lms, this.lmt, this.lmu);
			}

			// Token: 0x06003450 RID: 13392 RVA: 0x001912B5 File Offset: 0x0018F4B5
			internal void dce()
			{
				ScrollIndexCallback_Custom.fhv(this.lms, this.lmt, this.lmu);
			}

			// Token: 0x04000F3D RID: 3901
			public ScrollIndexCallback_Custom lms;

			// Token: 0x04000F3E RID: 3902
			public int lmt;

			// Token: 0x04000F3F RID: 3903
			public object lmu;
		}
	}
}
