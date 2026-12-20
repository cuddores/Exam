namespace ExamBicycle.AppModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Order_Items
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public int Заказ { get; set; }

        public int Товар { get; set; }

        public int Размер_рамы { get; set; }

        public int Количество { get; set; }

        public int Цена_за_единицу { get; set; }

        public virtual Orders_import Orders_import { get; set; }

        public virtual Products_import Products_import { get; set; }

        public virtual Sizes_import Sizes_import { get; set; }
    }
}
