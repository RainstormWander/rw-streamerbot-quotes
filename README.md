# Basic quote management system for Streamer.bot
## Functionalities

- Add a new quote with `!quote add <quotee username> <quote text content>` 
- Return a random quote with `!quote misc`
- Find a quote by ID with `!quote find <id>`

Adding quotes is locked to moderators; anyone can use the other two commands.

If you only want the Streamer.bot quote system, you only need the *quote-management.cs* file. The rest of the repository is a separate project (C#, HTML, CSS, JS) that generates a website for the quote collection.

## Usage

You'll need to create your quotes file manually before you start using the quote system; the script will not create the file for you and will crash if the file doesn't exist. 

1. Create your *quotes-custom.json* file (or whatever you'd like to title it).
- To create a .json file, enable file name extensions in File Explorer (View → Show → File name extensions), then create a Notepad file and change the extension from .txt to .json.
- When you first create your .json file, it must contain an empty array (i.e. just a set of square brackets): []
2. Paste the contents of *quote-management.cs* into the 'Execute Code' sub-action.
3. Replace this value in *quote-management.cs* with the path to your own file.
```csharp
const string pathToQuotesDocumentGlobal = @"C:\Users\RainstormWander\source\repos\rw-streamerbot-quotes\quotes-custom.json";
```

- **Command:** !quote
- **Trigger:** Core > Commands > Command Triggered
- **Sub-actions:**
  - Add Twitch Broadcaster Information
  - Twitch > User > Get User Information for Target (user login: %broadcastUserName%)
  - Execute Code (quote-management.cs)

## Quote Collection

If you're looking for our community quote collection: https://rainstormwander.github.io/rw-streamerbot-quotes/
