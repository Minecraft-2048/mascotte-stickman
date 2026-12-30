# Mascotte Stickman

![The stickman in action](apercus/demo.gif)

A stick figure that lives on your Windows desktop. He walks around, jumps onto the top of your windows, dances, fights the mouse cursor, builds block towers, glides with elytra… and you can grab him with the mouse and throw him. There are no image files: everything is drawn by code from a skeleton, which is why you can pick his colour and why he has hundreds of animations.

*[Version française](README.fr.md)*

![A few of his animations](apercus/animations.png)

**On a phone or tablet:** https://minecraft-2048.github.io/mascotte-stickman/ — gravity follows the way you hold the device.

> **Unofficial fan project.** The idea comes from the animations where a stick figure escapes from its drawing program and wreaks havoc on the desktop, Alan Becker's first of all. This project is not made or endorsed by him. Minecraft is a trademark of Mojang; this project is not affiliated with it and contains no game files.

## Install

Download `MascotteStickman.exe` from the [Releases](../../releases) and run it. Windows 10 or 11, nothing else to install.

The exe is not signed (a code-signing certificate costs money), so Windows may show "Windows protected your PC". Click *More info*, then *Run anyway*. If you would rather not trust a download: each release lists the SHA-256 of its exe, GitHub itself builds that exe from the source in this repository ([how](.github/workflows/release.yml)), and `construire.ps1` builds the same program on your own PC with the compiler that ships with Windows.

The app is in English unless Windows is in French; you can force either language in *Settings → System*.

## What he does

- **Right-click** him for the menu: colour, animations sorted by family, friends, settings, mute, start with Windows, quit.
- **Colour and head**: 16 colours or any colour you like. The head is a solid disc, except for orange, black and dark red where it is a ring; a setting forces one or the other.
- **10,608 animations**, 2,380 of them one of a kind and the rest built by combining moves: moving around (28 gaits × 46 ways to carry his arms or dress up), dances (102 arm moves × 41 leg moves, plus waltz, can-can, sirtaki, haka…), gestures (standing, sitting, kneeling, crouching, cross-legged, on one leg, on a chair or in the bath), fighting (with two- and three-hit combos), acrobatics (flips and cartwheels chained together, some in slow motion), sport, everyday life, emotions, and a few that only make sense on the edge of a window (sitting with his legs dangling, fishing). More than 550 props drawn by the program: sword, guitar, bagpipes, crown, cape, hard hat, jetpack, hoverboard, flying broom, giant spring, hamster wheel, jackhammer, ladder, house of cards, cat, sheep…
- **Mouse**: grab him, swing him, throw him. He fights the cursor when it comes close, and a fast cursor knocks him over.
- **Windows**: he jumps onto the top of your windows (plain jump, somersault or hero landing), travels with them, and falls when they close.
- **Friends**: up to six stickmen at once (right-click → *Friends* → *Add a stickman*), each with his own colour. They go and see each other on their own, even from one window to another: hello, fist bump, high five, handshake, hug, rock paper scissors, friendly duel, cheers, foot tap, the wave, a push-up contest, the "too slow!" high five, dancing together… They also applaud each other, play patty-cake, have a pushing contest, quarrel and make up, hand over a present, whisper a secret, take a selfie together, copy each other like a mirror, have a thumb war, give each other a boost, fight a slow-motion duel, hand over the baton, get scared in the dark, play leapfrog, have a snowball fight, play tug of war and tag, kiss on both cheeks, share a picnic, bring a friend round, cross swords, crown each other, try hypnosis, give a boxing lesson, arm-wrestle at a table, share an umbrella, draw each other a face, play ping-pong, settle things with water pistols, have a pillow fight, play badminton, miss a high five, shake hands for far too long, fight over the last slice of pizza, toss a frisbee, have a tickle fight, play red light, green light, build a human pyramid, have a sumo bout, pass a volleyball, tell each other a joke, bow lower and lower, play hide and seek, dance a tango, flip a coin, wake a friend who fell asleep standing up, play chess and put on a puppet show. Ninety-nine two-player animations.

![The two-player animations](apercus/duos.png)

