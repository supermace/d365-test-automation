*** Settings ***
Library    Browser
Library    Collections
Library    OperatingSystem

*** Variables ***
${D365_URL}     %{D365_URL}
${BROWSER}      chromium
${HEADLESS}     ${TRUE}

*** Keywords ***
Open D365 With Saved Session
    [Documentation]    Opens D365 CE using pre-authenticated storage state (auth/state.json).
    ...                Run Playwright auth setup before using this keyword.
    New Browser    browser=${BROWSER}    headless=${HEADLESS}
    New Context    storageState=${EXECDIR}/../d365-ui-tests/auth/state.json
    New Page       ${D365_URL}
    Wait For D365 To Load

Wait For D365 To Load
    [Documentation]    Waits for the D365 UCI shell to be fully rendered.
    Wait For Elements State    [data-id="entity-header-content"]    visible    timeout=30s

Navigate To New Case
    Go To    ${D365_URL}/main.aspx?etn=incident&pagetype=entityrecord
    Wait For D365 To Load

Fill Case Title
    [Arguments]    ${title}
    Fill Text      [data-id='title.fieldControl-text-box-text']    ${title}

Select Case Priority
    [Arguments]    ${priority_label}
    Select Options By    [data-id='prioritycode.fieldControl-option-set-select']
    ...    label    ${priority_label}

Save Case Record
    Click    [aria-label='Save']
    Wait For D365 To Load

Get Record ID From URL
    ${url}=           Get Url
    ${match}=         Get Regexp Matches    ${url}    id=([0-9a-f\\-]{36})    1
    Should Not Be Empty    ${match}    Record ID not found in URL after save
    RETURN    ${match}[0]

Dismiss BPF Dialog If Present
    ${visible}=    Run Keyword And Return Status
    ...    Wait For Elements State    [data-id="BPFSwitcherDialog"]    visible    timeout=3s
    IF    ${visible}
        Click    [data-id="BPFSwitcherDialog"] button
    END
