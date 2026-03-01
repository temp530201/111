using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x02000348 RID: 840
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Sets the SharedTransformList variable to the specified object. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSharedTransformList : Action
	{
		// Token: 0x06003C83 RID: 15491 RVA: 0x001A7747 File Offset: 0x001A5947
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x001A7760 File Offset: 0x001A5960
		public virtual void ldj()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x001A7760 File Offset: 0x001A5960
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetValue = null;
			this.targetVariable = null;
		}

		// Token: 0x040011BF RID: 4543
		[Tooltip("The value to set the SharedTransformList to.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransformList targetValue;

		// Token: 0x040011C0 RID: 4544
		[RequiredField]
		[Tooltip("The SharedTransformList to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransformList targetVariable;
	}
}
