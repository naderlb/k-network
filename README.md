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

## Download

**Ready to use:** Download `KNetwork.exe` from the [Releases](https://github.com/naderlb/k-network/releases) page.

**Requirements:** Windows 10/11 with .NET Framework 4.8 installed.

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

## Contributing

Found a bug or want to add a feature? Feel free to submit issues and pull requests.

## License

This project is open source under the MIT License.

## Author

**Nader Barakat**  
Website: [https://www.naderb.org](https://www.naderb.org)

## Known Issues

- Some network operations require administrator privileges
- Firewall settings may block certain tests
- Trace route tests can take a while to complete