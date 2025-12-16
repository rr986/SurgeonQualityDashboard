namespace C3.Core;

/// <summary>
/// Base class for all view models
/// </summary>
public abstract partial class BaseViewModel
{
    /// <summary>
    /// Unique view model identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Compares all properties of two objects
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public override bool Equals(object? obj)
    {
        if (obj == null || obj.GetType() != GetType())
        {
            return false;
        }

        // Compare all properties
        foreach (var property in GetType().GetProperties())
        {
            var value1 = property.GetValue(this);
            var value2 = property.GetValue(obj);

            // Return false the first time an inequality is found
            if (!Equals(value1, value2))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Generates a hash code based on all properties
    /// </summary>
    /// <returns></returns>
    public override int GetHashCode()
    {
        // Start with a prime number
        var hash = 19;      // Use 101 here for bigger data sets
        var propHash = 23;  // Use 211 here for bigger data sets

        // Combine hash codes of all properties
        foreach (var property in GetType().GetProperties())
        {
            // Get value of property
            var value = property.GetValue(this);

            // Combine hash codes
            hash = hash * propHash + (value?.GetHashCode() ?? 0);
        }
        return hash;
    }
}