namespace ExamBicycle.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Stock_Items_import
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public int Наименование_товара { get; set; }

        public int Размер_рамы { get; set; }

        public int Количество_доступное_для_заказа { get; set; }

        public virtual Products_import Products_import { get; set; }

        public virtual Sizes_import Sizes_import { get; set; }
    }
}
