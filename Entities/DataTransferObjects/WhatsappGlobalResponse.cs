using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Entities.DataTransferObjects
{
    public class WhatsappResponse<T>
    {
        public T Data { get; set; }
        
        [JsonConverter(typeof(FlexibleErrorListConverter))]
        public List<WhatsappErrorItemModel> Errors { get; set; }

        public WhatsappResponse()
        {
            Errors = new List<WhatsappErrorItemModel>();
        }

        public static WhatsappResponse<T> Fail(string errorMessage)
        {
            return new WhatsappResponse<T>()
            {
                Errors = new List<WhatsappErrorItemModel>()
                {
                    new WhatsappErrorItemModel()
                    {
                        Key = "Failed",
                        ErrorMessages = errorMessage
                    }
                }
            };
        }
        public static WhatsappResponse<T> Success(T data, string message)
        {
            return new WhatsappResponse<T> { Data = data };
        }
    }

    public class WhatsappErrorItemModel
    {
        public string Key { get; set; }
        public string ErrorMessages { get; set; }
        //public List<string> ErrorMessages { get; set; }
    }


    public class FlexibleErrorListConverter : JsonConverter<List<WhatsappErrorItemModel>>
{
    public override List<WhatsappErrorItemModel> ReadJson(JsonReader reader, Type objectType, List<WhatsappErrorItemModel> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        var errors = new List<WhatsappErrorItemModel>();
        
        if (reader.TokenType == JsonToken.StartObject)
        {
            var errorObject = JObject.Load(reader);
            foreach (var property in errorObject.Properties())
            {
                errors.Add(new WhatsappErrorItemModel
                {
                    Key= property.Name,
                    ErrorMessages = property.Value.ToString()
                });
            }
        }
        else if (reader.TokenType == JsonToken.StartArray)
        {
            errors = serializer.Deserialize<List<WhatsappErrorItemModel>>(reader);
        }
        
        return errors;
    }

    public override void WriteJson(JsonWriter writer, List<WhatsappErrorItemModel> value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}
}


