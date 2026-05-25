using System;

namespace ReactorHmi.Models;

public sealed class User
{
    public long Id { get; set; }
    public string Username { get; set; } = "";
    public UserRole Role { get; set; }
    public bool Enabled { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
