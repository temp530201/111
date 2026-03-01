using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000334 RID: 820
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareSharedQuaternion : Conditional
	{
		// Token: 0x06003BFD RID: 15357 RVA: 0x001A6C40 File Offset: 0x001A4E40
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.variable = Quaternion.identity;
			this.compareTo = Quaternion.identity;
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x001A6C64 File Offset: 0x001A4E64
		public virtual TaskStatus ddn()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x001A6C94 File Offset: 0x001A4E94
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x001A6CC4 File Offset: 0x001A4EC4
		public virtual TaskStatus hqs()
		{
			if (!this.variable.Value.Equals(this.compareTo.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001196 RID: 4502
		[Tooltip("The first variable to compare")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion variable;

		// Token: 0x04001197 RID: 4503
		[Tooltip("The variable to compare to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedQuaternion compareTo;
	}
}
