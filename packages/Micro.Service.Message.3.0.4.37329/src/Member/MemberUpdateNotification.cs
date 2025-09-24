using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Member
{
	public class MemberUpdateNotification : Message
	{
		#region Properties

		/// <summary>
		/// Gets or sets the unique code of the Member.
		/// </summary>
		public string MemberCode { get; set; }

		/// <summary>
		/// Gets or sets the currency of the Member.
		/// </summary>
		public string Currency { get; set; }

		/// <summary>
		/// Gets or sets the last updated date of the Member's related data.
		/// </summary>
		public DateTime LastUpdatedDate { get; set; }

		/// <summary>
		/// Gets or sets the type of the data updated.
		/// </summary>
		public string EventType { get; set; }

		#endregion

		#region Constructor

		/// <summary>
		/// Initialize a new instance of <see cref="MemberUpdateNotification"/>.
		/// </summary>
		public MemberUpdateNotification()
		{
			LastUpdatedDate = DateTime.Now;
			MemberCode = Currency = EventType = string.Empty;
		}

		#endregion
	}
}
