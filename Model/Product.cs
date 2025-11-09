using System.ComponentModel.DataAnnotations;
namespace asp.netcorewithangular.Model
{
    public class Product
    {
        [Key]
        public int Id { get; set; }        
        public required string ProductName { get; set; }     

        public required int productprice { get; set; }

        public required string Description { get; set; }

        public int? Rating { get; set; }

        public bool status { get; set; }
    }
}
