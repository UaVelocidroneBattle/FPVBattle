import { type ReactNode } from 'react';
import { Link } from 'react-router-dom';
import type { TeamsOverviewModel } from '@/api/client';
import { type Language } from '@/hooks/useLanguage';

export function link(href: string, label: string): ReactNode {
    return (
        <a href={href} className="text-emerald-400 hover:text-emerald-300 transition-colors" target="_blank" rel="noopener noreferrer">
            {label}
        </a>
    );
}

export function internalLink(to: string, label: string): ReactNode {
    return (
        <Link to={to} className="text-emerald-400 hover:text-emerald-300 transition-colors">
            {label}
        </Link>
    );
}

export const navItems: { path: string; label: Record<Language, string> }[] = [
    { path: 'getting-started', label: { ua: 'Як почати',         en: 'Getting Started'   } },
    { path: 'how-it-works',    label: { ua: 'Як це працює',      en: 'How It Works'      } },
    { path: 'global-rating',   label: { ua: 'Global Rating',     en: 'Global Rating'     } },
    { path: 'leagues',         label: { ua: 'Leagues',           en: 'Leagues'           } },
    { path: 'day-streak',      label: { ua: 'Day streak',        en: 'Day Streak'        } },
    { path: 'freeze',          label: { ua: 'Day streak freeze', en: 'Day Streak Freeze' } },
    { path: 'quad-of-the-day', label: { ua: 'Квад дня',         en: 'Quad of the Day'   } },
    { path: 'achievements',    label: { ua: 'Achievements',      en: 'Achievements'      } },
    { path: 'teams',           label: { ua: 'Команди',           en: 'Teams'             } },
    { path: 'track-scheduling', label: { ua: 'Планування треків', en: 'Track Scheduling' } },
    { path: 'support',         label: { ua: 'Підтримати нас',  en: 'Support Us'      } },
];

export interface RulesContent {
    gettingStartedTitle: string;
    steps: ReactNode[];
    howItWorksTitle: string;
    howItWorksItems: ReactNode[];
    dayStreakTitle: string;
    dayStreakIntro: string;
    dayStreakItems: string[];
    freezeTitle: string;
    freezeIntro: string;
    freezeLogic: string;
    freezeItems: ReactNode[];
    quadOfTheDayTitle: string;
    quadOfTheDayParagraphs: string[];
    leaguesTitle: string;
    /** Sentence introducing the league list, whose spot counts are fetched from the cup's configuration. */
    leaguesIntro: string;
    /** Unit appended after a league's seat count, e.g. "5 {leaguesSpotsLabel}". */
    leaguesSpotsLabel: string;
    /** Shown instead of a seat count for the uncapped league at the bottom of the ladder. */
    leaguesAllRemaining: string;
    /** Paragraph about per-league leaderboards, with the configured name of the catch-all league for unrated pilots. */
    leaguesFooter: (othersName: string) => ReactNode;
    leaguesParagraphs: ReactNode[];
    globalRatingTitle: string;
    globalRatingParagraphs: ReactNode[];
    achievementsTitle: string;
    achievementsText: string;
    supportTitle: string;
    supportText: ReactNode;
    supportChatTitle: string;
    supportChatText: string;
    supportChatLink: string;
    trackSchedulingTitle: string;
    trackSchedulingIntro: ReactNode;
    trackSchedulingItems: ReactNode[];
    teamsTitle: string;
    teamsIntro: ReactNode;
    /** Sections of the Teams page; the limits come from the live team settings. */
    teamsSections: (settings: TeamsGuideSettings) => GuideSection[];
    flyAway: string;
}

export type TeamsGuideSettings = Pick<
    TeamsOverviewModel,
    'maxTeamSize' | 'minPublicTeamSize' | 'minRaceDaysToCreate' | 'allowPatronsToCreate' | 'maxPendingJoinRequests' | 'minTeamFinishers'
>;

export interface GuideSection {
    title: string;
    items: ReactNode[];
}

const patreonLink = (label: string) => link('https://patreon.com/FPVBattle', label);

/** Leaves out the items whose condition is false. */
const when = (condition: boolean, item: ReactNode): ReactNode[] => (condition ? [item] : []);

