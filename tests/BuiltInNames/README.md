# Test: built-in function names (BuiltInNames.Localize)

Runs the **built** Core DLL on two command lists and prints what it decides:

- an English Alibre: a real `commands.txt` from an English Alibre 29 (`%APPDATA%\Koch Engineering\Koch3DconnexionKeys\commands.txt`)
- a German Alibre: made up from what a German Alibre 29 showed (2026-12-22) - the built-in commands in German,
  a few sketch commands left in English (Chamfer, Fillet, Mirror), one command id in a second spelling (Copy)

Expected: English list -> renamed 0 (with "enu", and with the setting not readable); German list -> all 10 renamed (with "deu", and not readable).

    dotnet build -c Release <Core build args>     (Source/Core)
    cd tests/BuiltInNames
    dotnet restore --source /tmp/emptyfeed
    dotnet run --no-restore -- <path to commands.txt>

Run it before every build that touches BuiltInNames.vb.
