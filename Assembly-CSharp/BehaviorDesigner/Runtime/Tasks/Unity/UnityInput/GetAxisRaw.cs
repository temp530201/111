using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x02000406 RID: 1030
	[TaskCategory("Unity/Input")]
	[TaskDescription("Stores the raw value of the specified axis and stores it in a float.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetAxisRaw : Action
	{
		// Token: 0x06004317 RID: 17175 RVA: 0x001B76A0 File Offset: 0x001B58A0
		public virtual void jff()
		{
			this.axisName = a.ydu();
			this.multiplier = -7858f;
			this.storeResult = -9196f;
		}

		// Token: 0x06004318 RID: 17176 RVA: 0x001B76D4 File Offset: 0x001B58D4
		public virtual TaskStatus cdx()
		{
			float num = Input.GetAxis(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.storeResult.Value = num;
			return TaskStatus.Success;
		}

		// Token: 0x0600431A RID: 17178 RVA: 0x001B771C File Offset: 0x001B591C
		public virtual TaskStatus dle()
		{
			float num = Input.GetAxis(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.storeResult.Value = num;
			return TaskStatus.Success;
		}

		// Token: 0x0600431B RID: 17179 RVA: 0x001B7764 File Offset: 0x001B5964
		public virtual TaskStatus hwz()
		{
			float num = Input.GetAxis(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.storeResult.Value = num;
			return TaskStatus.Success;
		}

		// Token: 0x0600431C RID: 17180 RVA: 0x001B77AA File Offset: 0x001B59AA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.axisName = a.s();
			this.multiplier = 1f;
			this.storeResult = 0f;
		}

		// Token: 0x0600431D RID: 17181 RVA: 0x001B77DC File Offset: 0x001B59DC
		public virtual void bgw()
		{
			this.axisName = a.ydv();
			this.multiplier = -3473f;
			this.storeResult = -2683f;
		}

		// Token: 0x0600431E RID: 17182 RVA: 0x001B780E File Offset: 0x001B5A0E
		public virtual void oif()
		{
			this.axisName = a.ydw();
			this.multiplier = -2545f;
			this.storeResult = -9974f;
		}

		// Token: 0x0600431F RID: 17183 RVA: 0x001B7840 File Offset: 0x001B5A40
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			float num = Input.GetAxis(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.storeResult.Value = num;
			return TaskStatus.Success;
		}

		// Token: 0x06004320 RID: 17184 RVA: 0x001B7888 File Offset: 0x001B5A88
		public virtual TaskStatus koq()
		{
			float num = Input.GetAxis(this.axisName.Value);
			if (!this.multiplier.IsNone)
			{
				num *= this.multiplier.Value;
			}
			this.storeResult.Value = num;
			return TaskStatus.Success;
		}

		// Token: 0x06004321 RID: 17185 RVA: 0x001B78CE File Offset: 0x001B5ACE
		public virtual void mrm()
		{
			this.axisName = a.ydx();
			this.multiplier = -9034f;
			this.storeResult = 4903f;
		}

		// Token: 0x0400147A RID: 5242
		[Tooltip("The name of the axis")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString axisName;

		// Token: 0x0400147B RID: 5243
		[Tooltip("Axis values are in the range -1 to 1. Use the multiplier to set a larger range")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat multiplier;

		// Token: 0x0400147C RID: 5244
		[RequiredField]
		[Tooltip("The stored result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeResult;
	}
}
