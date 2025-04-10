using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.Models
{
    public class Contact
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("contact_user_id")]
        public int ContactUserId { get; set; }

        public Contact(int userId, int contactUserId)
        {
            UserId = userId;
            ContactUserId = contactUserId;
        }
    }
}