- **Music**: when the PC plays music, he sometimes feels like dancing, and his dance follows the tempo. He only reads the output level (like the Windows volume meter); nothing is recorded.
- **Minecraft scenes**: he stacks a block tower or a staircase under his feet and jumps off, glides with elytra, saves a huge fall with a water bucket, throws an Ender pearl and teleports to it, lights TNT that blows the whole gang away, launches a firework, walks through a Nether portal; plus pickaxe, crafting table, bed, minecart, boat, slime trampoline… Creatures too, drawn by the program (they can be switched off: right-click → *Minecraft creatures*): a creeper sneaks up and blows up, a zombie and a skeleton fight him, an enderman teleports if he looks at it, a slime splits in two, then four; he rides a pig, milks a cow, shears a sheep, feeds chickens, tames a wolf with a bone, trades with a villager, hits a ghast's fireball back, breaks in a wild horse, chases a fox that stole his chicken, duels with a witch, annoys a nest of bees, is saved from a creeper by a cat, and an iron golem gives him a flower. He also enchants his sword, brews a potion of swiftness, grows an oak and chops it down. And 24 game items he can hold: golden apple, totem, trident, bell, lantern…
- **Command staff**: like in the show, the yellow stickman carries a staff topped with a command block (ask another stickman for a command and Yellow types it). He raises it, the command types itself in the air like in the game console (`/setblock ~1 ~ ~ hay_block`, `/tp @s 512 0`…), then it takes effect: place a block, teleport, call the whole gang, summon lightning or rain, levitate, run at full speed, make the house appear, summon a creeper, a villager or an iron golem… Nineteen commands.
- **Teleporting**: no "magic" teleporting. It takes a staff command, an Ender pearl or a Nether portal.
- **House and scenery**: a small block house appears near their home when they build it or go inside (the window lights up when someone is in), then goes away after a while — or stays, if you tick the setting. They also light a campfire to warm up, roast a chicken over it (and sometimes forget it: black smoke, burnt dinner), sit on a block to wait, build a snow golem, grow a tree and plant flowers. The house can be switched off (right-click → *They have a house*).
- **Block landscapes**: now and then a small landscape builds itself block by block at the foot of the screen (a flowery hill, a diamond mine he starts digging, a farm, a ruined portal, a pond he fishes in), stays a few minutes and goes away. Right-click → *Block landscapes* switches them off.
- **Special tricks** (right-click → *Special tricks*, or the *Special* tab; one checkbox each, so any of them can be switched off): he suddenly turns giant — his head almost touches the top of the screen — and stomps across it while the others run away, shrinks and scurries around, draws on the screen, splits into three, turns rainbow, turns almost invisible, floats in zero gravity, catches fire and runs around (just for fun), punches a "?" surprise block (coins rain down, or another trick pops out), glows like a neon sign, rewinds time and replays his last seconds backwards, crackles with electricity, types a line of code in a floating console and then runs it, lets everything go dark around him except a heartbeat of light, lines up dominoes and knocks them over, freezes in a block of ice, goes 8-bit, gets his own little rain cloud, powers up in a golden aura, turns into a tornado, faces a mirror whose reflection does its own thing, leaves his body as a ghost while he sleeps, glitches, floats away in a soap bubble, gets abducted by a flying saucer, dances under a disco ball, puts on a show in the spotlight, switches to video game mode, is swarmed by butterflies, fires a confetti cannon, gets a swelling head, turns rubbery, has his legs rubbed out by an eraser and drawn back by a pencil, becomes a blue hologram, gets snowed on, passes under a giant magnifying glass, grows spring legs, dodges tennis balls in slow motion, shows his bones on an X-ray screen, stars in a silent movie, turns into a stone statue with a pigeon on its head, unfolds into a paper doll chain, gets shaken in a snow globe, stands under a rain of gold coins, gets hung up in a painting. Three more are off by default because they touch your PC: opening Alan Becker's YouTube channel, lassoing the mouse cursor, shaking the window he stands on.
- **Spell checker** (off by default, right-click → *Spell checker*): when you have just typed a misspelled word, he flies to it, points at it with a pencil, and the word is replaced; the caret goes back where it was. He does not listen to the keyboard: he asks Windows for the bit of text before the caret (as a screen reader does), never reads a password field, and keeps or sends nothing. Spelling comes from the Windows spell checker, in the Windows language.
- **He writes to you**: the orange one, and only him, writes short messages on the screen with his fingertip, letter by letter and in orange: a hello when he starts, then one now and then. No sentence ever comes twice: each one is put together from who he is and what is going on (the animation he has just done, the time and the day, his friends, the music, the windows he can climb), and everything he has written is remembered in `paroles-dites.txt`. The sentences are built by the program, with no network. They can instead come from a language model (Settings → Special → *His messages come from*): Claude, with your own Anthropic API key (environment variable `ANTHROPIC_API_KEY`, or a file `cle-anthropic.txt` in `%LOCALAPPDATA%\MascotteStickman`), or a model running on your own PC with Ollama. He then thinks for a moment while the model answers. The model receives his short instruction, the time and day, the name of his last animation, how many stickmen and windows there are (never their titles), whether music is playing, and his last twelve sentences: nothing from your screen, nothing you type. With Claude, each message is a paid API call on your own account; the default model is `claude-opus-5-5`, and a file `modele-claude.txt` can name another one.
- **Skip YouTube ads** (off by default, right-click → *Skip YouTube ads*): when YouTube shows its own *Skip Ad* button, a stickman flies to it and presses it. Nothing is blocked or hidden: it is the button YouTube offers, pressed as soon as it appears. It also works while you do something else in another window: the keyboard and mouse go straight back to the window you were in, so a key pressed at that moment does not land on the video. He reads the button names of YouTube pages in your browser windows, as a screen reader would, and nothing else. Limit: a YouTube window that is completely hidden behind others, minimised, or in a background tab is no longer updated by the browser for such tools, so the button is only pressed once a part of the page shows again.
- **Prank mode** (off by default): now and then he jumps onto a window, walks to its X and presses it. It is a real click on the X: a program with unsaved work still asks for confirmation, but a game or a video closes at once. He spares the window you are using (configurable), warns you with a speech bubble, and grabbing him with the mouse stops him.
- **Sounds**: 14 sound effects computed by the program, no audio files. Volume and sound families are adjustable, and there is a **mute** switch in the menu.
- **Settings**: a tabbed window with about 100 settings and one checkbox per animation.

