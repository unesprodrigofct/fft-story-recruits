param([string]$Repository = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
function Assert-That([bool]$Condition, [string]$Message) {
    if (-not $Condition) { throw "FAIL: $Message" }
}
$expected = @(
    @('royal-radiance', 'Royal Radiance', 359, 15, 5),
    @('crowns-grace', "Crown's Grace", 360, 3, 6),
    @('regal-rebirth', 'Regal Rebirth', 361, 6, 9)
)
$definitions = @()
foreach ($item in $expected) {
    $path = Join-Path $Repository "data/ovelia/abilities/$($item[0]).json"
    Assert-That (Test-Path $path) "Missing approved ability definition: $($item[0])"
    $ability = Get-Content -Raw $path | ConvertFrom-Json
    Assert-That ($ability.Name -ceq $item[1]) "Wrong display name: $($item[0])"
    Assert-That ($ability.Id -eq $item[2]) "Wrong experimental slot"
    Assert-That ($ability.Like -eq $item[3]) "Wrong source effect"
    Assert-That ($ability.Action.CT -eq $item[4]) "Wrong variant-only CT"
    Assert-That (@($ability.Action.PSObject.Properties).Count -eq 1) "Only CT may differ from source"
    Assert-That ($ability.Experimental -eq $true) "Unsafe slot reuse must be marked experimental"
    Assert-That (-not [string]::IsNullOrWhiteSpace($ability.Description)) "Missing original description"
    $definitions += $ability
}
Assert-That (@($definitions.Id | Select-Object -Unique).Count -eq 3) 'Variant action IDs must be distinct'
Assert-That (@(Get-ChildItem (Join-Path $Repository 'data/ovelia/abilities') -Filter '*.json').Count -eq 3) 'Unexpected extra ability overrides'
$command = Get-Content -Raw (Join-Path $Repository 'data/ovelia/princess-command.json') | ConvertFrom-Json
Assert-That ($command.Job -eq 12 -and $command.Command -eq 36) 'Princess-only command route'
Assert-That (($command.Preserve -join ',') -ceq '212,167') 'Preserve native Princess abilities in order'
Assert-That (($command.Append -join ',') -ceq '359,360,361') 'Append all three distinct actions'
Assert-That ($command.AcceptedCollision.Command -eq 225) 'Do not conceal the Piracy collision'
Assert-That (($command.AcceptedCollision.Abilities -join ',') -ceq '359,360,361') 'Collision scope is explicit'
Write-Output 'PASS: 3 experimental abilities; source effects/CT directives; Princess-only linkage; accepted Piracy collision'
