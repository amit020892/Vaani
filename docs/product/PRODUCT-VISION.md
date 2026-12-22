# Vaani — Product Vision

## Vision
Make calling people as effortless as expressing an intention. Users should not need to open Contacts, remember which label contains a number, scroll duplicates, or inspect recent calls manually. Vaani accepts typed or spoken requests in English and Hindi, finds relevant local numbers, and guides the user safely. It is Siri-inspired in interaction, but must respect Android permission and background-execution rules.

## Primary journey
1. Open Vaani and type or speak.
2. Review the interpreted request and correct it if needed.
3. Search contacts; query call history only when recency/history is requested and permission is granted.
4. Group results by person.
5. Ask which person when names collide.
6. Ask which number when a person has several numbers.
7. Show a confirmation/review card.
8. Open Android's dialer; show a recoverable error if handoff fails.

## Example requests
| Intent | English | Hindi |
|---|---|---|
| Find person | Call Rahul; Find Priya | राहुल को कॉल करो; प्रिया का नंबर दिखाओ |
| Recent number | Call the number I used for Priya last time | प्रिया को पिछली बार वाले नंबर पर फोन करो |
| Show history | Show recent calls | मेरी हाल की कॉल दिखाओ |
| Show numbers | Show Rahul's numbers | राहुल के सारे नंबर दिखाओ |
| Correction | No, the other Amit | नहीं, दूसरे अमित को |
| Cancel | Cancel; Stop | रद्द करो; बंद करो |

Showing history must never initiate a call.

## Result behavior
- **One person, one number:** show name, label, number and supported recency hint; require a deliberate Dial action.
- **One person, several numbers:** one person card with unique Mobile/Home/Work/Other number options; show last-used context only if call history supports it.
- **Several people with the same name:** separate person cards; use only real available clues (organization/account/masked number); ask which one.
- **No/uncertain match:** offer edit/retry or a literal number; never guess.

## Text and voice
Text is first-class and requires no microphone permission. Voice is push-to-talk with visible listening/stop state. Support English (India), Hindi (India), and later mixed-language input. Keep transcript in the current session only. Speech failure must not disable text search.

## Reusable UI components
Build typed, presentation-only components: SearchComposer, VoiceInputButton, InterpretationCard, PersonResultCard, PhoneNumberOption, AmbiguousPeopleList, PermissionExplainer, EmptyState, InlineError, CallConfirmation, PrivacySettingsPanel. Components receive models and callbacks; Android access remains in services.

## Non-goals for first release
Always-on wake word, cloud address-book sync, replacing the phone app, automatic fuzzy-match calling, recording conversations, and contact editing.

## Success measures
Text works without microphone permission; Hindi and English identify equivalent contacts; ambiguity always asks; search alone never calls; permission denial never breaks the app; microphone is off while idle.
