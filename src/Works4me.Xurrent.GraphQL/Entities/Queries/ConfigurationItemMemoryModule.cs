using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using Works4me.Xurrent.GraphQL.Attributes;
using Works4me.Xurrent.GraphQL.Builders;

namespace Works4me.Xurrent.GraphQL
{
    /// <summary>
    /// Represent a <see href="https://developer.xurrent.com/graphql/object/configurationitemmemorymodule/">ConfigurationItemMemoryModule</see> in Xurrent.
    /// </summary>
    [DebuggerDisplay("{Id}")]
    [XurrentEntity("ConfigurationItemMemoryModule")]
    public sealed class ConfigurationItemMemoryModule : IDataItem, IHasLifeCycleState, INode
    {
        /// <summary>
        /// The bank the slot belongs to, such as <c>P0 CHANNEL A</c>.
        /// </summary>
        [XurrentField("bank")]
        public string? Bank { get; internal set; }

        /// <summary>
        /// The configuration item that hosts this memory module.
        /// </summary>
        [XurrentField("ci")]
        public ConfigurationItem? Ci { get; internal set; }

        /// <summary>
        /// Unique identifier of the object.
        /// </summary>
        [XurrentField("id", IsDefaultQueryProperty = true)]
        public string Id { get; internal set; } = string.Empty;

        /// <summary>
        /// Current state of the record.
        /// </summary>
        [XurrentField("lifeCycleState")]
        public LifeCycleState? LifeCycleState { get; internal set; }

        /// <summary>
        /// The module manufacturer.
        /// </summary>
        [XurrentField("manufacturer")]
        public string? Manufacturer { get; internal set; }

        /// <summary>
        /// The memory technology, such as <c>DDR4</c>.
        /// </summary>
        [XurrentField("memoryType")]
        public string? MemoryType { get; internal set; }

        /// <summary>
        /// The manufacturer part number of the module.
        /// </summary>
        [XurrentField("partNumber")]
        public string? PartNumber { get; internal set; }

        /// <summary>
        /// The module serial number.
        /// </summary>
        [XurrentField("serialNumber")]
        public string? SerialNumber { get; internal set; }

        /// <summary>
        /// The size of the module in bytes.
        /// </summary>
        [XurrentField("sizeBytes")]
        public BigInteger? SizeBytes { get; internal set; }

        /// <summary>
        /// The slot the module is fitted in, such as <c>DIMM_A1</c>. Empty when the host reports no slot, as for soldered memory.
        /// </summary>
        [XurrentField("slot")]
        public string? Slot { get; internal set; }

        /// <summary>
        /// Identifier of the discovery source that reported this memory module.
        /// </summary>
        [XurrentField("source")]
        public string? Source { get; internal set; }

        /// <summary>
        /// External identifier for this memory module as known to the discovery source.
        /// </summary>
        [XurrentField("sourceID")]
        public string? SourceID { get; internal set; }

        /// <summary>
        /// The data rate of the module in megatransfers per second.
        /// </summary>
        [XurrentField("speedMts")]
        public long? SpeedMts { get; internal set; }

        /// <summary>
        /// <br>Returns a key used internally for merging paged or partial data responses within a <see cref="DataCollection{T}"/>.</br>
        /// <br>This key is not guaranteed to be unique outside the context of merging and should not be relied upon as a business identifier.</br>
        /// </summary>
        string IDataItem.GetMergeKey()
        {
            return Id;
        }

        /// <summary>
        /// <br>Merges connection data from the specified <paramref name="data"/> item into the current item.</br>
        /// <br>This method is intended for consolidating partial or paged results received from multiple responses.</br>
        /// </summary>
        /// <param name="data">The <see cref="IDataItem"/> instance whose connection data should be merged into the current item.</param>
        void IDataItem.MergeConnectionData(IDataItem data)
        {
        }

        /// <summary>
        /// <br>Returns an enumerable collection of <see cref="ExecutionPageInfo"/> objects describing the pagination state for this item and its children at the specified depth.</br>
        /// <br>This is used to track paging information when working with nested or related data collections.</br>
        /// </summary>
        /// <param name="depth">The maximum recursion depth for retrieving page information.</param>
        IEnumerable<ExecutionPageInfo> IDataItem.GetPageInfo(int depth)
        {
            return Enumerable.Empty<ExecutionPageInfo>();
        }
    }
}
