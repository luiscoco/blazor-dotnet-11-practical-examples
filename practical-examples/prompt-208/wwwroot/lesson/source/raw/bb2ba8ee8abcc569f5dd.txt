param(
    [string]$BaseUrl="http://localhost:5308"
)
Invoke-WebRequest "$BaseUrl/app.css" | Select-Object StatusCode,Headers
