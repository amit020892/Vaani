# Solution Architecture

## Boundaries
    Blazor UI
      Search / Voice / Results / Permissions / Settings
                         |
    Application use cases
      Interpret -> Search -> Rank -> Resolve -> PrepareDial
                         |
    Domain models              Application ports
      ParsedRequest              IRequestInterpreter
      PersonCandidate            IPersonSearch
      PhoneNumberCandidate       IContactRepository
      PersonGroup                ICallHistoryRepository
      MatchScore                 ISpeechInput
      DialDecision               IPermissionService
                                 IDialerLauncher
                                 IUserPreferences
                         |
    Android adapters
      Contacts Provider | CallLog | Speech recognizer
      ACTION_DIAL        | Permissions | Lifecycle

Domain and application code must not reference Android namespaces, MAUI UI types, or Blazor components.

## Suggested folders
    src/Vaani/
      Components/{Layout,Search,Results,Permissions,Settings,Shared}
      Application/{Requests,Search,Dialing}
      Domain/{Contacts,Calls,Matching,Requests}
      Platforms/Android/{Permissions,Contacts,CallHistory,Speech,Dialer}
      Services/{Contracts,Implementations}
      Models/
      Resources/
      wwwroot/

Keep the current single MAUI project initially; extract folders and namespaces without premature project splitting.

## Core models
- PersonCandidate: stable contact ID/lookup key, display name, optional organization, source.
- PhoneNumberCandidate: original dial string, normalized comparison key, label, person identity, optional history metadata.
- CallHistoryEntry: number, cached name, timestamp, call type, only necessary metadata.
- ParsedRequest: original input, normalized query, language, intent, optional person query and temporal hints.
- SearchOutcome: Success, NoMatches, PermissionRequired, PermissionDenied, ProviderUnavailable, InvalidQuery, Cancelled, Failure.
- PersonGroup: one person plus deduplicated phone candidates.
- DialDecision: RequiresPersonChoice, RequiresNumberChoice, ReadyForConfirmation, CannotDial.

Never represent every error as an empty list.

## Service contracts
Prefer narrow async contracts: IRequestInterpreter, IPersonSearch, IContactRepository, ICallHistoryRepository, ISpeechInput, IPermissionService, IDialerLauncher, IUserPreferences. Use CancellationToken, typed outcomes, and safe error codes.

## Search flow
1. Validate and classify intent.
2. Normalize Unicode, whitespace, punctuation, script, and command phrases.
3. Search contacts for person requests.
4. Query call history only when requested/needed.
5. Join history numbers to contacts using normalized numbers and stable IDs where possible.
6. Group by person; deduplicate numbers while preserving labels.
7. Score exact name, token, transliteration, alias, number, and recency separately.
8. Keep close candidates; do not force a winner.
9. Decide person choice, number choice, or confirmation.
10. Wait for explicit user action before dialing.

## Android and runtime
Use minimal provider projections and bounded queries; close cursors promptly. Default to ACTION_DIAL. Speech must be user-initiated, visible, foreground, and cancellable. Stop listening on completion, cancel, error, navigation, and lifecycle transitions. Do not retain cursors, Activities, or WebView references in singleton services.

## Diagnostics
Log operational categories, durations, result counts, and error codes only. Do not log raw transcripts, contact names, phone numbers, or call history.
