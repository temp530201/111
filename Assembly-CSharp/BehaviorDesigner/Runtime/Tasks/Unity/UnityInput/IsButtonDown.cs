using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x0200040B RID: 1035
	[TaskCategory("Unity/Input")]
	[TaskDescription("Returns success when the specified button is pressed.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsButtonDown : Conditional
	{
		// Token: 0x06004342 RID: 17218 RVA: 0x001B79C7 File Offset: 0x001B5BC7
		public virtual TaskStatus ijy()
		{
			if (!Input.GetButtonDown(this.buttonName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004343 RID: 17219 RVA: 0x001B79C7 File Offset: 0x001B5BC7
		public virtual TaskStatus hoq()
		{
			if (!Input.GetButtonDown(this.buttonName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004344 RID: 17220 RVA: 0x001B79DE File Offset: 0x001B5BDE
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.buttonName = a.ydy();
		}

		// Token: 0x06004345 RID: 17221 RVA: 0x001B79C7 File Offset: 0x001B5BC7
		public virtual TaskStatus kpi()
		{
			if (!Input.GetButtonDown(this.buttonName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004346 RID: 17222 RVA: 0x001B79F0 File Offset: 0x001B5BF0
		public virtual void ihq()
		{
			this.buttonName = a.ydz();
		}

		// Token: 0x06004347 RID: 17223 RVA: 0x001B79C7 File Offset: 0x001B5BC7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!Input.GetButtonDown(this.buttonName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004349 RID: 17225 RVA: 0x001B79C7 File Offset: 0x001B5BC7
		public virtual TaskStatus mj()
		{
			if (!Input.GetButtonDown(this.buttonName.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001484 RID: 5252
		[Tooltip("The name of the button")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString buttonName;
	}
}
