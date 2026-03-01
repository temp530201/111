using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200034B RID: 843
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedVector4 variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedVector4 : Action
	{
		// Token: 0x06003C99 RID: 15513 RVA: 0x001A77E6 File Offset: 0x001A59E6
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C9A RID: 15514 RVA: 0x001A77FF File Offset: 0x001A59FF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = Vector4.zero;
			this.targetVariable = Vector4.zero;
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x001A77E6 File Offset: 0x001A59E6
		public virtual TaskStatus map()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x001A77FF File Offset: 0x001A59FF
		public virtual void jfe()
		{
			this.targetValue = Vector4.zero;
			this.targetVariable = Vector4.zero;
		}

		// Token: 0x06003C9E RID: 15518 RVA: 0x001A77FF File Offset: 0x001A59FF
		public virtual void hox()
		{
			this.targetValue = Vector4.zero;
			this.targetVariable = Vector4.zero;
		}

		// Token: 0x040011C5 RID: 4549
		[Tooltip("The value to set the SharedVector4 to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector4 targetValue;

		// Token: 0x040011C6 RID: 4550
		[RequiredField]
		[Tooltip("The SharedVector4 to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector4 targetVariable;
	}
}
