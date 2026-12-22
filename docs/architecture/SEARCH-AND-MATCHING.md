# Search, Intent, and Matching

## Intent types
FindPerson, FindRecentNumber, ShowNumbers, ShowRecentCalls, CallNumber, Cancel, Unknown. A phrase containing “call” does not itself authorize dialing. ShowRecentCalls is read-only.

## Normalization
1. Unicode normalize (Form C); trim and collapse whitespace.
2. Normalize punctuation without deleting meaningful characters.
3. Convert Devanagari and Arabic digits into comparison variants.
4. Remove command phrases for intent parsing, not visible transcript.
5. Generate Hindi transliteration variants while preserving original script.
6. Tokenize names without losing multi-part names and initials.
7. Normalize phone numbers for comparison but retain original dial string.

Never modify saved contact names.

## Match signals
| Signal | Weight |
|---|---|
| Exact normalized full name | Very high |
| Exact token sequence | High |
| Prefix/token match | Medium-high |
| Transliteration/phonetic similarity | Medium |
| Locally available alias | Medium |
| Number suffix (only when digits supplied) | Medium |
| Recency | Context/tie-breaker, never identity proof |

Tune scores with synthetic fixtures. Recency cannot make an unrelated person a match.

## Grouping
Group contact rows by stable contact identity, not display name. Different people with the same name remain separate. Multiple numbers for one contact stay under one person card. Deduplicate equivalent numbers within that person but retain labels. Close-scoring people require a choice. Several numbers require a number choice even when one was used most recently. Do not merge call-log and contact records on weak name similarity.

## Recent number
“Last used” must derive from a timestamped call-log record. If history is unavailable, say recency cannot be determined. Distinguish last outgoing call, most recent call of any direction, and most frequently used number. Implement one precise definition first and label it accurately.

## Result policy
| State | Behavior |
|---|---|
| One person/one number | Review, then explicit Dial |
| One person/several numbers | Number chooser |
| Several people | Person chooser |
| Uncertain match | Explain uncertainty and ask |
| No match | Edit/retry; no call |
| Call-log denied | Contact-only results; no recency claim |
| Contacts denied | Explain; allow literal number |
| Provider unavailable | Distinct error and retry |
| Empty query | Ask for input; never list all contacts |

Bound provider reads, debounce text input, cancel stale searches, query only needed columns, and keep ordering deterministic.
