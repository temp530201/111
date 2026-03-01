using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003D2 RID: 978
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Sets the stop status. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetIsStopped : Action
	{
		// Token: 0x06004193 RID: 16787 RVA: 0x001B37F8 File Offset: 0x001B19F8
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

		// Token: 0x06004194 RID: 16788 RVA: 0x001B3838 File Offset: 0x001B1A38
		public virtual void cmq()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004195 RID: 16789 RVA: 0x001B3838 File Offset: 0x001B1A38
		public virtual void khf()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004196 RID: 16790 RVA: 0x001B3841 File Offset: 0x001B1A41
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.isStopped = this.isStopped.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004197 RID: 16791 RVA: 0x001B3874 File Offset: 0x001B1A74
		public virtual TaskStatus nzv()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybq());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.isStopped = this.isStopped.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004198 RID: 16792 RVA: 0x001B38A7 File Offset: 0x001B1AA7
		public virtual TaskStatus jdg()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybr());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.isStopped = this.isStopped.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004199 RID: 16793 RVA: 0x001B38DA File Offset: 0x001B1ADA
		public virtual TaskStatus kof()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybs());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.isStopped = this.isStopped.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600419A RID: 16794 RVA: 0x001B390D File Offset: 0x001B1B0D
		public virtual TaskStatus ond()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybt());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.isStopped = this.isStopped.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600419B RID: 16795 RVA: 0x001B3838 File Offset: 0x001B1A38
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600419D RID: 16797 RVA: 0x001B3838 File Offset: 0x001B1A38
		public virtual void iao()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600419E RID: 16798 RVA: 0x001B3838 File Offset: 0x001B1A38
		public virtual void eqb()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040013C2 RID: 5058
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013C3 RID: 5059
		[Tooltip("The stop status")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool isStopped;

		// Token: 0x040013C4 RID: 5060
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013C5 RID: 5061
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
