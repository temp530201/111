using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x02000412 RID: 1042
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Returns Success if the GameObject is active in the hierarchy, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class ActiveSelf : Conditional
	{
		// Token: 0x06004373 RID: 17267 RVA: 0x001B7AE3 File Offset: 0x001B5CE3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).activeSelf)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004375 RID: 17269 RVA: 0x001B7AE3 File Offset: 0x001B5CE3
		public virtual TaskStatus cjt()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).activeSelf)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004376 RID: 17270 RVA: 0x001B7B00 File Offset: 0x001B5D00
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004377 RID: 17271 RVA: 0x001B7AE3 File Offset: 0x001B5CE3
		public virtual TaskStatus flu()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).activeSelf)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004378 RID: 17272 RVA: 0x001B7AE3 File Offset: 0x001B5CE3
		public virtual TaskStatus gbr()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).activeSelf)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0400148B RID: 5259
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;
	}
}
