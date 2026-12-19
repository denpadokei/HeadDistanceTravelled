using HeadDistanceTravelled.Databases.Interfaces;
using HeadDistanceTravelled.Jsons;

namespace HeadDistanceTravelled.Databases
{
    internal class BeatmapCharacteristicText : IIdEntity
    {
        public int ID { get; set; }
        public HDTBeatmapCharacteristic BeatmapCharacteristicEnumValue { get; set; }
        public string Key { get; set; }
        public string DisplayName { get; set; }
    }
}
