namespace ERPLib.DTOs.Sales.BookingList
{
    public class BookingListDto
    {
        public string? Accdesc { get; set; }

        public string? UnitName { get; set; }

        public DateOnly BookingDate { get; set; }

        public decimal Qty { get; set; }

        public string? Customername { get; set; }

        public string? BookingNotes { get; set; }

        public bool IsCancel { get; set; }

        public string? Creatusername { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}