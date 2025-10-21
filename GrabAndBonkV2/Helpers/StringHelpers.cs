namespace GrabAndBonkV2.Helpers
{
    public class StringHelpers
    {
        public static string RemovePrefix(string? propertyName)
        {
            if (propertyName.StartsWith("Weapon", StringComparison.InvariantCultureIgnoreCase))
            {
                // removew weapon string if its there
                string name = propertyName.Substring("Weapon".Length);
                propertyName = name;
            }
            else if (propertyName.StartsWith("Tome", StringComparison.InvariantCultureIgnoreCase))
            {
                // removew tome string if its there
                string name = propertyName.Substring("Tome".Length);
                propertyName = name;
            }

            return propertyName;
        }
    }
}
