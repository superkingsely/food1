using System.Collections.Generic;

namespace Entities.DataTransferObjects
{
    public class UploadResponseDto
    {
        public int Success { get; set; }
        public int Fail { get; set; }
        public List<OrderUploadMessage> OrderMessages { get; set; }
    }

    public class OrderUploadMessage
    {
        public string Status { get; set; }
        public string OfflineId { get; set; }
        public List<string> Messages { get; set; }
    }

    public class UploadConsts
    {
        public const string Invalid = "Invalid";
        public const string Success = "Success";
        public const string Failed = "Failed";
    }
}
