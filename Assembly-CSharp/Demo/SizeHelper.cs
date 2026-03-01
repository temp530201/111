using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
	// Token: 0x02000274 RID: 628
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class SizeHelper : MonoBehaviour, tr
	{
		// Token: 0x06003451 RID: 13393 RVA: 0x001912CE File Offset: 0x0018F4CE
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			this.m_LoopScrollRect = base.GetComponent<LoopScrollRectMulti>();
			this.m_LoopScrollRect.sizeHelper = this;
			this.m_LoopListBank = base.GetComponent<LoopListBankBase>();
		}

		// Token: 0x06003452 RID: 13394 RVA: 0x001912CE File Offset: 0x0018F4CE
		private void gmg()
		{
			this.m_LoopScrollRect = base.GetComponent<LoopScrollRectMulti>();
			this.m_LoopScrollRect.sizeHelper = this;
			this.m_LoopListBank = base.GetComponent<LoopListBankBase>();
		}

		// Token: 0x06003454 RID: 13396 RVA: 0x001912F4 File Offset: 0x0018F4F4
		public Vector2 uw(int a)
		{
			if (a <= 0)
			{
				return default(Vector2);
			}
			int num = this.m_LoopListBank.fgk();
			Vector2 vector = default(Vector2);
			int num2 = 0;
			while (num2 < num && a > num2)
			{
				int num3 = (a - 1 - num2) / num + 1;
				vector += (float)num3 * this.m_LoopListBank.fgt(num2);
				num2++;
			}
			return vector;
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x001912CE File Offset: 0x0018F4CE
		private void mra()
		{
			this.m_LoopScrollRect = base.GetComponent<LoopScrollRectMulti>();
			this.m_LoopScrollRect.sizeHelper = this;
			this.m_LoopListBank = base.GetComponent<LoopListBankBase>();
		}

		// Token: 0x04000F40 RID: 3904
		[HideInInspector]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public LoopScrollRectMulti m_LoopScrollRect;

		// Token: 0x04000F41 RID: 3905
		[HideInInspector]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public LoopListBankBase m_LoopListBank;
	}
}
