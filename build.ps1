
 
try {

    # Use convention to the project name
    $projectName = dir -Directory | select -Unique parent | %{$_.Parent.Name}

    $packageFolder = "./package"
    Remove-Item -Recurse -Force "$packageFolder" -ErrorAction SilentlyContinue
    mkdir "$packageFolder"  -ErrorAction SilentlyContinue | Out-Null

    dotnet clean "./src./$($projectName).csproj"
    dotnet build -c Release "./src\$($projectName).csproj" -o "$packageFolder"

    Compress-Archive -Path "$packageFolder\$projectName.exe" -DestinationPath "./$($projectName).zip" -Force

    "Build completed"
} catch {
    Write-Error "Build Failure: $_"
    exit 1
}



