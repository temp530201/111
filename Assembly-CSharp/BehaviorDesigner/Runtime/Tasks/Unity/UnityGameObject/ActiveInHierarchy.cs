using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x02000411 RID: 1041
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Returns Success if the GameObject is active in the hierarchy, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ActiveInHierarchy : Conditional
	{
		// Token: 0x0600436D RID: 17261 RVA: 0x001B7ABD File Offset: 0x001B5CBD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).activeInHierarchy)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600436F RID: 17263 RVA: 0x001B7ADA File Offset: 0x001B5CDA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004370 RID: 17264 RVA: 0x001B7ABD File Offset: 0x001B5CBD
		public virtual TaskStatus meo()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).activeInHierarchy)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004371 RID: 17265 RVA: 0x001B7ADA File Offset: 0x001B5CDA
		public virtual void hrt()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004372 RID: 17266 RVA: 0x001B7ABD File Offset: 0x001B5CBD
		public virtual TaskStatus egq()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).activeInHierarchy)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0400148A RID: 5258
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;
	}
}
