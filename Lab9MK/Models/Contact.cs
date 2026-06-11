using System;
using System.Collections.Generic;

namespace Lab9MK.Models;

public partial class Contact
{
    public Contact(string name, string phone)
    {
        Name = name;
        Phone = phone;
    }

    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Phone { get; set; } = null!;
}
