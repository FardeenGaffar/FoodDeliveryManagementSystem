Khabar Bari | Windows Forms | .NET Framework 4.8
Open KhabarBari.sln in Visual Studio 2022. For step-by-step instructions see START_HERE_BN.txt.
Build from source on Windows 10/11 with .NET Framework 4.8 and winsqlite3.dll.
Keep the config, art and SQL files with the executable. F5 builds your edited source separately.

The project uses standard Forms, component fields, InitializeComponent, embedded resources
and named event handlers. UI logic updates data, availability and the demo map marker.
The order screens use designer-editable grids and detail panels. BrowseForm uses six
reusable cards per page. To change global branding edit KhabarBari\Theme.ini and rebuild.
The palette is applied when each form loads.

Local demo accounts on first launch (password Bari1234)
Customer   customer@khabarbari.test
Restaurant shop1@khabarbari.test   (select the matching shop in the list)
Rider      rider1@khabarbari.test
Admin      admin@khabarbari.test
Existing credentials remain in effect on upgrades. Use the account TXT template only
with Admin > Accounts. Avoid storing passwords in TXT. This is a classroom demo.
Admin removals are reversible via Archive. Only delivered orders can be archived.

OPTIONAL SQL SERVER
Use a NEW empty database for this app. Do not load older KhabarBari SQL scripts.
If SQL Server LocalDB is installed, connect to (localdb)\MSSQLLocalDB in SSMS
or SQL Server Object Explorer. Run this once in master:
CREATE DATABASE KhabarBariDemo;
In KhabarBari\App.config change the SqlServer setting to
<add key="SqlServer" value="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=KhabarBariDemo;Integrated Security=True;" />
Use your instance
name if different. Start one copy first with permission to create tables.
The app runs SQLServer.sql automatically, then seeds accounts. Do not execute
the schema manually. Leave the setting blank to switch back to SQLite.
Switching databases does not copy existing orders. SQL Server was not runtime tested.