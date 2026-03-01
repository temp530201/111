using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003C8 RID: 968
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Gets the stop status. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetIsStopped : Action
	{
		// Token: 0x06004131 RID: 16689 RVA: 0x001B29F8 File Offset: 0x001B0BF8
		public virtual TaskStatus bdt()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybe());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.navMeshAgent.isStopped;
			return TaskStatus.Success;
		}

		// Token: 0x06004132 RID: 16690 RVA: 0x001B2A2B File Offset: 0x001B0C2B
		public virtual TaskStatus oqg()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybf());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.navMeshAgent.isStopped;
			return TaskStatus.Success;
		}

		// Token: 0x06004133 RID: 16691 RVA: 0x001B2A5E File Offset: 0x001B0C5E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.navMeshAgent.isStopped;
			return TaskStatus.Success;
		}

		// Token: 0x06004134 RID: 16692 RVA: 0x001B2A94 File Offset: 0x001B0C94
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

		// Token: 0x06004135 RID: 16693 RVA: 0x001B2AD4 File Offset: 0x001B0CD4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = null;
		}

		// Token: 0x06004137 RID: 16695 RVA: 0x001B2AD4 File Offset: 0x001B0CD4
		public virtual void cnk()
		{
			this.targetGameObject = null;
			this.storeValue = null;
		}

		// Token: 0x0400139D RID: 5021
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400139E RID: 5022
		[SharedRequired]
		[Tooltip("The stop status")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool storeValue;

		// Token: 0x0400139F RID: 5023
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013A0 RID: 5024
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
