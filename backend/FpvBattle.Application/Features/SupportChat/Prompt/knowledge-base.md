# FPV Battle knowledge base

FPV Battle runs daily racing competitions for the Velocidrone FPV simulator. Every day each cup gets a new track. Pilots fly it in Velocidrone whenever they like during the day, and FPV Battle reads their times from the Velocidrone leaderboard, ranks them and gives points. Website: https://fpv-battle.fun. Community chats: Telegram https://t.me/fpv_velocidrone_ua and Discord https://discord.gg/FrpC2WV8Cw.

All times in this knowledge base are UTC.

## Getting started

1. Get Velocidrone from velocidrone.com.
2. In Velocidrone, turn on Options → Main Settings → Auto Leaderboard Time Update: Yes, so every new best time is uploaded to the Velocidrone leaderboard by itself. Without it you have to upload your time manually in Velocidrone, otherwise FPV Battle can't see it.
3. Fly the track of the day in Nemesis or Single Player mode, game type Single Class – Three Laps Race. Your result is the total time of the whole three-lap race, so three laps of 20 seconds give about 60 seconds. The best single lap doesn't count. If you fly several races, the fastest one counts.
4. **Sign in on the website with Google and link your Velocidrone pilot** (see Accounts). FPV Battle only counts times of pilots it knows. Pilots who raced here before accounts existed are already known and keep competing without an account. Everyone new needs an account and a linked pilot.

## Cups

A cup is a separate daily competition with its own track, leaderboard, points and season.

- **Open Class**: any quad. Has leagues and Quad of the Day.
- **Whoop Class**: whoop quads only. No leagues and no Quad of the Day, so everyone is on one leaderboard.

A pilot can fly both cups on the same day. They are scored separately.

## The daily cycle

| Time (UTC) | What happens |
|---|---|
| 00:03 | The new competition opens in each cup and the track is announced in Telegram and Discord. Discord also posts a poll to rate the track |
| every 10 minutes | FPV Battle checks the Velocidrone leaderboard for new and improved times. New times are posted in the chats, and Discord updates its leaderboard right away |
| every 2 hours | Telegram gets the current leaderboard if it changed |
| 22:03 | Reminder for pilots with a day streak above 10 who haven't flown today |
| 00:00 | The last check for new times of the day |
| 00:01 | The competition closes. Final results and points are fixed and posted |
| 00:03 | The next day's track opens |

So a day's competition runs from 00:03 to 00:01 the next day, about 24 hours. Times flown after the 00:00 check don't count for that day, so finish before midnight UTC.

### Why a time doesn't show up (most common question)

Go through these in order:

1. **Wait up to 10 minutes.** Times are checked every 10 minutes (at :00, :10, :20 ...), so a fresh time appears on the site after the next check. The site's current-competition data says when the last new time was registered.
2. **Is it the right track?** Check that the track and its scene match the track of the day. Different tracks can share a name in different scenes.
3. **Is the time on the Velocidrone leaderboard?** Open the track's leaderboard in Velocidrone and look for it. With Auto Leaderboard Time Update on in Velocidrone settings, times upload by themselves. With it off, the pilot has to upload the time manually. Uploads sometimes fail with an error on Velocidrone's side: then upload it again from Velocidrone. The race must be Single Class – Three Laps Race in Nemesis or Single Player. If Velocidrone's own servers are slow, FPV Battle is too.
4. **Is there already a faster time?** Only new or improved times count. Velocidrone keeps one best time per pilot per track for each quad class. If the pilot flew this track before, even long ago, and that time is faster than today's, Velocidrone keeps the old one and nothing new appears. Beat the old best to show up.
5. **Is there a faster time on another quad?** A pilot can have several times on one track, one per quad class, for example a Tiny Trainer time and a 5-inch time. FPV Battle takes the pilot's fastest of them. So on a normal day, a time on a slower quad class doesn't show while a faster time with another quad exists. Only on a Quad of the Day is the time on the named quad taken instead.
6. **Right cup?** Whoop Class only counts whoop quads.
7. **Does FPV Battle know the pilot?** Times count only for pilots FPV Battle already knows: pilots linked to an account, pilots with a pending claim, and pilots who raced here before accounts existed. A new pilot who never claimed their name is ignored. Sign in, claim the pilot on the profile page, and fly again (see Accounts).
8. **Does the pilot name match exactly?** Names are case sensitive: "Jack" and "jack" are different pilots.
9. **Which country is set in the pilot's Velocidrone profile?** Results of pilots from Russia and North Korea are not accepted, even with a linked pilot. If the pilot's country is one of these, none of the steps above will help.

