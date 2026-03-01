using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x0200041F RID: 1055
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Sets the GameObject tag. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetTag : Action
	{
		// Token: 0x060043CD RID: 17357 RVA: 0x001B82AA File Offset: 0x001B64AA
		public virtual TaskStatus ntt()
		{
			base.GetDefaultGameObject(this.targetGameObject.Value).tag = this.tag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060043CE RID: 17358 RVA: 0x001B82CE File Offset: 0x001B64CE
		public virtual void kqx()
		{
			this.targetGameObject = null;
			this.tag = a.yel();
		}

		// Token: 0x060043D0 RID: 17360 RVA: 0x001B82E7 File Offset: 0x001B64E7
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.tag = a.s();
		}

		// Token: 0x060043D1 RID: 17361 RVA: 0x001B82AA File Offset: 0x001B64AA
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			base.GetDefaultGameObject(this.targetGameObject.Value).tag = this.tag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040014A8 RID: 5288
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014A9 RID: 5289
		[Tooltip("The GameObject tag")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString tag;
	}
}
