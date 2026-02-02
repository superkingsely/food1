using Entities.DataTransferObjects;

namespace Entities.ViewModel
{
    public class SalesByItemModel
    {
        public ReportResult<ToReturnItemReportDto, ItemReportFilterDto> SalesByItem { get; set; }

        public SalesByItemModel(ReportResult<ToReturnItemReportDto, ItemReportFilterDto> salesByItem)
        {
            SalesByItem = salesByItem;
        }
    }
}