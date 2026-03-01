using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200033E RID: 830
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedFloat variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedFloat : Action
	{
		// Token: 0x06003C40 RID: 15424 RVA: 0x001A742E File Offset: 0x001A562E
		public virtual TaskStatus hdy()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x001A742E File Offset: 0x001A562E
		public virtual TaskStatus zs()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x001A742E File Offset: 0x001A562E
		public virtual TaskStatus iww()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x001A742E File Offset: 0x001A562E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x001A7447 File Offset: 0x001A5647
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = 0f;
			this.targetVariable = 0f;
		}

		// Token: 0x040011AA RID: 4522
		[Tooltip("The value to set the SharedFloat to")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat targetValue;

		// Token: 0x040011AB RID: 4523
		[RequiredField]
		[Tooltip("The SharedFloat to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat targetVariable;
	}
}
