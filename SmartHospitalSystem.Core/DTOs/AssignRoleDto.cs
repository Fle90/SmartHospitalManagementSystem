using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospitalSystem.Core.DTOs
{
    /// <summary>
    /// DTO used to assign a role to a specific user.
    /// </summary>
    public class AssignRoleDto
    {
        /// <summary>
        /// Identifier of the user to receive the role.
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Name of the role to assign (e.g., "Admin", "Doctor").
        /// </summary>
        public string RoleName { get; set; }
    }
}
