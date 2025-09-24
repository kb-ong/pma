using System;
using System.ComponentModel.DataAnnotations;

namespace Micro.Service.Message
{
    public abstract class Message
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTimeOffset DateTimeCreated { get; set; }

        protected Message()
        {
            Id = Guid.NewGuid();
            DateTimeCreated = DateTimeOffset.Now;
        }
    }
}
