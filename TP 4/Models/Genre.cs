using System;

namespace TP.Models;

public class Genre
{
    public int Id {get;set;}
    public String? Name{set;get;}=string.Empty;
    public ICollection<Movie> ? Movies {get;set;}=new List<Movie>();
}
