using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x0200041B RID: 1051
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Stores the GameObject tag. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetTag : Action
	{
		// Token: 0x060043B1 RID: 17329 RVA: 0x001B7EF7 File Offset: 0x001B60F7
		public virtual TaskStatus nnf()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).tag;
			return TaskStatus.Success;
		}

		// Token: 0x060043B2 RID: 17330 RVA: 0x001B7F1B File Offset: 0x001B611B
		public virtual void kds()
		{
			this.targetGameObject = null;
			this.storeValue = a.yeh();
		}

		// Token: 0x060043B4 RID: 17332 RVA: 0x001B7F34 File Offset: 0x001B6134
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = a.s();
		}

		// Token: 0x060043B5 RID: 17333 RVA: 0x001B7EF7 File Offset: 0x001B60F7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).tag;
			return TaskStatus.Success;
		}

		// Token: 0x060043B6 RID: 17334 RVA: 0x001B7EF7 File Offset: 0x001B60F7
		public virtual TaskStatus glz()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).tag;
			return TaskStatus.Success;
		}

		// Token: 0x0400149D RID: 5277
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400149E RID: 5278
		[Tooltip("Active state of the GameObject")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString storeValue;
	}
}