export const translations: Record<Language, RulesContent> = {
    ua: {
        gettingStartedTitle: 'Як почати',
        steps: [
            <>Завантажуємо Velocidrone з {link('https://www.velocidrone.com/shop', 'офіційного сайту')}</>,
            <>Реєструємось на сайті через Google-акаунт і прив'язуємо свого пілота: відкриваємо {internalLink('/profile', 'профіль')}, вказуємо свій нік у Velocidrone та літаємо денний трек, щоб підтвердити, що це ви</>,
            <>Вмикаємо автоматичну публікацію результатів у налаштуваннях симулятора:<br /><span className="text-slate-400">{'Options → Main Settings → Auto Leaderbord Time Update: Yes'}</span></>,
            'Обираємо один з режимів: Nemesis або Single Player',
            'Обираємо Game type: Single Class – Three Laps Race',
        ],
        howItWorksTitle: 'Як це працює',
        howItWorksItems: [
            'Сервіс автоматично оновлює результати кожні 10 хвилин і підтягне ваш результат, якщо він з\'явиться.',
            'Щодня о 00:00 (UTC) сервіс випадковим чином обирає трек із доступного набору локацій і треків. У деяких випадках трек може бути змінений, якщо він не підходить для змагань.',
            'Через 24 години, о 00:00 (UTC), сервіс підбиває підсумки дня та нараховує бали відповідно до зайнятого місця.',
            'Сезон починається 1-го числа кожного місяця і завершується 1-го числа наступного місяця.',
            'Дуже важливо оцінювати кожен трек. Для цього сервіс публікує голосування в Discord. Результати голосування впливають на те, чи буде цей трек обраний знову.',
        ],
        dayStreakTitle: 'Day streak',
        dayStreakIntro: 'У системі працює механіка day streak — лічильник днів, протягом яких ви літаєте без перерв.',
        dayStreakItems: [
            'Якщо ви пропускаєте день — streak скидається.',
            'Якщо у вас є freeze, streak не скидається, але витрачається freeze.',
        ],
        freezeTitle: 'Day streak freeze',
        freezeIntro: 'Freeze (заморозки) потрібні, щоб зберегти ваш day streak у разі пропуску дня.',
        freezeLogic: 'Логіка нарахування:',
        freezeItems: [
            '1 freeze за кожні 30 днів streak',
            <>або ви можете стати нашим підписником на {link('https://patreon.com/FPVBattle', 'Patreon')} — патронам нараховуються додаткові фрізи.</>,
        ],
        quadOfTheDayTitle: 'Квад дня',
        quadOfTheDayParagraphs: [
            'Іноді разом із треком сервіс також оголошує Квад дня.',
            'Якщо ви летите не на обраному дроні — незалежно від зайнятого місця, отримаєте лише 1 бал наприкінці дня. Крім того, ваш результат буде виключено з розрахунку глобального рейтингу, щоб не спотворювати показники інших пілотів.',
        ],
        leaguesTitle: 'Leagues',
        leaguesIntro: 'У кожної ліги обмежена кількість місць:',
        leaguesSpotsLabel: 'місць',
        leaguesAllRemaining: 'всі інші пілоти',
        leaguesFooter: (othersName) => (
            <>У кожної ліги свій окремий лідерборд, медалі за призові місця і нарахування очок. Для пілотів, які не потрапили до Global Rating і не були розподілені в жодну лігу, — окремий лідерборд <span className="font-bold text-slate-400">{othersName.toUpperCase()}</span>.</>
        ),
        leaguesParagraphs: [
            'Після завершення сезону в кінці кожного місяця відбуватиметься перерозподіл пілотів по лігах знову-таки на основі Global Rating.',
            ' Органічний спосіб перейти у вищу лігу — ставати швидшим і підніматися вище в Global Rating. Але бувають ситуації, коли пілот тримає свій темп упродовж усього сезону, проте в його лігу потрапляють кілька більш швидких пілотів — через ліміт місць такий пілот може «зіскочити» в нижчу лігу. І навпаки: якщо більш швидкі пілоти «вилетять» з Global Rating, такий пілот може зайняти їхнє місце у вищій лізі.',
            'Таким чином, винагороджуються пілоти саме за швидкість, а не за фарм очок за місяць.',
        ],
        globalRatingTitle: 'Global Rating',
        globalRatingParagraphs: [
            'Global Rating розраховується раз на тиждень і показує, наскільки в середньому пілот відстає від найкращих у відсотках. Але рахується це не за одним результатом, а за всіма результатами за останній місяць. Для кожного треку система дивиться топ-3 результати і рахує їхній середній час.',
            <div>
                <div className="bg-slate-900/60 border border-slate-700 p-4 space-y-1 text-sm font-mono">
                    <p className="text-slate-400 mb-2">Наприклад:</p>
                    <p>Pilot 1 — 50s</p>
                    <p>Pilot 2 — 51s</p>
                    <p>Pilot 3 — 52s</p>
                </div>
                <p className="mt-3">Середній час = <span className="text-emerald-400">51s</span>. Саме від нього рахується відставання. Якщо ваш час 53s, ви приблизно на <span className="text-emerald-400">3.9%</span> повільніші.</p>
            </div>,
            'Система бере всі ваші результати за останній місяць і рахує середній відсоток відставання. Саме це число і є вашим Global Rating GAP. Чим менший відсоток, тим вище місце в рейтингу.',
            <div><p className="font-bold text-slate-100 border-l-2 border-emerald-400 pl-3">Чому у першого місця може бути від'ємний GAP?</p><p className="mt-2 pl-3">Бо еталон — це середній час топ-3. Якщо пілот літає швидше за цей середній час, його GAP стає від'ємним. Тобто він швидший за середній рівень топ-3.</p></div>,
            <div><p className="font-bold text-slate-100 border-l-2 border-emerald-400 pl-3">Хто потрапляє в рейтинг?</p><p className="mt-2 pl-3">До таблиці потрапляють тільки пілоти, які літали мінімум 15 днів за останній місяць. Це потрібно, щоб рейтинг відображав стабільні результати.</p></div>,
        ],
        achievementsTitle: 'Achievements',
        achievementsText: 'У системі є набір achievements, який постійно розширюється. Вони видаються за досягнення певної кількості day streak, першого місця в гонці, тощо.',
        supportChatTitle: 'Залишились питання?',
        supportChatText: 'Запитайте в чаті підтримки. AI-асистент знає, як працює FPV Battle, і може подивитися ваші результати, day streak та лігу. Для цього потрібно увійти на сайт.',
        supportChatLink: 'Відкрити чат підтримки',
        supportTitle: 'Підтримати нас',
        supportText: <>Ви можете підтримати проєкт на нашому {link('https://patreon.com/FPVBattle', 'Patreon')} для покриття різних витрат (хостинг, домен, кава, тощо). Патрони щомісяця отримують фрізи та можуть самі обирати треки для щоденних змагань: кнопка «Schedule a track» на сторінці щоденних змагань.</>,
        trackSchedulingTitle: 'Планування треків',
        trackSchedulingIntro: <>Патрони FPV Battle на {link('https://patreon.com/FPVBattle', 'Patreon')} можуть самі обирати треки для щоденних змагань.</>,
        trackSchedulingItems: [
            'Відкрийте сторінку Open Class або Whoop Class і натисніть «Schedule a track» біля треку дня.',
            'Почніть вводити назву треку й оберіть його з підказок. Сірі треки показують, чому їх не можна обрати: трек уже заплановано, у нього низький рейтинг або на ньому літали протягом останніх 6 місяців.',
            'Оберіть «Any quad» або квад зі списку, якщо він є. Обраний квад робить цей день Квадом дня.',
            "Трек потрапляє в кінець черги і стає треком дня, коли до нього дійде черга. У Telegram і Discord його оголосять з підписом «Picked by» та ім'ям вашого пілота.",
            <>Кількість треків на місяць залежить від вашого рівня на Patreon. Скільки треків залишилося, видно у вашому {internalLink('/profile', 'профілі')}. Там же можна скасувати трек, на якому ще не літали.</>,
            <>Щоб планувати треки, прив'яжіть свого пілота Velocidrone у {internalLink('/profile', 'профілі')}.</>,
        ],
        teamsTitle: 'Команди',
        teamsIntro: <>Група пілотів може створити команду. Усі команди та їхніх учасників можна переглянути на сторінці {internalLink('/teams', 'Команди')}.</>,
        teamsSections: ({ maxTeamSize, minPublicTeamSize, minRaceDaysToCreate, allowPatronsToCreate, maxPendingJoinRequests, minTeamFinishers }) => [
            {
                title: 'Як створити команду',
                items: [
                    'Ви не маєте бути в іншій команді.',
                    ...when(minRaceDaysToCreate > 0, allowPatronsToCreate
                        ? <>Потрібно мати щонайменше {minRaceDaysToCreate} днів польотів або бути підписником на {patreonLink('Patreon')}.</>
                        : `Потрібно мати щонайменше ${minRaceDaysToCreate} днів польотів.`),
                    'Оберіть назву (до 32 символів) і тег із 2–5 літер або цифр, який показується в лідербордах.',
                ],
            },
            {
                title: 'Як приєднатися',
                items: [
                    'Власник або адмін може запросити вас за ніком пілота.',
                    `Або ви самі можете попроситися до публічної команди. Одночасно можна мати до ${maxPendingJoinRequests} запитів, які чекають на відповідь.`,
                    'Запит схвалює власник або адмін команди. Коли вас приймають, ви отримуєте сповіщення.',
                    <>Запрошення з'являються на сторінці {internalLink('/teams', 'Команди')}, де їх можна прийняти або відхилити.</>,
                    'Пілот може бути лише в одній команді. Щоб перейти в іншу, спершу вийдіть зі своєї.',
                    ...when(maxTeamSize > 0, `У команді може бути до ${maxTeamSize} пілотів.`),
                ],
            },
            {
                title: 'Ролі',
                items: [
                    <><span className="font-bold text-slate-100">Власник</span> — керує командою, призначає адмінів і може видалити команду. Власник не може вийти з команди, лише видалити її.</>,
                    <><span className="font-bold text-slate-100">Адмін</span> — змінює назву, тег і опис, запрошує пілотів, відповідає на запити і видаляє учасників.</>,
                    <><span className="font-bold text-slate-100">Учасник</span> — може будь-коли вийти з команди.</>,
                ],
            },
            {
                title: 'Видимість',
                items: [
                    ...when(minPublicTeamSize > 0, `Команда стає публічною, коли в ній ${minPublicTeamSize} учасників. До того її бачать лише учасники та запрошені пілоти, а її тег не показується в лідербордах.`),
                ],
            },
            {
                title: 'Лідерборди',
                items: [
                    'Тег команди показується в дужках перед ніком пілота.',
                    'Учасники команди бачать над лідербордом дня перемикач All / My team, щоб порівняти результати своєї команди.',
                    'Перемикач Pilots / Teams на початку панелі треку замінює лідерборди пілотів на командні.',
                ],
            },
            {
                title: 'Командні змагання',
                items: [
                    'Час команди — це середній час усіх її пілотів, які пролетіли трек дня. Рахуються всі, тож повільний час тягне назад усю команду.',
                    `Щоб команда потрапила в рейтинг дня, потрібна мінімальна кількість пілотів із часом: ${minTeamFinishers}.`,
                    ...when(minPublicTeamSize > 0, 'Змагаються лише публічні команди.'),
                    'Якщо оголошено Квад дня, рахуються лише часи, встановлені на ньому.',
                    'Команди отримують бали за місце так само, як пілоти, і ці бали складаються в місячний командний сезон.',
                    'Рейтинг дня фіксується, коли змагання закривається: пілот рахується за ту команду, в якій перебуває в цей момент.',
                    'Відкрийте рядок команди, щоб побачити, хто летів і з яким часом. Поки змагання триває, часи, швидші за середній час команди, позначені зеленим, а повільніші — червоним.',
                ],
            },
        ],
        flyAway: 'Полетіли! 🚀',
    },
    en: {
        gettingStartedTitle: 'Getting Started',
        steps: [
            <>Download Velocidrone from the {link('https://www.velocidrone.com/shop', 'official website')}</>,
            <>Sign up with your Google account and link your pilot: open your {internalLink('/profile', 'profile')}, claim your Velocidrone pilot name, then fly the daily track to confirm it's you</>,
            <>Enable automatic result publishing in the simulator settings:<br /><span className="text-slate-400">{'Options → Main Settings → Auto Leaderbord Time Update: Yes'}</span></>,
            'Select one of the modes: Nemesis or Single Player',
            'Select Game type: Single Class – Three Laps Race',
        ],
        howItWorksTitle: 'How It Works',
        howItWorksItems: [
            'The service automatically updates results every 10 minutes and will pick up your result once it appears.',
            'Every day at 00:00 (UTC) the service randomly selects a track from the available set of locations and tracks. In some cases the track may be changed if it is not suitable for competition.',
            'After 24 hours, at 00:00 (UTC), the service calculates the day\'s results and awards points based on final placement.',
            'The season starts on the 1st of each month and ends on the 1st of the following month.',
            'It is very important to rate each track. The service publishes a poll in Discord. Poll results affect whether the track will be selected again.',
        ],
        dayStreakTitle: 'Day Streak',
        dayStreakIntro: 'The system features a day streak mechanic — a counter of consecutive days you have flown without missing one.',
        dayStreakItems: [
            'If you miss a day, the streak resets.',
            'If you have a freeze, the streak is not reset but a freeze is consumed.',
        ],
        freezeTitle: 'Day Streak Freeze',
        freezeIntro: 'Freezes are used to preserve your day streak when you miss a day.',
        freezeLogic: 'How freezes are earned:',
        freezeItems: [
            '1 freeze for every 30-day streak',
            <>or you can become our supporter on {link('https://patreon.com/FPVBattle', 'Patreon')} — Patreon supporters receive additional freezes.</>,
        ],
        quadOfTheDayTitle: 'Quad of the Day',
        quadOfTheDayParagraphs: [
            'The system may occasionally announce a Quad of the Day alongside the Track of the Day.',
            'If you fly on a different quad — regardless of your finishing position — you will only receive 1 point at the end of the day. Your result will also be excluded from global rating calculation to avoid distorting other pilots\' statistics.',
        ],
        leaguesTitle: 'Leagues',
        leaguesIntro: 'Each league has a limited number of spots:',
        leaguesSpotsLabel: 'spots',
        leaguesAllRemaining: 'all remaining pilots',
        leaguesFooter: (othersName) => (
            <>Each league has its own separate leaderboard, medals for top placements, and point scoring. Pilots who are not in the Global Rating and were not assigned to any league have a separate <span className="font-bold text-slate-400">{othersName.toUpperCase()}</span> leaderboard.</>
        ),
        leaguesParagraphs: [
            'At the end of each season pilots are redistributed across leagues again based on Global Rating.',
            'The natural way to move up is to get faster and climb higher in the Global Rating. However, situations arise where a pilot maintains their pace throughout the season but several faster pilots join their league — due to seat limits, that pilot may drop to a lower league. Conversely, if faster pilots fall out of the Global Rating, that pilot may take their spot in a higher league.',
            'This way, pilots are rewarded for speed, not for farming points over the month.',
        ],
        globalRatingTitle: 'Global Rating',
        globalRatingParagraphs: [
            'Global Rating is calculated once a week and shows how far behind the best pilots you are on average, as a percentage. It is based not on a single result but on all your results from the last month. For each track, the system looks at the top-3 results and calculates their average time.',
            <div>
                <div className="bg-slate-900/60 border border-slate-700 p-4 space-y-1 text-sm font-mono">
                    <p className="text-slate-400 mb-2">Example:</p>
                    <p>Pilot 1 — 50s</p>
                    <p>Pilot 2 — 51s</p>
                    <p>Pilot 3 — 52s</p>
                </div>
                <p className="mt-3">Average time = <span className="text-emerald-400">51s</span>. Your gap is measured from this. If your time is 53s, you are approximately <span className="text-emerald-400">3.9%</span> slower.</p>
            </div>,
            'The system takes all your results from the last month and calculates the average gap percentage. That number is your Global Rating GAP. The smaller the percentage, the higher your rank.',
            <div><p className="font-bold text-slate-100 border-l-2 border-emerald-400 pl-3">Why can first place have a negative GAP?</p><p className="mt-2 pl-3">Because the benchmark is the average time of the top-3. If a pilot flies faster than that average, their GAP turns negative — they are faster than the average top-3 level.</p></div>,
            <div><p className="font-bold text-slate-100 border-l-2 border-emerald-400 pl-3">Who qualifies?</p><p className="mt-2 pl-3">Only pilots who flew on at least 15 days in the last month are included. This ensures the rating reflects consistent performance rather than one-off results.</p></div>,
        ],
        achievementsTitle: 'Achievements',
        achievementsText: 'The system has a growing set of achievements, awarded for reaching certain day streak milestones, finishing in first place, and more.',
        supportChatTitle: 'Still have questions?',
        supportChatText: 'Ask in the support chat. An AI assistant knows how FPV Battle works and can look up your results, day streak and league. You need to be signed in.',
        supportChatLink: 'Open the support chat',
        supportTitle: 'Support Us',
        supportText: <>You can support the project on our {link('https://patreon.com/FPVBattle', 'Patreon')} to help cover various costs (hosting, domain, coffee, etc.). Patrons get freezies every month and can pick tracks for the daily competition themselves with the "Schedule a track" button on the daily competition page.</>,
        trackSchedulingTitle: 'Track Scheduling',
        trackSchedulingIntro: <>FPV Battle supporters on {link('https://patreon.com/FPVBattle', 'Patreon')} can pick tracks for the daily competition themselves.</>,
        trackSchedulingItems: [
            'Open the Open Class or Whoop Class page and press "Schedule a track" next to the track of the day.',
            "Start typing a track name and pick one from the suggestions. Greyed-out tracks show why they can't be picked: already scheduled, a low rating, or raced in the last 6 months.",
            'Choose "Any quad" or a quad from the list, when there is one. Picking a quad makes that day a Quad of the Day.',
            'Your track joins the end of the line and becomes the track of the day when its turn comes. Telegram and Discord announce it with "Picked by" and your pilot name.',
            <>Your Patreon tier sets how many tracks you can schedule each month. Your {internalLink('/profile', 'profile')} shows how many are left, and lets you cancel a track that hasn't been raced yet.</>,
            <>To schedule tracks, link your Velocidrone pilot on your {internalLink('/profile', 'profile')}.</>,
        ],
        teamsTitle: 'Teams',
        teamsIntro: <>A group of pilots can create a team. Anyone can browse teams and their members on the {internalLink('/teams', 'Teams')} page.</>,
        teamsSections: ({ maxTeamSize, minPublicTeamSize, minRaceDaysToCreate, allowPatronsToCreate, maxPendingJoinRequests, minTeamFinishers }) => [
            {
                title: 'Creating a team',
                items: [
                    'You must not be in another team.',
                    ...when(minRaceDaysToCreate > 0, allowPatronsToCreate
                        ? <>You need at least {minRaceDaysToCreate} race days, or to be a supporter on {patreonLink('Patreon')}.</>
                        : `You need at least ${minRaceDaysToCreate} race days.`),
                    'Pick a name (up to 32 characters) and a tag of 2–5 letters or digits, shown on leaderboards.',
                ],
            },
            {
                title: 'Joining a team',
                items: [
                    'The owner or an admin can invite you by your pilot name.',
                    `Or you can ask to join a public team yourself. You can have up to ${maxPendingJoinRequests} requests waiting at once.`,
                    'The owner or an admin approves the request, and you get a notification when you are in.',
                    <>Invitations appear on the {internalLink('/teams', 'Teams')} page, where you can accept or decline them.</>,
                    'A pilot can be in one team at a time. To join another team, leave yours first.',
                    ...when(maxTeamSize > 0, `A team can have up to ${maxTeamSize} pilots.`),
                ],
            },
            {
                title: 'Roles',
                items: [
                    <><span className="font-bold text-slate-100">Owner</span> — runs the team, appoints admins and can delete the team. The owner cannot leave; they delete the team instead.</>,
                    <><span className="font-bold text-slate-100">Admin</span> — edits the name, tag and description, invites pilots, answers join requests and removes members.</>,
                    <><span className="font-bold text-slate-100">Member</span> — can leave the team at any time.</>,
                ],
            },
            {
                title: 'Visibility',
                items: [
                    ...when(minPublicTeamSize > 0, `A team becomes public once it has ${minPublicTeamSize} members. Until then only its members and invited pilots can see it, and its tag is not shown on leaderboards.`),
                ],
            },
            {
                title: 'Leaderboards',
                items: [
                    'The team tag is shown in brackets before the pilot name.',
                    'Team members get an All / My team switch above today\'s leaderboard to compare how their team flies.',
                    'The Pilots / Teams switch at the start of the track bar replaces the pilot leaderboards with the team ones.',
                ],
            },
            {
                title: 'Team competition',
                items: [
                    'A team\'s time is the average time of all its pilots who flew the track of the day. Everyone counts, so a slow time holds the whole team back.',
                    `A team needs at least ${minTeamFinishers} pilots with a time to be ranked that day.`,
                    ...when(minPublicTeamSize > 0, 'Only public teams take part.'),
                    'When a Quad of the Day is announced, only times set on it count.',
                    'Teams earn points for their place the same way pilots do, and the points add up to the monthly team season.',
                    'The day\'s ranking is fixed when the competition closes: a pilot counts for the team they are in at that moment.',
                    'Open a team\'s row to see who flew and their times. While the competition runs, times faster than the team average are green and slower ones red.',
                ],
            },
        ],
        flyAway: "Let's fly! 🚀",
    },
};
