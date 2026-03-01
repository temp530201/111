using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x02000415 RID: 1045
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Destorys the specified GameObject. Returns Success.")]
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Destroy : Action
	{
		// Token: 0x0600438A RID: 17290 RVA: 0x001B7C44 File Offset: 0x001B5E44
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (this.time == 0f)
			{
				global::UnityEngine.Object.Destroy(defaultGameObject);
			}
			else
			{
				global::UnityEngine.Object.Destroy(defaultGameObject, this.time);
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600438B RID: 17291 RVA: 0x001B7C85 File Offset: 0x001B5E85
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 0f;
		}

		// Token: 0x0600438C RID: 17292 RVA: 0x001B7C99 File Offset: 0x001B5E99
		public virtual void its()
		{
			this.targetGameObject = null;
			this.time = -9665f;
		}

		// Token: 0x0600438E RID: 17294 RVA: 0x001B7CB0 File Offset: 0x001B5EB0
		public virtual TaskStatus hfn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (this.time == -603f)
			{
				global::UnityEngine.Object.Destroy(defaultGameObject);
			}
			else
			{
				global::UnityEngine.Object.Destroy(defaultGameObject, this.time);
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001490 RID: 5264
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001491 RID: 5265
		[Tooltip("Time to destroy the GameObject in")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public float time;
	}
}
