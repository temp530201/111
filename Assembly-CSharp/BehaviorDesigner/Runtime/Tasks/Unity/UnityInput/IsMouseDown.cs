using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityInput
{
	// Token: 0x0200040F RID: 1039
	[TaskCategory("Unity/Input")]
	[TaskDescription("Returns success when the specified mouse button is pressed.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsMouseDown : Conditional
	{
		// Token: 0x0600435D RID: 17245 RVA: 0x001B7A73 File Offset: 0x001B5C73
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!Input.GetMouseButtonDown(this.buttonIndex.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600435E RID: 17246 RVA: 0x001B7A73 File Offset: 0x001B5C73
		public virtual TaskStatus fpn()
		{
			if (!Input.GetMouseButtonDown(this.buttonIndex.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004360 RID: 17248 RVA: 0x001B7A73 File Offset: 0x001B5C73
		public virtual TaskStatus hql()
		{
			if (!Input.GetMouseButtonDown(this.buttonIndex.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004361 RID: 17249 RVA: 0x001B7A8A File Offset: 0x001B5C8A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x06004362 RID: 17250 RVA: 0x001B7A8A File Offset: 0x001B5C8A
		public virtual void mkp()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x06004363 RID: 17251 RVA: 0x001B7A8A File Offset: 0x001B5C8A
		public virtual void ipq()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x06004364 RID: 17252 RVA: 0x001B7A8A File Offset: 0x001B5C8A
		public virtual void ldn()
		{
			this.buttonIndex = 0;
		}

		// Token: 0x04001488 RID: 5256
		[Tooltip("The button index")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt buttonIndex;
	}
}
