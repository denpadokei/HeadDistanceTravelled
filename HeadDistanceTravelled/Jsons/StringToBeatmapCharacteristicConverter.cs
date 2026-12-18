using HeadDistanceTravelled.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace HeadDistanceTravelled.Jsons
{
    public class StringToBeatmapCharacteristicConverter : StringEnumConverter
    {
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null) {
                writer.WriteNull();
                return;
            }

            Enum @enum = (Enum)value;
            string text = @enum.ToString("G");
            if (char.IsNumber(text[0]) || text[0] == '-') {
                writer.WriteValue(value);
                return;
            }
            string value2 = @enum.GetDescription();
            if (value2 == null) {
                writer.WriteNull();
            }
            else {
                writer.WriteValue(value2);
            }
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String) {
                var text = reader.Value?.ToString();
                if (string.IsNullOrEmpty(text)) {
                    return null;
                }
                if (EnumUtl.TryGetEnumValueUserDescription<HDTBeatmapCharacteristic>(text, out var val)) {
                    return val;
                }
                if (EnumUtl.TryGetEnumValue<HDTBeatmapCharacteristic>(text, out val)) {
                    return val;
                }
                return null;
            }
            if (reader.TokenType == JsonToken.Integer) {
                try {
                    int intValue = Convert.ToInt32(reader.Value);
                    if (Enum.IsDefined(typeof(HDTBeatmapCharacteristic), intValue)) {
                        return (HDTBeatmapCharacteristic)intValue;
                    }
                }
                catch (Exception) {
                    return null;
                }
                return null;
            }
            return null;
        }
    }
}
