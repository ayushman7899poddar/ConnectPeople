using System.Runtime.InteropServices;

namespace ConnectPeople.Entity
{
    public class User
    {
        public int Id {get; set;}
        public string? Name {get; set;}
        public string? Phone {get; set;}
        public string? Email {get; set;}
                public bool? IsDeleted {get; set;}
    }
}