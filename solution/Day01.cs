using System.Runtime.InteropServices.Marshalling;

class Day01 : IDayCommand
{
  public string Execute()
  {
    var lines = new FileReader(01).Read();
    var ids = lines.Select(int.Parse).ToList();

    var containers = ids.GroupBy(l => l).ToDictionary(k => k.Key, k => k.Count());

    var top3 = containers.OrderByDescending(k => k.Value).Take(3);
    var bottom3 = containers.OrderBy(k => k.Value).Take(3);

    var top3Mult = top3.Aggregate(1, (result, next)=>  next.Key * result );
    var bottom3Mult = bottom3.Aggregate(1, (result, next)=>  next.Key * result );

    return $"""
               The top 3 is: {top3Mult} 
               The new password is: {bottom3Mult}
            """;
  }
}