namespace ExamBicycle.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Products_import
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Products_import()
        {
            Order_Items = new HashSet<Order_Items>();
            Stock_Items_import = new HashSet<Stock_Items_import>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public int Категория { get; set; }

        public int Назначение { get; set; }

        [StringLength(50)]
        public string Изображение { get; set; }

        [Required]
        [StringLength(50)]
        public string Наименование_товара { get; set; }

        public int Производство { get; set; }

        [Required]
        [StringLength(100)]
        public string Описание { get; set; }

        public int Цена { get; set; }

        public virtual Categories Categories { get; set; }

        public virtual Manufacter Manufacter { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Order_Items> Order_Items { get; set; }

        public virtual Purpose Purpose { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Stock_Items_import> Stock_Items_import { get; set; }

    }
}
