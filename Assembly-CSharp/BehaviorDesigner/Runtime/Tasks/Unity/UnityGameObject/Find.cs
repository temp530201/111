using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject
{
	// Token: 0x02000417 RID: 1047
	[TaskCategory("Unity/GameObject")]
	[TaskDescription("Finds a GameObject by name. Returns success if an object is found.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Find : Action
	{
		// Token: 0x06004397 RID: 17303 RVA: 0x001B7D13 File Offset: 0x001B5F13
		public virtual TaskStatus irv()
		{
			this.storeValue.Value = GameObject.Find(this.gameObjectName.Value);
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06004398 RID: 17304 RVA: 0x001B7D46 File Offset: 0x001B5F46
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.gameObjectName = null;
			this.storeValue = null;
		}

		// Token: 0x0600439A RID: 17306 RVA: 0x001B7D13 File Offset: 0x001B5F13
		public virtual TaskStatus bwa()
		{
			this.storeValue.Value = GameObject.Find(this.gameObjectName.Value);
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600439B RID: 17307 RVA: 0x001B7D13 File Offset: 0x001B5F13
		public virtual TaskStatus hbi()
		{
			this.storeValue.Value = GameObject.Find(this.gameObjectName.Value);
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600439C RID: 17308 RVA: 0x001B7D13 File Offset: 0x001B5F13
		public virtual TaskStatus fym()
		{
			this.storeValue.Value = GameObject.Find(this.gameObjectName.Value);
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x0600439D RID: 17309 RVA: 0x001B7D13 File Offset: 0x001B5F13
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value = GameObject.Find(this.gameObjectName.Value);
			if (!(this.storeValue.Value != null))
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x04001493 RID: 5267
		[Tooltip("The GameObject name to find")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString gameObjectName;

		// Token: 0x04001494 RID: 5268
		[Tooltip("The object found by name")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject storeValue;
	}
}
