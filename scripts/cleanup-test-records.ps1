<#
.SYNOPSIS
    Deletes orphaned Dataverse [TEST] records older than 24 hours.

.DESCRIPTION
    Runs nightly in the Azure DevOps pipeline to remove test records that were
    not cleaned up (e.g. due to test failures during ApiTestBase.DisposeAsync).

    GDPR compliance: ensures synthetic test data does not accumulate in the
    TEST environment. Must never be run against UAT or PROD environments.

.PARAMETER D365Url
    Dataverse organisation URL, e.g. https://yourorg.crm4.dynamics.com

.PARAMETER AccessToken
    Bearer token for the Dataverse Web API. Obtain via service principal.

.EXAMPLE
    .\cleanup-test-records.ps1 -D365Url $env:D365_URL -AccessToken $token
#>

param(
    [Parameter(Mandatory=$true)] [string] $D365Url,
    [Parameter(Mandatory=$true)] [string] $AccessToken
)

$headers = @{
    Authorization    = "Bearer $AccessToken"
    'OData-MaxVersion' = '4.0'
    'OData-Version'    = '4.0'
    Accept           = 'application/json'
}

$cutoff = (Get-Date).AddHours(-24).ToUniversalTime().ToString('yyyy-MM-ddTHH:mm:ssZ')

# Entities to clean up — extend this list as needed
$entities = @(
    @{ name = 'incidents';    idField = 'incidentid';    titleField = 'title' },
    @{ name = 'contacts';     idField = 'contactid';     titleField = 'fullname' },
    @{ name = 'accounts';     idField = 'accountid';     titleField = 'name' },
    @{ name = 'appointments'; idField = 'activityid';    titleField = 'subject' },
    @{ name = 'tasks';        idField = 'activityid';    titleField = 'subject' }
)

$totalDeleted = 0

foreach ($entity in $entities) {
    $url = "$D365Url/api/data/v9.2/$($entity.name)" +
           "?`$filter=startswith($($entity.titleField),'[TEST]') and createdon lt $cutoff" +
           "&`$select=$($entity.idField),$($entity.titleField)"

    try {
        $response = Invoke-RestMethod -Uri $url -Headers $headers -Method Get
        $records  = $response.value

        Write-Host "[$($entity.name)] Found $($records.Count) orphaned [TEST] records to delete."

        foreach ($record in $records) {
            $deleteUrl = "$D365Url/api/data/v9.2/$($entity.name)($($record.$($entity.idField)))"
            try {
                Invoke-RestMethod -Uri $deleteUrl -Headers $headers -Method Delete
                Write-Host "  Deleted: $($record.$($entity.titleField))"
                $totalDeleted++
            }
            catch {
                Write-Warning "  Could not delete $($record.$($entity.idField)): $_"
            }
        }
    }
    catch {
        Write-Warning "[$($entity.name)] Query failed: $_"
    }
}

Write-Host "`nCleanup complete. Total records deleted: $totalDeleted"
