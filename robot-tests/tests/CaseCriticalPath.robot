*** Settings ***
Resource       ../resources/D365Keywords.resource
Suite Setup    Open D365 With Saved Session
Suite Teardown    Close Browser
Test Tags      critical    ui    case

*** Test Cases ***
Create High Priority Case Successfully
    [Documentation]    Verify user can create a high-priority case end-to-end.
    [Tags]    P1    smoke
    Navigate To New Case
    Dismiss BPF Dialog If Present
    Fill Case Title       [TEST] Robot Framework smoke case
    Select Case Priority  High
    Save Case Record
    ${id}=    Get Record ID From URL
    Log    Case created with ID: ${id}

Case Without Title Shows Validation Error
    [Documentation]    Verify that saving without title fails with required field error.
    [Tags]    P1    validation
    Navigate To New Case
    Dismiss BPF Dialog If Present
    Save Case Record
    Wait For Elements State    [data-id='notificationWrapper']    visible    timeout=10s
    ${msg}=    Get Text    [data-id='notificationWrapper']
    Should Contain    ${msg}    required