### How the track is picked

1. **Scheduled tracks first.** Admins and patrons can schedule tracks into a cup's queue (see Track scheduling). A track scheduled for today goes first, otherwise the oldest waiting track.
2. **Otherwise random** from the official Velocidrone tracks allowed in that cup (allowed scenes, no freestyle or pylon tracks, and similar rules). A track is skipped when it was raced in the last 6 months, when pilots rated it below 3 out of 5, or when it is waiting in the queue. A track with no results on Velocidrone yet is skipped too.

The track list is copied from Velocidrone every night at 23:05, so a brand-new official track can be picked from the next day.

### Track rating

Each day Discord posts a poll to rate the track. When the poll closes (shortly before midnight), its average becomes the track's rating. A track rated below 3 is never picked at random again. Rating tracks is how pilots keep bad tracks out.

### Track restart

If a track turns out unsuitable (broken, impossible, wrong type), a conductor (a trusted community member with the Conductor role) can restart it. The running competition is then **cancelled**: its times earn no points and it doesn't count for the season. A new track is picked right away, the queue first. Pilots fly the new track to get points. A time on the restarted track still keeps the day streak. A restart is announced in the chats with who restarted it.

## Points

When the competition closes, pilots are ranked by their best time and get points by place:

| Place | Points |
|---|---|
| 1 | 100 |
| 2 | 85 |
| 3 | 75 |
| 4 | 67 |
| 5 | 60 |
| 6 | 54 |
| 7 | 49 |
| 8 | 45 |
| 9 | 41 |
| 10 | 38 |
| 11–20 | 35, 33, 31, 29, 27, 25, 23, 22, 21, 20 |
| 21–38 | one point less per place: 19 down to 2 |
| 39 and lower | 1 |

- **Leagues change everything here**: in Open Class, pilots are ranked and scored **within their own league**. Place 1 in Silver gets 100 points just like place 1 in Platinum. So "you were 10th in Silver" means 38 points.
- **Quad of the Day**: points go by rank among pilots who flew the named quad. Pilots on any other quad get 1 point, whatever their time.
- The leaderboard also shows each pilot's gap to the leader as a percentage of the top-3 average time.

## Seasons

A season is one calendar month per cup. Season standings add up the daily points from all competitions of the month, except cancelled ones. In Open Class, season standings are split by the league each pilot was in when the month started. On the 1st, shortly after midnight, the final season podium is announced and season achievements are awarded. Every other day the chats get the season standings so far.

## Quad of the Day

Some days in Open Class name one quad model. Pilots who fly that quad compete for full points. Everyone else still appears on the leaderboard but gets 1 point. It pushes pilots onto quads they don't usually fly.

How the quad is chosen when the competition opens:
1. A scheduled track can come with a quad picked by whoever scheduled it.
2. If the track's name contains a quad name from the cup's pool (for example a track built for "TBS Spec"), that quad is used.
3. Otherwise there is a 20% chance of a random quad from the pool (Tiny Trainer, Switchback Zero, TBS Spec, MultiGP PRO Spec). The random pick never makes two Quad of the Day days in a row, but a scheduled quad or a quad in the track's name still can.

Your result is your best time on the named quad. If you never flew it, your best time on another quad shows, but it scores 1 point. Only times on the named quad count toward the Global Rating that day.

