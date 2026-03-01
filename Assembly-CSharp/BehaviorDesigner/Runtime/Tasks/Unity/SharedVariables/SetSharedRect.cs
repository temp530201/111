using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000345 RID: 837
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedRect variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedRect : Action
	{
		// Token: 0x06003C70 RID: 15472 RVA: 0x001A7658 File Offset: 0x001A5858
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = default(Rect);
			this.targetVariable = default(Rect);
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x001A768D File Offset: 0x001A588D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040011B9 RID: 4537
		[Tooltip("The value to set the SharedRect to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedRect targetValue;

		// Token: 0x040011BA RID: 4538
		[RequiredField]
		[Tooltip("The SharedRect to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedRect targetVariable;
	}
}
