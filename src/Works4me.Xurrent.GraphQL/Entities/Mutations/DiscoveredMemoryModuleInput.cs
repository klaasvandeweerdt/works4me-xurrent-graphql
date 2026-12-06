using System.Numerics;
using Works4me.Xurrent.GraphQL.Attributes;

namespace Works4me.Xurrent.GraphQL.Mutations
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/discoveredmemorymoduleinput/">DiscoveredMemoryModuleInput</see> in Xurrent.
    /// </summary>
    public sealed class DiscoveredMemoryModuleInput : PropertyChangeSet
    {
        private string? _bank;
        private string? _slot;
        private BigInteger? _sizeBytes;
        private long? _speedMts;
        private string? _memoryType;
        private string? _manufacturer;
        private string? _partNumber;
        private string? _serialNumber;
        private string? _source;
        private string? _sourceID;

        /// <summary>
        /// The bank the slot belongs to, such as <c>P0 CHANNEL A</c>. Hosts that repeat a slot name in each memory channel tell their modules apart by it.
        /// </summary>
        [XurrentField("bank")]
        public string? Bank
        {
            get => _bank;
            set => _bank = Set("bank", value);
        }

        /// <summary>
        /// The slot the module is fitted in, such as <c>DIMM_A1</c>. With the bank, the key memory modules are reconciled by. A module without a slot is matched by serial number, then sourceID; send soldered memory as one entry without them.
        /// </summary>
        [XurrentField("slot")]
        public string? Slot
        {
            get => _slot;
            set => _slot = Set("slot", value);
        }

        /// <summary>
        /// Size of the module in bytes.
        /// </summary>
        [XurrentField("sizeBytes")]
        public BigInteger? SizeBytes
        {
            get => _sizeBytes;
            set => _sizeBytes = Set("sizeBytes", value);
        }

        /// <summary>
        /// Data rate of the module in megatransfers per second.
        /// </summary>
        [XurrentField("speedMts")]
        public long? SpeedMts
        {
            get => _speedMts;
            set => _speedMts = Set("speedMts", value);
        }

        /// <summary>
        /// Memory technology, such as <c>DDR4</c>.
        /// </summary>
        [XurrentField("memoryType")]
        public string? MemoryType
        {
            get => _memoryType;
            set => _memoryType = Set("memoryType", value);
        }

        /// <summary>
        /// Module manufacturer.
        /// </summary>
        [XurrentField("manufacturer")]
        public string? Manufacturer
        {
            get => _manufacturer;
            set => _manufacturer = Set("manufacturer", value);
        }

        /// <summary>
        /// Manufacturer part number of the module.
        /// </summary>
        [XurrentField("partNumber")]
        public string? PartNumber
        {
            get => _partNumber;
            set => _partNumber = Set("partNumber", value);
        }

        /// <summary>
        /// Module serial number.
        /// </summary>
        [XurrentField("serialNumber")]
        public string? SerialNumber
        {
            get => _serialNumber;
            set => _serialNumber = Set("serialNumber", value);
        }

        /// <summary>
        /// Identifier of the discovery source reporting this memory module.
        /// </summary>
        [XurrentField("source")]
        public string? Source
        {
            get => _source;
            set => _source = Set("source", value);
        }

        /// <summary>
        /// External identifier for this memory module as known to the discovery source.
        /// </summary>
        [XurrentField("sourceID")]
        public string? SourceID
        {
            get => _sourceID;
            set => _sourceID = Set("sourceID", value);
        }
    }
}
