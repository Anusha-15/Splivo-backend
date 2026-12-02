using System;
using System.Collections.Generic;
using System.Text;

namespace Splivo.Module.Dtos.Register
{
    public class RegisterResponseDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool EmailConfirmed { get; set; }
    }
}
