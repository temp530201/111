using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x0200040D RID: 1037
	[TaskCategory("Unity/Input")]
	[TaskDescription("Returns success when the specified key is pressed.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsKeyDown : Conditional
	{
		// Token: 0x0600434E RID: 17230 RVA: 0x001B7A3D File Offset: 0x001B5C3D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!Input.GetKeyDown(this.key))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600434F RID: 17231 RVA: 0x001B7A4F File Offset: 0x001B5C4F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x06004351 RID: 17233 RVA: 0x001B7A4F File Offset: 0x001B5C4F
		public virtual void gry()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x06004352 RID: 17234 RVA: 0x001B7A4F File Offset: 0x001B5C4F
		public virtual void gnu()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x06004353 RID: 17235 RVA: 0x001B7A4F File Offset: 0x001B5C4F
		public virtual void cv()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x04001486 RID: 5254
		[Tooltip("The key to test")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public KeyCode key;
	}
}
