# Bike Fit Stack and Reach

Compare handlebar coordinates for alternative stems, spacer heights, and frame geometry.

![Sample run from Bike Fit Stack and Reach](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Use millimetres from the bottom bracket. Angles are measured from horizontal, positive upward. Spacers are a vertical offset in this simplified geometric model. The closest setup minimizes Euclidean distance from the target.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.

## Report field `offsets`

Signed reach and stack offsets from target for each setup, rounded to two decimals. Positive means longer or higher.

Every JSON object must have unique field names, including nested records.