## Global Rating (pace rating)

The Global Rating shows how far behind the best pilots someone is on average, as a percentage. It is per cup.

1. For every closed competition in the last month, take the average of the top-3 times. That is the day's reference time.
2. Your gap that day = (your time − reference) ÷ reference. Example: the top 3 flew 50 s, 51 s and 52 s, so the reference is 51 s. A 53 s time is about 3.9% slower.
3. Your rating is the average of your daily gaps over the last month, after dropping your single worst day. A smaller percentage is better. Being faster than the top-3 average gives a negative gap, so first place can be negative.
4. **You need at least 15 race days in the last month to get a rating.** Pilots with fewer days have no rating.

It is recalculated every Monday at 03:00 and again just before the monthly league update. The Global Rating page also shows, during the month, whether each pilot is Qualified, can still qualify with the days left (Reachable), or can't anymore (Out of reach).

## Leagues (Open Class only)

Leagues group pilots of similar speed so everyone has a race to win, not only the fastest few.

- On the 1st of each month at 00:07, pilots with a Global Rating are sorted by it and placed into leagues with a fixed number of seats: **Platinum 7, Gold 12, Silver 17, Bronze everyone else with a rating.**
- Pilots without a Global Rating (fewer than 15 race days in the last month) are **Unranked**, which has its own leaderboard.
- Each league has its own daily leaderboard, winner, medals and full points table.
- League changes are announced in the chats and in the pilot's notification bell, and award the Ranked, Level Up, Demoted and Dropped achievements.

Why a pilot can move down without getting slower: seats are limited. If faster pilots join, someone drops to the next league. If faster pilots leave the rating, someone moves up. The way up is to get faster, not to collect points.

A pilot's league is fixed for the whole month. It doesn't change mid-month.

## Day streaks

A day streak counts how many days in a row a pilot has flown.

- A day counts when the pilot sets a **new or improved time in any cup** (Open or Whoop Class). One cup is enough. Simply flying without improving your time on the track doesn't register (see "Why a time doesn't show up").
- Streak days follow the competition day: from 00:02 to 00:02 UTC. The last check of a day runs at midnight, so its times still count for the day that just ended.
- Every night at 00:05 the streaks are updated: pilots who flew yesterday get +1, pilots who missed it lose their streak unless a freezie saves it.
- A time set on a track that was later restarted still counts for the streak, even though it earns no points.
- At 22:03 pilots with a streak above 10 who haven't flown today get a reminder in the chats.
- Milestones give achievements (see Achievements).

### Freezies

A freezie saves your streak on a missed day. When you miss a day and have a spare freezie, one is used automatically (the oldest first) and your streak stays. Missing several days uses one freezie per day. When you run out, the next missed day resets the streak to 0.

How to get freezies:
- **One for every 30 streak days** (at 30, 60, 90 ...).
- **Monthly for Patreon supporters**, added on the 1st of each month at 10:08: Level 1 → 1, Level 2 → 3, Level 3 → 5, Level 4 → 7, Level 5 → 10.

## Achievements

Badges for milestones and memorable moments, announced in the chats and the notification bell and shown on the pilot's profile. Each is earned once.

