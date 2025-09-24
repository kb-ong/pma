namespace Micro.Service.Message.Integration
{
    /// <summary>
    /// The enum of different types of bonus available in the system.
    /// </summary>
    public enum MemberBonusType
    {
        /// <summary>
        /// The type of bonus given to Member before fulfilling the requirement but will lock wallet.
        /// </summary>
        /// <remarks>This also known as Old Bonus.</remarks>
        PreBonus = 1,
        /// <summary>
        /// The type of bonus given to Member after fulfilling the requirement.
        /// </summary>
        /// <remarks>This also known as New Bonus.</remarks>
        PostBonus,
        /// <summary>
        /// The type of bonus given to Member manually via Adjustment module.
        /// </summary>
        ManualBonus
    }
}
