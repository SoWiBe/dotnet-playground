namespace Dotnet.Playground.Collections.ListExploration;

public class Program
{
    private static List<int> _initial = new List<int>(10);

    public static void WorkWithList()
    {
        for (var i = 0; i < 20; i++)
        {
            _initial.Add(i);
            Console.WriteLine($"Add: {i} \nCount: {_initial.Count} \nCapacity: {_initial.Capacity}");
        }

        _initial.Capacity = 40;
        _initial.Insert(22, 1); // error, because value couldnt be more than list.count
    }

    public class Part : IEquatable<Part>
    {
        public string PartName { get; set; }
        public int PartId { get; set; }

        public override string ToString()
        {
            return $"$Id: {PartId}";
        }
        public bool Equals(Part? other)
        {
            if (other is null) return false;
            return (this.PartId.Equals(other.PartId));
        }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((Part)obj);
        }

        public override int GetHashCode()
        {
            return PartId;
        }
    }
}