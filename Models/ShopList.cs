using SQLite;
using SQLiteNetExtensions.Attributes;
using System.Collections.Generic;

namespace karina_serbanicaLab7.Models
{
    public class ShopList
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        [MaxLength(250), Unique]
        public string Description { get; set; }

        public DateTime Date { get; set; }

        [OneToMany]
        public List<ListProduct> ListProducts { get; set; }
    }
}