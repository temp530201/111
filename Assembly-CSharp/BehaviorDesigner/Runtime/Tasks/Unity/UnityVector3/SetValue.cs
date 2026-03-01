using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3
{
	// Token: 0x020002E2 RID: 738
	[TaskCategory("Unity/Vector3")]
	[TaskDescription("Sets the value of the Vector3.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetValue : Action
	{
		// Token: 0x0600394D RID: 14669 RVA: 0x001A0909 File Offset: 0x0019EB09
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.vector3Value = Vector3.zero;
			this.vector3Variable = Vector3.zero;
		}

		// Token: 0x0600394E RID: 14670 RVA: 0x001A092B File Offset: 0x0019EB2B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Value.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003950 RID: 14672 RVA: 0x001A0909 File Offset: 0x0019EB09
		public virtual void kjm()
		{
			this.vector3Value = Vector3.zero;
			this.vector3Variable = Vector3.zero;
		}

		// Token: 0x04001087 RID: 4231
		[Tooltip("The Vector3 to get the values of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 vector3Value;

		// Token: 0x04001088 RID: 4232
		[Tooltip("The Vector3 to set the values of")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 vector3Variable;
	}
}
