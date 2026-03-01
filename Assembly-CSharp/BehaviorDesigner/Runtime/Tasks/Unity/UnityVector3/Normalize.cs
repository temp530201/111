using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002DE RID: 734
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Normalize the Vector3.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Normalize : Action
	{
		// Token: 0x06003939 RID: 14649 RVA: 0x001A042C File Offset: 0x0019E62C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Normalize(this.vector3Variable.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x001A044A File Offset: 0x0019E64A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600393C RID: 14652 RVA: 0x001A044A File Offset: 0x0019E64A
		public virtual void fws()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600393D RID: 14653 RVA: 0x001A044A File Offset: 0x0019E64A
		public virtual void lmd()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x0600393E RID: 14654 RVA: 0x001A044A File Offset: 0x0019E64A
		public virtual void baf()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector3.zero;
		}

		// Token: 0x04001078 RID: 4216
		[Tooltip("The Vector3 to normalize")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 vector3Variable;

		// Token: 0x04001079 RID: 4217
		[Tooltip("The normalized resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
