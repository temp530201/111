using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x0200041A RID: 1050
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Returns the component of Type type if the game object has one attached, null if it doesn't. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetComponent : Action
	{
		// Token: 0x060043A9 RID: 17321 RVA: 0x001B7E59 File Offset: 0x001B6059
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.type.Value = a.s();
			this.storeValue.Value = null;
		}

		// Token: 0x060043AA RID: 17322 RVA: 0x001B7E7E File Offset: 0x001B607E
		public virtual TaskStatus dvz()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(this.type.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043AB RID: 17323 RVA: 0x001B7E7E File Offset: 0x001B607E
		public virtual TaskStatus jnd()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(this.type.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043AC RID: 17324 RVA: 0x001B7E7E File Offset: 0x001B607E
		public virtual TaskStatus lag()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(this.type.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043AD RID: 17325 RVA: 0x001B7E7E File Offset: 0x001B607E
		public virtual TaskStatus mkz()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(this.type.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043AE RID: 17326 RVA: 0x001B7EAD File Offset: 0x001B60AD
		public virtual void mev()
		{
			this.targetGameObject = null;
			this.type.Value = a.yef();
			this.storeValue.Value = null;
		}

		// Token: 0x060043AF RID: 17327 RVA: 0x001B7E7E File Offset: 0x001B607E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value = base.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(this.type.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043B0 RID: 17328 RVA: 0x001B7ED2 File Offset: 0x001B60D2
		public virtual void md()
		{
			this.targetGameObject = null;
			this.type.Value = a.yeg();
			this.storeValue.Value = null;
		}

		// Token: 0x0400149A RID: 5274
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400149B RID: 5275
		[Tooltip("The type of component")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString type;

		// Token: 0x0400149C RID: 5276
		[Tooltip("The component")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedObject storeValue;
	}
}
