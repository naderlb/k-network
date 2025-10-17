# K-Network

A Windows desktop application for network diagnostics and monitoring. Built with .NET Framework 4.8, this tool helps IT professionals and network administrators troubleshoot connectivity issues quickly and efficiently.

## What it does

K-Network runs eight different network diagnostic tests to help you understand what's happening with your network connection:

**Basic Tests:**
- Ping - Tests basic connectivity to servers
- Trace Route - Shows the path your data takes through the network
- DNS Check - Verifies your DNS settings are working
- Proxy Check - Detects if you're using a proxy server

**Advanced Tests:**
- Connectivity - Comprehensive network analysis including IP configuration, gateways, DHCP settings, and displays your hosts file and ipconfig output
- TCP Ping - Tests if specific ports are open on target servers
- STUN Test - Finds your public IP address and detects NAT type
- MTU Test - Determines the maximum packet size for your connection

**Interface:**
- Clean, professional Windows interface
- Real-time log display showing test progress
- Easy-to-use buttons for running individual tests or all tests at once
- Stop button to cancel long-running tests
- Automatic log file creation for sharing results

## Requirements

- Windows 10 or 11
- .NET Framework 4.8 ([Download here](https://dotnet.microsoft.com/download/dotnet-framework/net48))
- Administrator privileges recommended for some network operations

## Getting Started

1. Download the latest release
2. Extract the ZIP file anywhere on your computer
3. Run KNetwork.exe

The application will start with default test targets (Google DNS, Cloudflare DNS, and naderb.org). You can modify these targets through the Edit menu if needed.

To run tests:
- Click "Start All Tests" to run everything at once
- Or click individual test buttons for specific diagnostics
- Use the Stop button to cancel running tests
- Results appear in real-time in the log window

## Configuration

The application uses a simple XML file (`config.xml`) to define which servers to test against. You can edit this file directly or use the built-in configuration editor in the Edit menu.

Default targets include:
- Google DNS (8.8.8.8)
- Cloudflare DNS (1.1.1.1) 
- naderb.org

## Building from Source

If you want to compile the source code yourself:

**Requirements:**
- Visual Studio 2019/2022 or .NET Framework 4.8 Developer Pack
- Git

**Steps:**
```bash
git clone https://github.com/yourusername/k-network.git
cd k-network
dotnet build KNetwork.sln --configuration Release
```

The compiled executable will be in `KNetwork\bin\Release\KNetwork.exe`

## How to Use

**Running Tests:**
- Click "Start All Tests" to run all diagnostics at once
- Or click individual test buttons for specific checks
- Use the Stop button to cancel long-running tests
- Results appear in real-time in the log window

**Logs:**
- All test results are displayed in the main window
- Logs are automatically saved to files in the Logs folder
- Use "Clear Log" to clear the display and log files
- Use "Open Logs" to access the log files for sharing

## Project Structure

```
K-Network/
├── KNetwork.sln              # Visual Studio solution
├── KNetwork/                 # Main project folder
│   ├── MainForm.cs           # Main application window
│   ├── Services/             # Network diagnostic services
│   ├── Configuration/        # Settings management
│   └── Properties/           # Project properties
├── config.xml               # Default configuration
└── README.md                # This file
```

## Contributing

Feel free to submit issues and pull requests. For major changes, please open an issue first to discuss what you'd like to change.

## License

This project is open source under the MIT License.

## Author

**Nader Barakat**  
Website: [naderb.org](https://www.naderb.org)

## Known Issues

- Some network operations require administrator privileges
- Firewall settings may block certain tests
- Trace route tests can take a while to complete