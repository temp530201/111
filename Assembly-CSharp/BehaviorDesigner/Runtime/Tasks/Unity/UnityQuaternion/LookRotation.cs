using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion
{
	// Token: 0x02000397 RID: 919
	[TaskCategory("Unity/Quaternion")]
	[TaskDescription("Stores the quaternion of a forward vector.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class LookRotation : Action
	{
		// Token: 0x06003F7A RID: 16250 RVA: 0x001ADFE7 File Offset: 0x001AC1E7
		public virtual void fdf()
		{
			this.forwardVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F7B RID: 16251 RVA: 0x001ADFE7 File Offset: 0x001AC1E7
		public virtual void nar()
		{
			this.forwardVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F7C RID: 16252 RVA: 0x001AE009 File Offset: 0x001AC209
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.LookRotation(this.forwardVector.Value, this.secondVector3.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F7E RID: 16254 RVA: 0x001ADFE7 File Offset: 0x001AC1E7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.forwardVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F7F RID: 16255 RVA: 0x001ADFE7 File Offset: 0x001AC1E7
		public virtual void hwb()
		{
			this.forwardVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x06003F80 RID: 16256 RVA: 0x001AE009 File Offset: 0x001AC209
		public virtual TaskStatus etk()
		{
			this.storeResult.Value = Quaternion.LookRotation(this.forwardVector.Value, this.secondVector3.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003F81 RID: 16257 RVA: 0x001ADFE7 File Offset: 0x001AC1E7
		public virtual void iub()
		{
			this.forwardVector = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x040012E1 RID: 4833
		[Tooltip("The forward vector")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 forwardVector;

		// Token: 0x040012E2 RID: 4834
		[Tooltip("The second Vector3")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 secondVector3 = Vector3.up;

		// Token: 0x040012E3 RID: 4835
		[Tooltip("The stored quaternion")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion storeResult;
	}
}
