# Unicorn Jungle Dash: বাংলা গাইড

## ১. Unity ইনস্টল করা

1. [unity.com/download](https://unity.com/download) থেকে **Unity Hub** নামিয়ে ইনস্টল করুন, তারপর একটা ফ্রি অ্যাকাউন্ট খুলুন।
2. Unity Hub-এ **Installs → Install Editor** চাপুন, তারপর **Unity 6 (6000.0 LTS)** বেছে নিন।
3. Module বেছে নেওয়ার জায়গায় **Android Build Support**-এ টিক দিন, সাথে ভেতরের **OpenJDK** আর **Android SDK & NDK Tools**-এও।
4. মনে রাখবেন, প্রায় ১০–১৫ GB জায়গা লাগবে।

## ২. প্রজেক্ট খোলা

1. zip খুলুন, অথবা GitHub থেকে ডাউনলোড করুন।
2. Unity Hub-এ **Add → Add project from disk** চাপুন, তারপর `unicorn-jungle-dash` ফোল্ডারটা বেছে নিন।
3. প্রথমবার খুলতে কয়েক মিনিট লাগবে।
4. Unity যদি জিজ্ঞেস করে "enable the new Input System backends?", তাহলে **Yes** চাপুন। Unity একবার রিস্টার্ট হবে।
5. খোলার পর প্রজেক্ট নিজে নিজে সেটআপ হয়ে যাবে: Main scene, GameArt আর আকাশ তৈরি হবে। নিচে Console-এ লেখা আসবে "project is set up. Press Play!"
6. ওপরের ▶ **Play** চাপুন। গেম চালু হবে।
   - কম্পিউটারে মাউস ক্লিক বা Space চাপলে লাফ দেবে।
   - চেপে ধরে রাখলে ইউনিকর্ন উড়বে।

কোনো লাল এরর দেখলে Console-এর লেখাটা কপি করে আমাকে পাঠান, ঠিক করে দেব।

## ৩. রিয়েলিস্টিক মডেল বসানো

গেম এখন কোড দিয়ে বানানো সাধারণ আকৃতি দিয়ে চলে। আসল মডেল বসাতে:

1. Unity-তে **Window → Asset Store** খুলুন, অথবা ব্রাউজারে assetstore.unity.com-এ যান। মডেল কিনুন বা ফ্রি মডেল **Add to My Assets** করুন।
2. Unity-তে **Window → Package Manager → My Assets** খুলুন, তারপর মডেলটা **Download** করে **Import** করুন।
3. Project উইন্ডোতে **Assets/Resources/GameArt**-এ ক্লিক করুন। ডান পাশে Inspector-এ খালি ঘরগুলো দেখা যাবে।
4. মডেলের prefab টেনে এনে সঠিক ঘরে ছেড়ে দিন:
   - **Unicorn Prefab:** ঘোড়া বা ইউনিকর্ন। মডেলের মুখ যেন **+Z দিকে** থাকে। উল্টো দেখালে **Unicorn Yaw Offset**-এ 180 লিখুন। বেশি বড় বা ছোট দেখালে **Unicorn Scale** বদলান।
   - **Branch Prefab:** গাছের ডাল বা কাঠের গুঁড়ি।
   - **Tree / Bush Prefabs:** পেছনের গাছপালা।
   - **Snake, Thorn, Beehive, Coconut:** বাধাগুলো।
   - **Crystal, Fruit:** সংগ্রহের জিনিস।
   - **Skybox:** আকাশ।
5. আবার ▶ Play চাপলেই নতুন মডেল দেখা যাবে।

ঘোড়ার মডেলে Animator থাকলে, আর তাতে `Speed`, `Grounded`, `Gliding`, `Jump` বা `Hit` নামের প্যারামিটার থাকলে, গেম নিজেই দৌড়, লাফ আর উড়ার অ্যানিমেশন চালাবে।

### কিছু মডেলের উদাহরণ (Unity Asset Store)

দাম বদলাতে পারে, কেনার আগে দেখে নেবেন।

| কী | নাম | দাম |
|---|---|---|
| ঘোড়া (কার্টুন) | Stylized Low Poly Animated Horse Pack | ফ্রি |
| ঘোড়া (রিয়েলিস্টিক) | Horse realistic | প্রায় $25 |
| ঘোড়া (খুব রিয়েলিস্টিক, ২৩টা অ্যানিমেশন) | Realistic Horse Herd | প্রায় $60 |
| জঙ্গলের গাছ | Tropical Forest Pack | প্রায় $24 |
| জঙ্গলের গাছ | Real Nature Pack 5: Tropical Jungle V2 | প্রায় $35 |
| গাছ (কার্টুন) | Stylized Hand Painted Nature Pack - Free | ফ্রি |

ঘোড়ার মাথায় শিং লাগাতে চাইলে Unity-তে ঘোড়ার মাথার হাড়ের (head bone) নিচে একটা চোঙা বা শঙ্কু আকৃতির অবজেক্ট বসিয়ে দিন।

## ৪. Android-এর জন্য বানানো

1. **File → Build Profiles** খুলুন (পুরোনো ভার্সনে Build Settings)। **Android** বেছে নিয়ে **Switch Platform** চাপুন।
2. **Player Settings** খুলে এগুলো দিন:
   - **Company Name:** আপনার নাম বা স্টুডিওর নাম।
   - **Package Name:** যেমন `com.arifulislam.unicornjungle`। পরে আর বদলানো যায় না।
   - **Minimum API Level:** 24 বা তার বেশি।
   - **Scripting Backend:** IL2CPP, আর **ARM64**-এ টিক দিন। প্লে স্টোরে এটা লাগবেই।
3. **Publishing Settings → Keystore Manager** থেকে নতুন keystore বানান।
   - ⚠️ keystore ফাইল আর পাসওয়ার্ড হারাবেন না, আর GitHub-এ আপলোড করবেন না। হারালে অ্যাপ আর আপডেট দিতে পারবেন না।
4. ফোনে টেস্ট করতে চাইলে USB দিয়ে ফোন লাগিয়ে **Build And Run** চাপুন। আগে ফোনে Developer Options আর USB debugging চালু করে নিতে হবে।
5. প্লে স্টোরের জন্য **Build App Bundle (Google Play)**-এ টিক দিয়ে **Build** চাপুন। `.aab` ফাইল তৈরি হবে।
6. [play.google.com/console](https://play.google.com/console)-এ গিয়ে অ্যাপ তৈরি করে `.aab` আপলোড করুন। অ্যাকাউন্ট খুলতে একবার $25 লাগে।

## পিসি ছাড়া GitHub থেকে APK বানানো (GitHub Actions)

এই রিপোতে একটা অটোমেটিক বিল্ড সেটআপ আছে (`.github/workflows/build-android.yml`)। এটা GitHub-এর নিজের সার্ভারে Unity চালিয়ে APK বানিয়ে দেয়।

### একবারের কাজ: Unity লাইসেন্স (যেকোনো একটা কম্পিউটারে, একবারই লাগবে)

Unity-র ফ্রি লাইসেন্স ফাইল (`.ulf`) একবার কোনো কম্পিউটারে বানাতে হয়। বন্ধুর পিসি বা সাইবার ক্যাফেও চলবে।

1. কম্পিউটারে **Unity Hub** ইনস্টল করে নিজের Unity অ্যাকাউন্টে লগইন করুন।
2. **Preferences (Settings) → Licenses → Add → Get a free personal license** চাপুন।
3. এই ফাইলটা খুঁজে বের করুন (ফোল্ডারটা লুকানো থাকতে পারে):
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - Mac: `/Library/Application Support/Unity/Unity_lic.ulf`
4. ফাইলটা Notepad দিয়ে খুলে পুরো লেখা কপি করুন।
5. কাজ শেষে Unity Hub থেকে **Sign out** করুন।

### GitHub-এ ৩টা Secret যোগ করা (ফোন থেকেও হয়)

রিপোতে **Settings → Secrets and variables → Actions → New repository secret** চাপুন, তারপর এই ৩টা যোগ করুন:

| Name | Secret (মান) |
|---|---|
| `UNITY_LICENSE` | `.ulf` ফাইলের পুরো লেখা |
| `UNITY_EMAIL` | Unity অ্যাকাউন্টের ইমেইল |
| `UNITY_PASSWORD` | Unity অ্যাকাউন্টের পাসওয়ার্ড |

Secret কেউ দেখতে পায় না, এমনকি আপনিও পরে আর দেখতে পাবেন না। তাই নিরাপদ।

### APK বানানো আর নামানো

1. রিপোতে **Actions** ট্যাবে যান, তারপর **Build Android APK → Run workflow** চাপুন।
2. ২০–৪০ মিনিট অপেক্ষা করুন। প্রথমবার সবচেয়ে বেশি সময় লাগে।
3. সবুজ ✓ চিহ্ন আসলে রানটায় ঢুকুন। নিচে **Artifacts**-এ **UnicornJungleDash-APK** থাকবে, সেটা ডাউনলোড করুন।
4. zip খুলে `.apk` ফোনে ইনস্টল করুন। ফোনে "Install unknown apps" অনুমতি দিতে হবে।

লাল ✗ আসলে রানে ঢুকে লাল ধাপের লেখা কপি করে আমাকে পাঠান।

এই APK টেস্টের জন্য। প্লে স্টোরের `.aab` বানাতে নিজের keystore লাগবে।

## ৫. GitHub-এ রাখা

এই ফোল্ডারে আগে থেকেই `.gitignore` আছে, তাই Unity-র বড় অপ্রয়োজনীয় ফোল্ডার (Library, Temp, Build) আর keystore আপলোড হবে না।

```
cd unicorn-jungle-dash
git remote add origin https://github.com/arifulislam50/unicorn-jungle-dash.git
git push -u origin main
```

GitHub Desktop ব্যবহার করলে **File → Add local repository** দিয়ে ফোল্ডারটা যোগ করে **Publish repository** চাপুন।

## ৬. নিজে বদলানো

| কী বদলাবেন | কোথায় |
|---|---|
| লেভেলের গতি, ফাঁকের মাপ, বাধার সংখ্যা, দৈর্ঘ্য | `Assets/Scripts/LevelTheme.cs` |
| নতুন লেভেল | `LevelTheme.cs`-এ `All` তালিকায় আরেকটা যোগ করুন |
| লাফের উচ্চতা, ওড়ার সময় | `UnicornController.cs`-এর একদম ওপরে |
| ইউনিকর্নের দাম আর রং | `GameManager.cs` → `SkinPrices`, `SkinColors` |

## ৭. আমেরিকার জন্য মনে রাখুন

১৩ বছরের কম বয়সী বাচ্চারা খেললে আমেরিকার COPPA আইন আর প্লে স্টোরের Families পলিসি মানতে হবে। বিজ্ঞাপন দিলে শুধু Google-এর অনুমোদিত, বাচ্চাদের জন্য নিরাপদ অ্যাড নেটওয়ার্ক ব্যবহার করবেন।
