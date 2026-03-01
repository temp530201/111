using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x0200040C RID: 1036
	[TaskCategory("Unity/Input")]
	[TaskDescription("Returns success when the specified button is released.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsButtonUp : Conditional
	{
		// Token: 0x0600434A RID: 17226 RVA: 0x001B7A02 File Offset: 0x001B5C02
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!Input.GetButtonUp(this.buttonName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600434B RID: 17227 RVA: 0x001B7A19 File Offset: 0x001B5C19
		public virtual void lyz()
		{
			this.buttonName = a.yea();
		}

		// Token: 0x0600434D RID: 17229 RVA: 0x001B7A2B File Offset: 0x001B5C2B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.buttonName = a.ydy();
		}

		// Token: 0x04001485 RID: 5253
		[Tooltip("The name of the button")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString buttonName;
	}
}
