cleaned it up, fixed the rules ,added the missing features, and made the whole thing easier to run, test, and understand(hopefully).
-------
con items - werent dealt with even though the rules say they should degrade twice as fast.
So I added handling:

Conjured = loses quality twice as fast
After expiry = four times as fast
--------
backstage pass rules
The given were different from the original,updated the logic to match what was actually needed
-------
quality cap0
Changed to 40 as per rules
-----
added a reset option to set to original state
------
added a simple menu:

Show items
Run one day
Run N days
Reset
Toggle logging
Exit
----
general refactoring as we know how easy to read the original wwas haha
helper methods for item types
centralised quality changes
less duplication
clearer flow

