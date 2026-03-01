using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003C5 RID: 965
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Gets the maximum acceleration of an agent as it follows a path, given in units / sec^2.. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetAcceleration : Action
	{
		// Token: 0x06004116 RID: 16662 RVA: 0x001B25E8 File Offset: 0x001B07E8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.navMeshAgent.acceleration;
			return TaskStatus.Success;
		}

		// Token: 0x06004117 RID: 16663 RVA: 0x001B261C File Offset: 0x001B081C
		public virtual void dop()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004118 RID: 16664 RVA: 0x001B265C File Offset: 0x001B085C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0600411A RID: 16666 RVA: 0x001B2678 File Offset: 0x001B0878
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600411B RID: 16667 RVA: 0x001B26B8 File Offset: 0x001B08B8
		public virtual void hc()
		{
			this.targetGameObject = null;
			this.storeValue = -5704f;
		}

		// Token: 0x0600411C RID: 16668 RVA: 0x001B26D1 File Offset: 0x001B08D1
		public virtual TaskStatus ic()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybc());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.navMeshAgent.acceleration;
			return TaskStatus.Success;
		}

		// Token: 0x0600411D RID: 16669 RVA: 0x001B2704 File Offset: 0x001B0904
		public virtual void orv()
		{
			this.targetGameObject = null;
			this.storeValue = -4643f;
		}

		// Token: 0x0600411E RID: 16670 RVA: 0x001B271D File Offset: 0x001B091D
		public virtual TaskStatus nyv()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybd());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.navMeshAgent.acceleration;
			return TaskStatus.Success;
		}

		// Token: 0x04001391 RID: 5009
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001392 RID: 5010
		[SharedRequired]
		[Tooltip("The NavMeshAgent acceleration")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001393 RID: 5011
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x04001394 RID: 5012
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
