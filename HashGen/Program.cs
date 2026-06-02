var hash = BCrypt.Net.BCrypt.HashPassword("Admin123", 12);
Console.WriteLine(hash);
Console.WriteLine("Verificacion: " + BCrypt.Net.BCrypt.Verify("Admin123", hash));