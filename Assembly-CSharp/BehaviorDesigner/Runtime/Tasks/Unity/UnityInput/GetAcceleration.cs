using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x02000404 RID: 1028
	[TaskCategory("Unity/Input")]
	[TaskDescription("Stores the acceleration value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetAcceleration : Action
	{
		// Token: 0x0600430B RID: 17163 RVA: 0x001B75D0 File Offset: 0x001B57D0
		public virtual void nci()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600430C RID: 17164 RVA: 0x001B75D0 File Offset: 0x001B57D0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600430D RID: 17165 RVA: 0x001B75E2 File Offset: 0x001B57E2
		public virtual TaskStatus nye()
		{
			this.storeResult.Value = Input.acceleration;
			return TaskStatus.Success;
		}

		// Token: 0x0600430E RID: 17166 RVA: 0x001B75D0 File Offset: 0x001B57D0
		public virtual void dxs()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600430F RID: 17167 RVA: 0x001B75E2 File Offset: 0x001B57E2
		public virtual TaskStatus dc()
		{
			this.storeResult.Value = Input.acceleration;
			return TaskStatus.Success;
		}

		// Token: 0x06004310 RID: 17168 RVA: 0x001B75E2 File Offset: 0x001B57E2
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Input.acceleration;
			return TaskStatus.Success;
		}

		// Token: 0x06004311 RID: 17169 RVA: 0x001B75D0 File Offset: 0x001B57D0
		public virtual void kfr()
		{
			this.storeResult = Vector3.zero;
		}

		// Token: 0x04001476 RID: 5238
		[RequiredField]
		[Tooltip("The stored result")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
