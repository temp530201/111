using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000340 RID: 832
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedGameObjectList variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedGameObjectList : Action
	{
		// Token: 0x06003C4F RID: 15439 RVA: 0x001A756C File Offset: 0x001A576C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C51 RID: 15441 RVA: 0x001A7585 File Offset: 0x001A5785
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x001A756C File Offset: 0x001A576C
		public virtual TaskStatus opm()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040011AF RID: 4527
		[Tooltip("The value to set the SharedGameObjectList to.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObjectList targetValue;

		// Token: 0x040011B0 RID: 4528
		[RequiredField]
		[Tooltip("The SharedGameObjectList to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObjectList targetVariable;
	}
}
