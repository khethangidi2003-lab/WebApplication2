using System.Collections.Generic;

namespace WebApplication2.Models
{
    public class SearchResults
    {
        public string Query { get; set; } = string.Empty;
        public List<Book> Books { get; set; } = new List<Book>();
        public List<Member> Members { get; set; } = new List<Member>();
        public string Message { get; set; } = string.Empty;
    }
}