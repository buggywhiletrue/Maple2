[CmdletBinding()]
param(
    [string]$ServerRoot = 'C:\MS2Private\Server',
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^[0-9a-fA-F]{40}$')]
    [string]$ExpectedCommit
)

$ErrorActionPreference = 'Stop'
if (-not (Test-Path -LiteralPath (Join-Path $ServerRoot 'Maple2.sln') -PathType Leaf)) {
    throw 'The server solution was not found. Check -ServerRoot.'
}

function Invoke-Checked {
    param([string]$Program, [string[]]$Arguments)
    & $Program @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$Program failed with exit code $LASTEXITCODE."
    }
}

$ServerRoot = (Resolve-Path -LiteralPath $ServerRoot).Path
$testRoot = Join-Path (Split-Path -Parent $ServerRoot) "Server-GuildNameTest-$($ExpectedCommit.Substring(0, 12))"
if (Test-Path -LiteralPath $testRoot) {
    throw "Test directory already exists: $testRoot"
}

$repo = 'https://github.com/KMS2-Buggy/Server.git'
Invoke-Checked git @('clone', '--no-checkout', '--single-branch', '--branch', 'test/korean-guild-names', $repo, $testRoot)
Invoke-Checked git @('-C', $testRoot, 'merge-base', '--is-ancestor', $ExpectedCommit, 'refs/remotes/origin/test/korean-guild-names')
Invoke-Checked git @('-C', $testRoot, 'checkout', '--detach', $ExpectedCommit)
Invoke-Checked git @('-C', $testRoot, 'submodule', 'update', '--init', '--recursive')
Invoke-Checked dotnet @('build', (Join-Path $testRoot 'Maple2.sln'), '-c', 'Release', '--nologo')

Write-Host "Built guild test commit $ExpectedCommit in $testRoot"