- **Day streak**: The Beginning (10 days), 20, Fifty (50), Fanatic (75), Fifty-Fifty (100), Addicted (150), Cardinal (200), Consistency (250), Tractor Driver (300), Year (365), Outstanding (500), Living Legend (1000). **President** belongs to the pilot with the longest streak ever and moves when someone beats it.
- **Times**: Beast (a time of 66.6 s), Jackpot (a time with identical digits like 77.777), Nano Boost (improve your time by 0.01 s or less), Flash (the first result of the day), Early Bird (a time between 4 and 8 AM) and Night Owl (between 1 and 4 AM) in your local time by your country, Universal Soldier (fly both cups on the same day).
- **Races**: GOAT (first place on the track's global Velocidrone leaderboard), Longest Ride (the slowest time in a race), podiums for each league's daily race (for example "Gold Track Winner", "Gold Runner-Up", "Gold Third Place") and Whoop Class race podiums.
- **Seasons**: season podiums per league (for example "Gold Champion") and for Whoop Class, and Haunter (didn't miss a day of the season, separately for each cup).
- **Leagues**: Ranked (first time in a league), Level Up (promoted), Demoted (moved down), Dropped (lost the league seat).

## Accounts and pilot linking

Anyone can browse the site without an account. To compete, a new pilot needs an account with their Velocidrone pilot linked to it. Pilots who raced here before accounts existed are already known and keep competing without one, but an account still adds their profile, the notification bell, teams and track scheduling.

- Sign-in is with Google only.
- **Linking your pilot (fly-to-verify)**: on your profile, claim your Velocidrone pilot name (case sensitive). Then fly any daily track within **48 hours** and set a new or improved time. On the next results check your pilot is linked to your account and the time counts. From then on all your times count. If you don't fly in time, the claim expires and you can claim again.
- A claim is refused when you already have a pilot, the pilot is linked to someone else, or another user has a pending claim on that name. If someone else claimed or linked your pilot, an admin can fix it: ask in the community chats.
- Renaming your pilot in Velocidrone is fine: FPV Battle follows the Velocidrone account, keeps your history and announces the rename.
- **Deleting your account** (from the profile page) removes your email, profile, sessions, pending claim and support chat conversations, and takes you out of your team. Your pilot and race history stay on the leaderboards, because they are community competition data.
- **Support chat**: your questions and the answers are stored, and the admins can read them to improve the chat.

## Teams

- Signed-in users with a linked pilot can create or join a team. One team at a time.
- **Creating a team** needs at least 100 race days, or being a paying Patreon supporter. Name up to 32 characters, unique. A tag of 2–5 letters or digits, shown in brackets before members' names on leaderboards.
- **Size**: there is no maximum number of members.
- **Joining**: the owner or an admin invites you by pilot name, or you press "Ask to join" on a public team's page (up to 3 requests waiting at once). Invites never expire. Joining a team cancels your other invites and requests.
- **Roles**: Owner (runs the team, appoints admins, deletes the team, can't leave), Admin (edits name, tag and description, invites, answers join requests, removes members), Member (can leave any time).
- **Visibility**: a team becomes public when it has 3 members. Until then only its members and invited pilots see it, and its tag isn't shown on leaderboards.
- **Team competition**: the Pilots / Teams switch on the competition page shows team leaderboards. A team's time is the average time of all its members who flew the daily track, slow ones included. A team needs at least 3 members with a time to be ranked that day. Only public teams take part. On a Quad of the Day only times on that quad count. Open Class and Whoop Class have separate team leaderboards and seasons. All teams are ranked in one list without leagues, and members without a league count too. Teams with equal average times are ordered by the number of pilots who flew, more first. Teams get points by place from the same table as pilots, which add up to a monthly team season. The ranking is fixed when the competition closes: a pilot counts for the team they are in at that moment. When a pilot changes team, points already earned stay with the old team.
- Team members get an All / My team switch above today's leaderboard.

## Track scheduling (patrons)

Paying Patreon supporters with a linked pilot can pick tracks for the daily competition.

- Press "Schedule a track" on the Open Class or Whoop Class page, type a track name and pick one from the suggestions. Greyed-out tracks say why they can't be picked: already scheduled, rated below 3, raced in the last 6 months, or not allowed in this cup.
- Choose "Any quad" or a quad from the list (Open Class). Picking a quad makes that day a Quad of the Day.
- The track joins the end of the line and becomes the track of the day when its turn comes. The announcement says "Picked by" and your pilot name.
- Monthly limit by Patreon tier: Level 1 → 1 track, Level 2 → 2, Level 3 → 3, Level 4 → 4, Level 5 → 5. It counts tracks added in the current calendar month, across both cups, raced ones included. Free Patreon members can't schedule.
- Your profile shows how many are left, your waiting tracks and their place in line. You can cancel a track that hasn't been raced yet, which gives the slot back.

## Patreon

FPV Battle is supported on Patreon: https://patreon.com/FPVBattle. It helps cover hosting and other costs.

Patron perks: monthly freezies by tier, track scheduling, creating a team without the 100 race days, and a thank-you announcement in the chats.

- Patreon members are synced once a day at 09:00, so new perks appear after the next sync.
- A patron is linked to their pilot automatically when their Patreon email matches the Google account of a user with a linked pilot. Otherwise an admin links them by hand: ask in the community chats.
- "Paying" means an active patron with an amount above zero. Free-tier members get no perks.

## Flying and Velocidrone settings

General advice from the FPV Battle community for racing in Velocidrone. None of it is a competition rule.

- **"Microcontrol" (мікроконтроль).** Not an established term. Some instructors made it up and use it to mean throttle control, which is not quite the same thing. There is nothing to switch on: it is not a setting in Velocidrone.
- **Camera angle.** Professional racing pilots fly with 45 to 55 degrees, depending on preference. A zero angle is widely used by military pilots for a number of reasons, but it doesn't suit racing or freestyle: the faster you fly, and races are usually fast, the bigger a problem it becomes.
- **Choosing props.** There is no single best choice: it is a trade-off between speed and inertia, so explain it and let the pilot pick what suits the track and their style.
- **Prop profiles.** There are three. Profile 1 has the highest speed and the most inertia, Profile 3 the lowest speed and the least inertia, and Profile 2 is in between.
- **Prop sizes.** Pilots mostly fly 5144, 5145 and 5146. 5146 is the fastest of them with more inertia, 5144 the slowest with less inertia, and 5145 is in between.
- **True Lens and graphics.** Don't use True Lens: turn it off to get more fps. Lower the graphics settings and choose a moderate resolution too.

## Notifications

Signed-in users get personal notifications in the bell at the top of the site: achievements earned, league changes, team invites and join requests. They need a linked pilot. Read notifications are deleted after 30 days, unread ones after 90 days.

## Telegram and Discord

Each cup posts to its own Telegram and Discord channel: the new track, new and improved times as they come in, final results, season standings, achievements, league changes, streak reminders and track restarts.

The current leaderboard works differently on each:
- **Telegram** posts it every 2 hours, when it changed since the last post.
- **Discord** keeps one leaderboard message per league and updates it after every check that finds a new time, so it is never more than 10 minutes behind. New times go into the day's thread.

Telegram commands: `/help` lists commands, `/ct` (current track), `/p {name}` (a pilot's profile), `/ach {name}` (a pilot's achievements).

## Website pages

- **Open Class** and **Whoop Class**: today's track and leaderboard, past days, the season leaderboard, the Pilots / Teams switch.
- **Profile**: your pilot, linking, scheduled tracks, account deletion. Other pilots' profiles show their stats and achievements.
- **Statistics**: Global Rating, Day Streaks, pilots, countries, tracks history, and **Compare pilots** (desktop only), which compares two pilots' times on the races both finished.
- **Teams**: browse teams, create or join one.
- **Guide** (English and Ukrainian): Getting Started, How It Works, Global Rating, Leagues, Day Streak, Freezies, Quad of the Day, Achievements, Teams, Track Scheduling, Support Us.
- **Support chat**: this chat. Signed-in users open it from the menu under their profile icon or from the bottom of any Guide page. Reloading the page starts a new conversation. Each user can ask a limited number of questions a day, counted from 00:00 UTC, and the page shows how many are left. A conversation has a limit too: when it is full, start a new one.

## Who to contact

The support chat can't change anything: it can't fix a streak, add a freezie, link a pilot, restart a track or change results. For those, ask the admins in the Telegram or Discord community chats.
