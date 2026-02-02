using System;
using Entities.NonDbModels;

namespace Entities.DataTransferObjects
{
	public class AddSourceDto
	{
		public string Name { get; set; }

	}

    public class UpdateSourceDto
    {
        public string Name { get; set; }

    }

    public class GetSourceDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public bool IsActive {get; set;}
        
    }

    public class AddItemSourceDto
    {
        //public string ItemId { get; set; }
        public string SourceId { get; set; }

    }

    public class GetItemSourceDto
    {
        public string SourceId { get; set; }

    }

    public class AddItemPackageSourceDto
    {
        //public string ItemPackageId { get; set; }
        public string SourceId { get; set; }

    }

    public class GetItemPackageSourceDto
    {
        public string SourceId { get; set; }

    }
    public class GetItemParentSourceDto
    {
        public string SourceId { get; set; }

    }

    public class GetItemClassSourceDto
    {
        public string SourceId { get; set; }

    }


}

