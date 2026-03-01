using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x02000414 RID: 1044
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Returns Success if tags match, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class CompareTag : Conditional
	{
		// Token: 0x0600437F RID: 17279 RVA: 0x001B7B9C File Offset: 0x001B5D9C
		public virtual TaskStatus esc()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).CompareTag(this.tag.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004380 RID: 17280 RVA: 0x001B7BC4 File Offset: 0x001B5DC4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.tag = a.s();
		}

		// Token: 0x06004381 RID: 17281 RVA: 0x001B7BDD File Offset: 0x001B5DDD
		public virtual void dhb()
		{
			this.targetGameObject = null;
			this.tag = a.yeb();
		}

		// Token: 0x06004382 RID: 17282 RVA: 0x001B7B9C File Offset: 0x001B5D9C
		public virtual TaskStatus odz()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).CompareTag(this.tag.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004383 RID: 17283 RVA: 0x001B7B9C File Offset: 0x001B5D9C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).CompareTag(this.tag.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x001B7B9C File Offset: 0x001B5D9C
		public virtual TaskStatus nkw()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).CompareTag(this.tag.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004385 RID: 17285 RVA: 0x001B7BF6 File Offset: 0x001B5DF6
		public virtual void jki()
		{
			this.targetGameObject = null;
			this.tag = a.yec();
		}

		// Token: 0x06004386 RID: 17286 RVA: 0x001B7C0F File Offset: 0x001B5E0F
		public virtual void kmx()
		{
			this.targetGameObject = null;
			this.tag = a.yed();
		}

		// Token: 0x06004387 RID: 17287 RVA: 0x001B7B9C File Offset: 0x001B5D9C
		public virtual TaskStatus eau()
		{
			if (!base.GetDefaultGameObject(this.targetGameObject.Value).CompareTag(this.tag.Value))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004388 RID: 17288 RVA: 0x001B7C28 File Offset: 0x001B5E28
		public virtual void dtu()
		{
			this.targetGameObject = null;
			this.tag = a.yee();
		}

		// Token: 0x0400148E RID: 5262
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400148F RID: 5263
		[Tooltip("The tag to compare against")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag;
	}
}
