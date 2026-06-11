#:property TargetFramework=net10.0-windows
#:property PublishAot=false
#:package System.Security.Cryptography.ProtectedData@10.0.0

Product[] products=[
    new("Visual Studio Express 2012 for Windows Phone", new Guid("77550D6B-6352-4E77-9DA3-537419DF564B"), "04937"),
    new("Visual Studio Professional 2012", new Guid("77550D6B-6352-4E77-9DA3-537419DF564B"), "04938"),
    new("Visual Studio Ultimate 2012", new Guid("77550D6B-6352-4E77-9DA3-537419DF564B"), "04940"),
    new("Visual Studio Premium 2012", new Guid("77550D6B-6352-4E77-9DA3-537419DF564B"), "04941"),
    new("Visual Studio Test Professional 2012", new Guid("77550D6B-6352-4E77-9DA3-537419DF564B"), "04942"),
    new("Visual Studio Express 2012 for Windows Desktop", new Guid("77550D6B-6352-4E77-9DA3-537419DF564B"), "05695"),

    new("Visual Studio 2013 Professional", new Guid("E79B3F9C-6543-4897-BBA5-5BFB0A02BB5C"), "06177"),
    new("Visual Studio 2013 Ultimate", new Guid("E79B3F9C-6543-4897-BBA5-5BFB0A02BB5C"), "06181"),

    new("Visual Studio 2015 Enterprise", new Guid("4D8CFBCB-2F6A-4AD2-BABF-10E28F6F2C8F"), "07060"),
    new("Visual Studio 2015 Professional", new Guid("4D8CFBCB-2F6A-4AD2-BABF-10E28F6F2C8F"), "07062"),

    new("Visual Studio 2017 Enterprise", new Guid("5C505A59-E312-4B89-9508-E162F8150517"), "08860"),
    new("Visual Studio 2017 Professional", new Guid("5C505A59-E312-4B89-9508-E162F8150517"), "08862"),
    new("Visual Studio 2017 Test Professional", new Guid("5C505A59-E312-4B89-9508-E162F8150517"), "08866"),

    new("Visual Studio 2019 Enterprise", new Guid("41717607-F34E-432C-A138-A3CFD7E25CDA"), "09260"),
    new("Visual Studio 2019 Professional", new Guid("41717607-F34E-432C-A138-A3CFD7E25CDA"), "09262"),

    new("Visual Studio 2022 Enterprise", new Guid("1299B4B9-DFCC-476D-98F0-F65A2B46C96D"), "09660"),
    new("Visual Studio 2022 Professional", new Guid("1299B4B9-DFCC-476D-98F0-F65A2B46C96D"), "09662"),

    new("Visual Studio 2026 Enterprise Insider", new Guid("0EB1B2EC-090C-4540-B219-F529C658360C"), "09760"),
    new("Visual Studio 2026 Professional Insider", new Guid("0EB1B2EC-090C-4540-B219-F529C658360C"), "09762"),

    new("Visual Studio 2026 Enterprise", new Guid("97372B8F-5B80-4DA7-8476-FF55D6368CBD"), "09860"),
    new("Visual Studio 2026 Professional", new Guid("97372B8F-5B80-4DA7-8476-FF55D6368CBD"), "09862"),
];

foreach (var product in products){
    ExtractLicense(product);
}

static void ExtractLicense(Product product){
    var encrypted = Registry.GetValue($@"HKEY_CLASSES_ROOT\Licenses\{product.Guid}\{product.Mpc}", "", null);

    if(encrypted is not byte[] encryptedBytes)
        return;

    try{
        var secret = ProtectedData.Unprotect(encryptedBytes, optionalEntropy: null, DataProtectionScope.CurrentUser);
        var value = Encoding.Unicode.GetString(secret);

        foreach(var segment in value.Split('\0', StringSplitOptions.RemoveEmptyEntries)){
            Debug.WriteLine($"sub: {segment}");

            var match = Regex.Match(segment, @"\w{5}-\w{5}-\w{5}-\w{5}-\w{5}");
            if(match.Success)
                Console.WriteLine($"Found key for {product.Name}: {match.Value}");
        }
    }catch(CryptographicException){}
}

internal readonly record struct Product(string Name, Guid Guid, string Mpc)