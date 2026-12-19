using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarwinBoxToSapHrData.Model
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;

    public class EducationDetailsConverter : JsonConverter<List<EducationDetails>>
    {
        public override List<EducationDetails> ReadJson(JsonReader reader, Type objectType, List<EducationDetails> existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            try
            {
                if (reader.TokenType == JsonToken.String)
                {
                    var value = reader.Value.ToString();
                    if (value == "N.A")
                    {
                        // Return an empty list if the value is "N.A"
                        return new List<EducationDetails>();
                    }
                }
                else if (reader.TokenType == JsonToken.StartArray)
                {
                    // If it's a list, deserialize it normally
                    return serializer.Deserialize<List<EducationDetails>>(reader);
                }
            }
            catch (JsonReaderException ex)
            {
                // Log the error or handle it as needed
                Console.WriteLine($"Error while parsing JSON: {ex.Message}");
            }

            // Return an empty list by default if the value is not recognized or an error occurs
            return new List<EducationDetails>();
        }


        public override void WriteJson(JsonWriter writer, List<EducationDetails> value, JsonSerializer serializer)
        {
            // Write the list normally
            serializer.Serialize(writer, value);
        }
    }

}
