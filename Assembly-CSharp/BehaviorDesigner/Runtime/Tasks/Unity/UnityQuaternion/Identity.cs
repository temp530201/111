using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000394 RID: 916
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Stores the quaternion identity.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Identity : Action
	{
		// Token: 0x06003F66 RID: 16230 RVA: 0x001ADD6A File Offset: 0x001ABF6A
		public virtual void dwu()
		{
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F67 RID: 16231 RVA: 0x001ADD7C File Offset: 0x001ABF7C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.identity;
			return TaskStatus.Success;
		}

		// Token: 0x06003F69 RID: 16233 RVA: 0x001ADD6A File Offset: 0x001ABF6A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x040012DA RID: 4826
		[Tooltip("The identity")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeResult;
	}
}