## Minecraft textures

Blocks and items in the Minecraft scenes are drawn with the real game textures, pixel for pixel, **if Minecraft (Java Edition) is installed on the PC**: the program reads them straight from the game (the `.jar` of the most recent version, in `.minecraft\versions`). Nothing is copied into the exe or into this repository.

Without Minecraft, or if you untick *Real Minecraft textures* (Settings → Appearance), blocks are drawn by the program and items become simple shapes.

## On Android: a live wallpaper

On an Android phone or tablet (Android 7 or later), the stickmen can live **on the real home screen, behind your icons**: they walk above the bottom bar, dance, do flips, play sports. It is a live wallpaper, not an app you have to keep open.

<img src="apercus/android.png" alt="Stickmen standing above the dock of a phone home screen (simulated view)" width="270">

*(Simulated view, drawn on a PC by the same engine as the app.)*

1. On the phone, download **`MascotteStickman.apk`** from the [latest release](https://github.com/Minecraft-2048/mascotte-stickman/releases/latest) and open it. Android asks you to allow your browser to install apps; it may also say that it does not know this developer, because the app does not come from the Play Store.
2. Open *Mascotte Stickman*, tap **Set as wallpaper**, then confirm in Android's preview.
3. Back in the app: how many stickmen (one to six), **the height of the ground** (raise it until they stand just above your bottom row of icons), their size, and the picture behind them. A live wallpaper replaces your wallpaper, so to keep yours, pick the same picture with *Choose a background picture*.

- **Touch**: tap a stickman for a random animation (a bubble tells you its name); tap anywhere else and the nearest one walks or runs there. Swiping between pages does not disturb them.
- **No permission** is asked. The picture you choose is copied inside the app and sent nowhere. They are only drawn while the home screen is showing.
- 9,798 of the animations of the Windows version (no Minecraft scenes, props, sounds or two-player animations). Not on iPhone: iOS lets no app draw on the home screen.
- This first version was built and checked on a PC (its engine is run there, see `android/essai`), not yet tried on many phones: if it misbehaves on yours, please open an issue.

## Phone and tablet version, in the browser
**https://minecraft-2048.github.io/mascotte-stickman/**

It is a web page (the `docs/` folder) where the stickman lives inside the screen. It installs like an app and then **works offline**: tap *Install* (Android, or Chrome/Edge on a computer); on iPhone and iPad tap Share, then *Add to Home Screen*.

- **Gravity follows the device**: he stands on whichever edge of the screen is down. Tilt or flip the device and he slides, loses his footing and falls to the new side. A good shake sends him flying. (On iPhone and iPad, tap *Tilt* first to allow the sensor.)
- **Touch**: grab him and throw him, tap him for a random animation, tap elsewhere to send him there.
- **Buttons**: colour, one more or one fewer stickman (up to six), and on a computer a button that turns gravity a quarter turn.
- **Like a home screen**: *Wallpaper* shows a mock home screen, and they stand at the foot of its dock, in front of the icons. *My screen* lets you pick a screenshot of your own home screen instead (it stays in your browser). A web page cannot draw over the real home screen of a phone: for that, see the Android live wallpaper above.
- It reuses the animations of the Windows version (exported by `MascotteStickman.exe --web docs`), without the Minecraft scenes, the props, the sounds or the two-player animations.

To try it on your own PC: `python -m http.server --directory docs`, then open `http://localhost:8000`.

## Command line

```
MascotteStickman.exe --jouer "Salto avant"
MascotteStickman.exe --jouer "Tour de blocs"
MascotteStickman.exe --jouer "@amis 3"
MascotteStickman.exe --jouer "@duo Check"
MascotteStickman.exe --planches folder
```

`--jouer` talks to the stickman that is already running: an animation name (the internal names are French in both languages), or a command (`@amis N`, `@duo name`, `@musique`, `@fenetre`, `@reglages`, `@couleur RRGGBB`). `--planches` writes contact sheets: every animation in eight frames (`--planches folder duos` for the two-player ones, `--planches folder "rugby|harp"` for the names containing one of these words). `--noms file` lists every name with its English translation. `--paroles file` writes sample sentences of the orange one, to proofread them.

His settings live in `%LOCALAPPDATA%\MascotteStickman`.

## Build

```
powershell -ExecutionPolicy Bypass -File construire.ps1
```

The script uses the C# compiler that ships with Windows (.NET Framework 4): nothing to install. The code and its comments are written in French.

The Android live wallpaper has its own script, which needs the Android SDK (`platforms;android-34`, `build-tools;34.0.0`) and a JDK, but no Gradle:

```
powershell -ExecutionPolicy Bypass -File android\construire.ps1
```

It takes the animations from the Windows version (`MascotteStickman.exe --android android\assets\animations.bin`), compiles `android/src` and signs `android\MascotteStickman.apk` with a key it creates on first run in `%LOCALAPPDATA%\MascotteStickman\android` (keep it: Android only updates an app signed with the same key). `android/essai/Essai.java` runs the same engine on a PC and writes a contact sheet, to check it without a phone.

To publish a version: give it a number in `src/Stickman.cs`, add a section with that number to [CHANGELOG.md](CHANGELOG.md), build the exe and then the apk, commit, and push a tag with the same number (`git tag v1.19.0`, then `git push origin main v1.19.0`). GitHub builds the exe, checks that the number is the same everywhere and publishes the release; if one number does not match, nothing is published.
- `src/Stickman.cs`: the engine (skeleton, drawing, throw physics, windows, friends, scenes, sounds, settings).
- `src/StickmanAnimations.cs`: the animation library. A pose is thirteen numbers (torso, head, shoulders, elbows, hips, knees, height, rotation, offset); walks and dances come from generators.
- `src/StickmanAccessoires.cs`: the props that make a little story readable (hats, cat, tap, drone, house of cards…).
- `src/StickmanOreille.cs`: listens to the output level and works out the tempo.
- `src/StickmanCorrecteur.cs`: the spell checker (reads the text next to the caret, Windows spell checker, word replacement).
- `src/StickmanLangue.cs`: the French → English dictionary for everything the app displays.
- `src/StickmanParoles.cs`: the messages he writes (built-in sentences, or a language model).
- `src/StickmanPubs.cs`: watches for YouTube's *Skip Ad* button.

He first lived in the [Mascotte Claude](https://github.com/Minecraft-2048/mascotte-claude) repository, with the other mascots.

## Licence

MIT, see [LICENSE](LICENSE).
