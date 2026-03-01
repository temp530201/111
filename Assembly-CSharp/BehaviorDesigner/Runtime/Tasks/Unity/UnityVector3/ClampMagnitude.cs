using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002D1 RID: 721
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Clamps the magnitude of the Vector3.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ClampMagnitude : Action
	{
		// Token: 0x060038E4 RID: 14564 RVA: 0x0019F9D2 File Offset: 0x0019DBD2
		public virtual void bvr()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.maxLength = 3062f;
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x0019FA04 File Offset: 0x0019DC04
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector3Variable = Vector3.zero;
			this.storeResult = Vector3.zero;
			this.maxLength = 0f;
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x0019FA36 File Offset: 0x0019DC36
		public virtual TaskStatus ljt()
		{
			this.storeResult.Value = Vector3.ClampMagnitude(this.vector3Variable.Value, this.maxLength.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x0019FA36 File Offset: 0x0019DC36
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.ClampMagnitude(this.vector3Variable.Value, this.maxLength.Value);
			return TaskStatus.Success;
		}

		// Token: 0x04001057 RID: 4183
		[Tooltip("The Vector3 to clamp the magnitude of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 vector3Variable;

		// Token: 0x04001058 RID: 4184
		[Tooltip("The max length of the magnitude")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat maxLength;

		// Token: 0x04001059 RID: 4185
		[Tooltip("The clamp magnitude resut")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 storeResult;
	}
}
