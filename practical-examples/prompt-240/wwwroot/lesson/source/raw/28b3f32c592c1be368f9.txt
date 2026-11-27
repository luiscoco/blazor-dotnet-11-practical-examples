dotnet publish -c Release
# Deploy bin/Release/net11.0/publish/wwwroot atomically to your HTTPS static host.
# For a subpath, adjust the base href and manifest scope before publishing.
