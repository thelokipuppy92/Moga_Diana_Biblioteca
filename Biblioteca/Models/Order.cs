using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Biblioteca.Models;

public class Order   // n-n CU date proprii
{
    public int OrderID { get; set; }
    public int CustomerID { get; set; }
    public int BookID { get; set; }

    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; }

    [ValidateNever]
    public Customer Customer { get; set; } = null!;

    [ValidateNever]
    public Book Book { get; set; } = null!;
}
