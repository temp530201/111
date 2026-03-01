using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x0200040E RID: 1038
	[TaskCategory("Unity/Input")]
	[TaskDescription("Returns success when the specified key is released.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsKeyUp : Conditional
	{
		// Token: 0x06004354 RID: 17236 RVA: 0x001B7A58 File Offset: 0x001B5C58
		public virtual TaskStatus nqm()
		{
			if (!Input.GetKeyUp(this.key))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004355 RID: 17237 RVA: 0x001B7A6A File Offset: 0x001B5C6A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x06004356 RID: 17238 RVA: 0x001B7A6A File Offset: 0x001B5C6A
		public virtual void bqp()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x06004357 RID: 17239 RVA: 0x001B7A58 File Offset: 0x001B5C58
		public virtual TaskStatus dqh()
		{
			if (!Input.GetKeyUp(this.key))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004358 RID: 17240 RVA: 0x001B7A6A File Offset: 0x001B5C6A
		public virtual void htv()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x06004359 RID: 17241 RVA: 0x001B7A58 File Offset: 0x001B5C58
		public virtual TaskStatus kgj()
		{
			if (!Input.GetKeyUp(this.key))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600435A RID: 17242 RVA: 0x001B7A6A File Offset: 0x001B5C6A
		public virtual void dbx()
		{
			this.key = KeyCode.None;
		}

		// Token: 0x0600435B RID: 17243 RVA: 0x001B7A58 File Offset: 0x001B5C58
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!Input.GetKeyUp(this.key))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001487 RID: 5255
		[Tooltip("The key to test")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public KeyCode key;
	}
}
