using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x02000416 RID: 1046
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Destorys the specified GameObject immediately. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class DestroyImmediate : Action
	{
		// Token: 0x0600438F RID: 17295 RVA: 0x001B7CF1 File Offset: 0x001B5EF1
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			global::UnityEngine.Object.DestroyImmediate(base.GetDefaultGameObject(this.targetGameObject.Value));
			return TaskStatus.Success;
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x001B7D0A File Offset: 0x001B5F0A
		public virtual void kzz()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004392 RID: 17298 RVA: 0x001B7D0A File Offset: 0x001B5F0A
		public virtual void kh()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004393 RID: 17299 RVA: 0x001B7CF1 File Offset: 0x001B5EF1
		public virtual TaskStatus khe()
		{
			global::UnityEngine.Object.DestroyImmediate(base.GetDefaultGameObject(this.targetGameObject.Value));
			return TaskStatus.Success;
		}

		// Token: 0x06004394 RID: 17300 RVA: 0x001B7D0A File Offset: 0x001B5F0A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x001B7D0A File Offset: 0x001B5F0A
		public virtual void bmx()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004396 RID: 17302 RVA: 0x001B7D0A File Offset: 0x001B5F0A
		public virtual void gdi()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04001492 RID: 5266
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;
	}
}
