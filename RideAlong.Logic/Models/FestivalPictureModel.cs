using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAlong.Logic.Models
{
    [Table("festivals_pictures")]
    public class FestivalPictureModel
    {
        [Column("id")]
        public int id { get; set; }
        [Column("festival_id")]
        public int festival_id { get; set; }
        [Column("picture")]
        public string picture { get; set; }
    }
}
