using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000395 RID: 917
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Stores the inverse of the specified quaternion.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Inverse : Action
	{
		// Token: 0x06003F6B RID: 16235 RVA: 0x001ADD90 File Offset: 0x001ABF90
		public virtual void ihy()
		{
			this.targetQuaternion = (this.storeResult = Quaternion.identity);
		}

		// Token: 0x06003F6C RID: 16236 RVA: 0x001ADDB8 File Offset: 0x001ABFB8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetQuaternion = (this.storeResult = Quaternion.identity);
		}

		// Token: 0x06003F6D RID: 16237 RVA: 0x001ADDE0 File Offset: 0x001ABFE0
		public virtual void exe()
		{
			this.targetQuaternion = (this.storeResult = Quaternion.identity);
		}

		// Token: 0x06003F6E RID: 16238 RVA: 0x001ADE08 File Offset: 0x001AC008
		public virtual void gjq()
		{
			this.targetQuaternion = (this.storeResult = Quaternion.identity);
		}

		// Token: 0x06003F6F RID: 16239 RVA: 0x001ADE2E File Offset: 0x001AC02E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Inverse(this.targetQuaternion.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F70 RID: 16240 RVA: 0x001ADE4C File Offset: 0x001AC04C
		public virtual void iqm()
		{
			this.targetQuaternion = (this.storeResult = Quaternion.identity);
		}

		// Token: 0x040012DB RID: 4827
		[Tooltip("The target quaternion")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion targetQuaternion;

		// Token: 0x040012DC RID: 4828
		[Tooltip("The stored quaternion")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeResult;
	}
}
