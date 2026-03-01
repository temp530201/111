using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Movement
{
	// Token: 0x0200049B RID: 1179
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public abstract class GroupMovement : Action
	{
		// Token: 0x0600488E RID: 18574
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected abstract bool SetDestination(int index, Vector3 target);

		// Token: 0x0600488F RID: 18575
		[NotObfuscatedCause("Because of some type skipping settings.")]
		protected abstract Vector3 Velocity(int index);
	}
}
