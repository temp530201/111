using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x0200041E RID: 1054
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Activates/Deactivates the GameObject. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetActive : Action
	{
		// Token: 0x060043C9 RID: 17353 RVA: 0x001B8271 File Offset: 0x001B6471
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			base.GetDefaultGameObject(this.targetGameObject.Value).SetActive(this.active.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060043CB RID: 17355 RVA: 0x001B8295 File Offset: 0x001B6495
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.active = false;
		}

		// Token: 0x060043CC RID: 17356 RVA: 0x001B8295 File Offset: 0x001B6495
		public virtual void hto()
		{
			this.targetGameObject = null;
			this.active = false;
		}

		// Token: 0x040014A6 RID: 5286
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040014A7 RID: 5287
		[Tooltip("Active state of the GameObject")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool active;
	}
}
