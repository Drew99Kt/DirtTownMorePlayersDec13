DIRT TOWN MORE PLAYERS v2.1.1 (December 13 fix)
===============================================
Based on v2.1.0 by PSYCHOdk1, which is based on the original by PSYCHO.
This copy was updated (not by them) so it works with the December 13 2026
Dirt Town update. It is not an official PSYCHOdk1 release.

Lets you play Dirt Town with up to 8 players instead of 4.
Unofficial: not made by or affiliated with the Dirt Town developers.

EVERYONE needs this running for 5-8 players: the host AND every friend who
joins. Since the December 10 update, Dirt Town also checks the 4-player limit
on the joining side and turns players 5-8 away without it.

Source code of v2.1.0 it is based on:
https://github.com/PSYCHOdk1/DirtTownMorePlayers


WHY THIS VERSION?
The original mod was shared as an exe only, and a program that changes
another program's memory can look suspicious when you can't see inside it.
The main purpose of this version is to make the mod less suspicious: the full
source code is public, and every release is built from it by GitHub, so you
can see exactly what it does. It also works with the December 2026 update.


HOW TO USE
1. Close the old DirtTownMorePlayers.exe if it's still open.
2. Double-click DirtTownMorePlayers.exe. Nothing to install.
3. Leave the app open (minimised is fine).
4. Start Dirt Town and host or join a game like normal. Friends who join
   do the same steps on their PC.

Pick how many players (4 to 8) with the buttons in the app. Your choice is
remembered.

It doesn't change any game files. Close the app and restart the game and
everything is back to normal.


"WINDOWS PROTECTED YOUR PC"
Windows shows this blue box for any program that isn't code-signed and that
few people have downloaded yet. It is not a virus warning. If you got this
file from the GitHub Releases page you can click "More info", then
"Run anyway". If you'd rather not, the GitHub page explains how to check the
file or build it yourself from the source code.


WHAT IT DOES
While it's open, it changes single numbers in the running dirttown.exe: the
host's player limit, the joining side's two limit checks (the host's welcome
and the player roster), and the numbers shown in the matching log and
"session is full" messages. Seven bytes in all.
It does not change files, need administrator rights, or touch any other
program.

Its only internet use: when it opens, it asks GitHub which version of this
mod is newest. If there's a newer one, a link to the download page appears.
It never downloads or installs anything by itself.


GAME UPDATES
It finds the code to change by searching, not by fixed addresses, so it works
with Dirt Town 0.1.0, the December 2026 updates (including December 13) and
should keep working
through small updates. If an update changes things too much, it says
"Dirt Town was updated" and leaves the game alone.


CREDITS
The original Dirt Town More Players mod (v1.x) was made and uploaded by
PSYCHO. Version 2.0 is based on it, and all credit for the original idea
goes to them. Version 2.0 is made and maintained by PSYCHOdk1, a different
person despite the similar name.

Version 2.0 was made with the help of AI (Claude, by Anthropic), used to
analyse the original mod and the game update, write the updated code, and set
up the build and release. It was checked against the December 2026 game build
before release.


COMMAND LINE (optional)
  DirtTownMorePlayers.exe --status            show what the running game allows
  DirtTownMorePlayers.exe --apply 8           set the limit once, then exit
  DirtTownMorePlayers.exe --scan dirttown.exe check a game exe without running it
  DirtTownMorePlayers.exe --check-update      ask GitHub if a newer version is out
