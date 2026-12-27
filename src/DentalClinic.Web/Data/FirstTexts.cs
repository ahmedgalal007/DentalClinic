namespace DentalClinic.Web.Data;

/// <summary>
/// The texts of a new database. After that, staff change them in the admin, and changes here have no effect.
/// They are general knowledge about dentistry, not the doctor's own words, so each page waits for the doctor's approval.
/// </summary>
public static class FirstTexts
{
  public static ClinicSettings Settings => new()
  {
    AddressAr = "14 شارع الملازم بسيوني، برج ريجنسي استايل",
    AddressEn = "14 El-Molazem Bassiouny Street, Regency Style Tower",
    LandmarkAr = "ناصية فندق ريجينسي وناصية مطعم بازوكا",
    LandmarkEn = "On the corner of the Regency Hotel and Bazooka restaurant",
    Phone = "01005229681",
    WhatsApp = "01005229681",
    SecondPhone = "01555543164",
    WorkingDays =
    [
      new(DayOfWeek.Thursday, new(18, 0), new(22, 0)),
      new(DayOfWeek.Friday, new(18, 0), new(22, 0)),
      new(DayOfWeek.Saturday, new(18, 0), new(22, 0))
    ],
    HomeAr = HomeAr,
    HomeEn = HomeEn
  };

  private static HomeText HomeAr => new()
  {
    Needs =
    [
      new("سن واحد مفقود", "زرعة فوقها تاج، أو كوبري يستند على السنّين المجاورين."),
      new("سن مكسور أو ضعيف", "تاج يغطي السن ويحميه، بعد علاج الجذور إذا احتاج."),
      new("عدة أسنان مفقودة", "كوبري أو زرعات أو طقم جزئي، حسب عدد الأسنان ومكانها."),
      new("فقدان كل الأسنان", "طقم كامل متحرك، ويمكن تثبيته على زرعات في بعض الحالات."),
      new("ألم أو تسوس", "نحدد السبب أولًا، ثم نعالج السن للحفاظ عليه كلما أمكن.")
    ],
    Faqs =
    [
      new("هل زراعة الأسنان مؤلمة؟", "تُجرى عادة تحت تخدير موضعي. قد تشعر ببعض الألم أو التورم في الأيام التالية، ويصف لك الطبيب المسكن المناسب."),
      new("ما الفرق بين الكوبري والزراعة؟", "الكوبري يستند على الأسنان المجاورة بعد تحضيرها. الزرعة تقف وحدها داخل العظم ولا تحتاج إلى تحضير الأسنان المجاورة."),
      new("كم زيارة تحتاج التيجان؟", "زيارتان في الغالب: تحضير السن وأخذ المقاس، ثم تركيب التاج. بعض الحالات تحتاج أكثر."),
      new("هل أتعوّد على الطقم المتحرك؟", "يحتاج أغلب الناس إلى بضعة أسابيع للتعود على الأكل والكلام به، مع زيارات بسيطة لضبطه.")
    ]
  };

  private static HomeText HomeEn => new()
  {
    Needs =
    [
      new("One missing tooth", "An implant with a crown, or a bridge held by the teeth on both sides."),
      new("A broken or weak tooth", "A crown that covers and protects it, after root canal treatment if it needs one."),
      new("Several missing teeth", "A bridge, implants or a partial denture, depending on how many and where."),
      new("No teeth left", "A complete denture, which can be fixed on implants in some cases."),
      new("Pain or decay", "We find the cause first, then treat the tooth and keep it whenever possible.")
    ],
    Faqs =
    [
      new("Does getting an implant hurt?", "It is usually done under local anaesthetic. You may have some pain or swelling in the following days, and the dentist prescribes a suitable painkiller."),
      new("What is the difference between a bridge and an implant?", "A bridge is held by the neighbouring teeth, which are prepared for it. An implant stands alone in the bone, and the neighbouring teeth stay as they are."),
      new("How many visits does a crown take?", "Usually two: one to prepare the tooth and take the impression, and one to fit the crown. Some cases need more."),
      new("Will I get used to a denture?", "Most people need a few weeks to eat and speak comfortably with it, with short visits to adjust it.")
    ]
  };

  private static List<CompareRow> CompareAr =>
  [
    new("هل يُخلع؟", "ثابتة", "ثابت", "يُخلع للتنظيف"),
    new("الأسنان المجاورة", "لا تُبرد", "تُبرد لتحمل الكوبري", "تحمل مشابك التثبيت"),
    new("الجراحة", "نعم", "لا", "لا"),
    new("المدة المعتادة", "عدة أشهر", "أسابيع قليلة", "أسابيع قليلة")
  ];

  private static List<CompareRow> CompareEn =>
  [
    new("Do you take it out?", "No, it is fixed", "No, it is fixed", "Yes, for cleaning"),
    new("Neighbouring teeth", "Stay as they are", "Are reduced to hold it", "Hold its clasps"),
    new("Surgery", "Yes", "No", "No"),
    new("Usual time", "Several months", "A few weeks", "A few weeks")
  ];

  public static List<Treatment> Treatments =>
  [
    new()
    {
      Slug = "dental-implants",
      Order = 1,
      Ar = new()
      {
        Name = "زراعة الأسنان",
        Heading = "زراعة الأسنان في الإسكندرية",
        Summary = "الزرعة جذر معدني صغير يوضع في عظم الفك مكان السن المفقود، ثم يُركّب فوقه تاج يشبه السن الطبيعي ولا يُخلع.",
        SearchDescription = "زراعة الأسنان في العصافرة بحري بالإسكندرية مع د. محمد جلال: الخطوات والمدة، ومن تناسبه الزراعة، والفرق بينها وبين الكوبري.",
        Steps =
        [
          new("الكشف والأشعة", "نقيس العظم ونراجع حالتك الصحية وأدويتك."),
          new("وضع الزرعة", "تحت تخدير موضعي في الغالب، وتعود إلى بيتك في اليوم نفسه."),
          new("التئام العظم", "من ثلاثة إلى ستة أشهر عادة حتى تثبت الزرعة في العظم."),
          new("تركيب التاج", "نأخذ المقاس، ثم نثبت التاج بلون أسنانك.")
        ],
        GoodFor = ["فقدت سنًا أو أكثر واكتمل نمو الفك", "كانت لثتك سليمة أو عولجت", "كان العظم كافيًا، أو يمكن تعويضه"],
        TellFirst = ["كنت مدخنًا", "كان لديك سكر غير منتظم", "كنت تتناول أدوية للهشاشة أو للسيولة", "سبق لك علاج إشعاعي في الرأس أو الرقبة"],
        Compare = CompareAr,
        Faqs =
        [
          new("هل الزراعة مؤلمة؟", "تُجرى عادة تحت تخدير موضعي. قد يظهر ألم أو تورم بسيط في الأيام التالية، ويصف لك الطبيب المسكن المناسب."),
          new("كم تدوم الزرعة؟", "قد تدوم سنوات طويلة مع التنظيف اليومي والمتابعة. التدخين والتهاب اللثة يزيدان احتمال فقدانها."),
          new("كم تكلفة زراعة الأسنان؟", "تتوقف على عدد الزرعات ونوعها وحاجة العظم إلى تعويض. اسأل عن التكلفة بعد الكشف والأشعة."),
          new("هل أبقى دون سن خلال فترة الالتئام؟", "يمكن في كثير من الحالات تركيب سن مؤقت. اسأل عنه في زيارة الكشف.")
        ]
      },
      En = new()
      {
        Name = "Dental implants",
        Heading = "Dental implants in Alexandria",
        Summary = "An implant is a small metal root placed in the jawbone where a tooth is missing. A crown that looks like a natural tooth is then fixed on it.",
        SearchDescription = "Dental implants in Asafra Bahri, Alexandria, with Dr. Mohamed Galal: steps, healing time, who they suit, and how they compare with a bridge.",
        Steps =
        [
          new("Examination and X-ray", "We measure the bone and go through your health and medicines."),
          new("Placing the implant", "Usually under local anaesthetic. You go home the same day."),
          new("Healing", "Usually three to six months, until the bone holds the implant firmly."),
          new("Fitting the crown", "We take the impression, then fix a crown in the colour of your teeth.")
        ],
        GoodFor = ["you lost one or more teeth and your jaw has finished growing", "your gums are healthy or have been treated", "there is enough bone, or it can be built up"],
        TellFirst = ["you smoke", "you have diabetes that isn't well controlled", "you take medicines for osteoporosis or to thin the blood", "you had radiotherapy to the head or neck"],
        Compare = CompareEn,
        Faqs =
        [
          new("Do implants hurt?", "They are usually placed under local anaesthetic. There can be mild pain or swelling in the following days, and the dentist prescribes a suitable painkiller."),
          new("How long does an implant last?", "It can last for many years with daily cleaning and check-ups. Smoking and gum disease make losing it more likely."),
          new("How much does an implant cost?", "It depends on how many you need, their type, and whether bone has to be built up. Ask about the cost after the examination and X-ray."),
          new("Will I have a gap while it heals?", "In many cases a temporary tooth can be fitted. Ask about it at the examination.")
        ]
      }
    },
    new()
    {
      Slug = "dental-crowns",
      Order = 2,
      Ar = new()
      {
        Name = "تيجان الأسنان",
        Heading = "تيجان الأسنان (الطربوش) في الإسكندرية",
        Summary = "التاج، أو الطربوش، غطاء ثابت بشكل السن ولونه. يحمي السن الضعيف أو المكسور ويعيد له شكله وقوته في المضغ.",
        SearchDescription = "تركيب تيجان الأسنان (الطربوش) في العصافرة بحري بالإسكندرية مع د. محمد جلال: متى تحتاج التاج، والخطوات، والزيركون والبورسلين.",
        Steps =
        [
          new("الكشف", "نفحص السن والجذر، ونعالج التسوس أو الجذور أولًا إذا لزم."),
          new("تحضير السن", "نبرد طبقة من السن تحت تخدير موضعي ليتسع المكان للتاج."),
          new("المقاس واللون", "نأخذ المقاس ونختار اللون، ونركب تاجًا مؤقتًا."),
          new("التثبيت", "نجرب التاج ونضبط العضة ثم نثبته.")
        ],
        GoodFor = ["كان السن مكسورًا أو به حشو كبير", "عولجت جذور السن وأصبح أضعف", "كان السن يحمل كوبري أو كانت هناك زرعة تحتاج إلى تاج"],
        TellFirst = ["كنت تضغط على أسنانك أثناء النوم", "كان السن يؤلمك مع البارد أو عند المضغ", "كانت لثتك تنزف", "كان لديك حساسية من معدن"],
        Faqs =
        [
          new("ما الفرق بين الزيركون والبورسلين؟", "الزيركون مادة بيضاء قوية بلا معدن. البورسلين قد يكون فوق معدن أو بدونه. يختار الطبيب حسب مكان السن وقوة العضة وما تفضله."),
          new("كم يدوم التاج؟", "سنوات طويلة في الغالب. يعتمد ذلك على نظافة حافة التاج عند اللثة وعلى عادات مثل الضغط على الأسنان."),
          new("هل يتسوس السن تحت التاج؟", "نعم، يمكن أن يتسوس عند الحافة. نظّف مكان التقاء التاج باللثة يوميًا وراجع الطبيب بانتظام.")
        ]
      },
      En = new()
      {
        Name = "Dental crowns",
        Heading = "Dental crowns in Alexandria",
        Summary = "A crown is a fixed cover with the shape and colour of a tooth. It protects a weak or broken tooth and lets you chew on it again.",
        SearchDescription = "Dental crowns in Asafra Bahri, Alexandria, with Dr. Mohamed Galal: when you need one, the steps, and zirconia or porcelain.",
        Steps =
        [
          new("Examination", "We check the tooth and its root, and treat decay or the root canal first if needed."),
          new("Preparing the tooth", "Under local anaesthetic, we take off a layer to make room for the crown."),
          new("Impression and colour", "We take the impression, choose the colour and fit a temporary crown."),
          new("Fitting", "We try the crown, adjust the bite and fix it.")
        ],
        GoodFor = ["the tooth is broken or has a large filling", "it had root canal treatment and became weaker", "it holds a bridge, or an implant needs its crown"],
        TellFirst = ["you grind your teeth at night", "the tooth hurts with cold or when chewing", "your gums bleed", "you are allergic to a metal"],
        Faqs =
        [
          new("Zirconia or porcelain?", "Zirconia is a strong white material without metal. Porcelain comes with or without metal under it. The choice depends on where the tooth is, how hard you bite and what you prefer."),
          new("How long does a crown last?", "Usually many years. It depends on keeping its edge at the gum clean, and on habits such as grinding."),
          new("Can a tooth decay under a crown?", "Yes, at the edge. Clean where the crown meets the gum every day, and have regular check-ups.")
        ]
      }
    },
    new()
    {
      Slug = "dental-bridges",
      Order = 3,
      Ar = new()
      {
        Name = "كباري الأسنان",
        Heading = "كوبري الأسنان في الإسكندرية",
        Summary = "الكوبري تعويض ثابت لسن مفقود أو أكثر. يستند على السنّين المجاورين للفراغ، ولا تخلعه للتنظيف.",
        SearchDescription = "تركيب كوبري الأسنان في العصافرة بحري بالإسكندرية مع د. محمد جلال: متى يناسبك، والخطوات، والفرق بينه وبين الزراعة.",
        Steps =
        [
          new("الكشف والأشعة", "نتأكد أن الأسنان المجاورة تتحمل الكوبري."),
          new("تحضير الأسنان", "نبرد السنّين الحاملين تحت تخدير موضعي ونأخذ المقاس."),
          new("كوبري مؤقت", "يحمي الأسنان ويغطي الفراغ حتى يجهز الكوبري."),
          new("التثبيت", "نجرب الكوبري ونضبط العضة ثم نثبته.")
        ],
        GoodFor = ["فقدت سنًا أو سنين متجاورين", "كانت الأسنان على جانبي الفراغ قوية", "كنت لا تريد الجراحة أو لا تناسبك"],
        TellFirst = ["كانت الأسنان المجاورة تتحرك", "كنت تضغط على أسنانك أثناء النوم", "كانت لثتك تنزف", "كان لديك حساسية من معدن"],
        Compare = CompareAr,
        Faqs =
        [
          new("كيف أنظف تحت الكوبري؟", "استخدم خيطًا مخصصًا للكباري أو فرشاة صغيرة بين الأسنان كل يوم، لأن الفرشاة العادية لا تصل إلى أسفله."),
          new("كم يدوم الكوبري؟", "سنوات طويلة في الغالب، إذا بقيت الأسنان الحاملة واللثة سليمة."),
          new("ماذا يحدث إذا تركت الفراغ؟", "قد تميل الأسنان المجاورة نحوه مع الوقت، ويصبح التعويض أصعب. اسأل الطبيب عن حالتك.")
        ]
      },
      En = new()
      {
        Name = "Dental bridges",
        Heading = "Dental bridges in Alexandria",
        Summary = "A bridge is a fixed replacement for one or more missing teeth. The teeth beside the gap hold it, and you don't take it out for cleaning.",
        SearchDescription = "Dental bridges in Asafra Bahri, Alexandria, with Dr. Mohamed Galal: when a bridge suits you, the steps, and how it compares with an implant.",
        Steps =
        [
          new("Examination and X-ray", "We make sure that the neighbouring teeth can carry the bridge."),
          new("Preparing the teeth", "Under local anaesthetic, we reduce the two teeth that hold it and take the impression."),
          new("Temporary bridge", "It protects the teeth and covers the gap until the bridge is ready."),
          new("Fitting", "We try the bridge, adjust the bite and fix it.")
        ],
        GoodFor = ["you lost one tooth, or two next to each other", "the teeth on both sides of the gap are strong", "you don't want surgery, or it doesn't suit you"],
        TellFirst = ["the neighbouring teeth are loose", "you grind your teeth at night", "your gums bleed", "you are allergic to a metal"],
        Compare = CompareEn,
        Faqs =
        [
          new("How do I clean under a bridge?", "Use bridge floss or a small brush between the teeth every day. A normal toothbrush doesn't reach under it."),
          new("How long does a bridge last?", "Usually many years, as long as the teeth that hold it and the gums stay healthy."),
          new("What happens if I leave the gap?", "The teeth beside it can lean into it over time, which makes replacing the tooth harder. Ask the dentist about your case.")
        ]
      }
    },
    new()
    {
      Slug = "dentures",
      Order = 4,
      Ar = new()
      {
        Name = "أطقم الأسنان",
        Heading = "أطقم الأسنان المتحركة في الإسكندرية",
        Summary = "الطقم المتحرك يعوّض الأسنان المفقودة وتخلعه للتنظيف. الكامل يعوّض كل أسنان الفك، والجزئي يعوّض بعضها.",
        SearchDescription = "أطقم الأسنان الكاملة والجزئية في العصافرة بحري بالإسكندرية مع د. محمد جلال: أي نوع يناسبك، والخطوات، والعناية بالطقم.",
        Steps =
        [
          new("الكشف", "نفحص اللثة والعظم والأسنان الباقية، ونختار نوع الطقم."),
          new("المقاسات", "نأخذ مقاس الفكين ونسجل العضة."),
          new("التجربة", "تجرب الطقم على الشمع وترى الشكل واللون قبل تصنيعه."),
          new("التسليم والضبط", "نسلمك الطقم، ثم نضبط أي مكان يؤلمك في زيارات قصيرة.")
        ],
        GoodFor = ["فقدت عدة أسنان أو كل أسنانك", "كنت لا تريد الجراحة أو لا تناسبك", "كنت تحتاج إلى حل في أسابيع"],
        TellFirst = ["كان فمك جافًا أو كنت تتناول أدوية تسبب الجفاف", "كانت لديك قرحة لا تلتئم", "كان لديك طقم قديم أصبح واسعًا", "كان لديك حساسية من الأكريل أو من معدن"],
        Faqs =
        [
          new("هل أنام بالطقم؟", "الأفضل غالبًا أن تخلعه ليلًا لترتاح اللثة، إلا إذا طلب منك الطبيب غير ذلك."),
          new("كيف أنظف الطقم؟", "اغسله بعد الأكل، ونظفه يوميًا بفرشاة ناعمة ومنظف مخصص للأطقم، واحفظه في الماء عندما تخلعه."),
          new("لماذا أصبح الطقم واسعًا؟", "يتغير شكل العظم واللثة مع الوقت. راجع الطبيب لضبطه أو تبطينه بدلًا من الاعتماد على اللاصق.")
        ]
      },
      En = new()
      {
        Name = "Dentures",
        Heading = "Dentures in Alexandria",
        Summary = "A denture replaces missing teeth, and you take it out for cleaning. A complete one replaces all the teeth of a jaw, and a partial one replaces some.",
        SearchDescription = "Complete and partial dentures in Asafra Bahri, Alexandria, with Dr. Mohamed Galal: which type suits you, the steps and daily care.",
        Steps =
        [
          new("Examination", "We check the gums, the bone and the remaining teeth, and choose the type."),
          new("Impressions", "We take impressions of both jaws and record the bite."),
          new("Trial", "You try the teeth in wax, and see their shape and colour before the denture is made."),
          new("Fitting and adjusting", "You get the denture, and short visits to adjust any place that hurts.")
        ],
        GoodFor = ["you lost several teeth, or all of them", "you don't want surgery, or it doesn't suit you", "you need a solution within weeks"],
        TellFirst = ["your mouth is dry, or your medicines make it dry", "you have a sore that doesn't heal", "your old denture has become loose", "you are allergic to acrylic or a metal"],
        Faqs =
        [
          new("Do I sleep with my denture?", "It is usually better to take it out at night so that the gums rest, unless your dentist tells you otherwise."),
          new("How do I clean it?", "Rinse it after meals, clean it every day with a soft brush and denture cleaner, and keep it in water when it is out."),
          new("Why has my denture become loose?", "Bone and gums change shape over time. Have it adjusted or relined instead of relying on adhesive.")
        ]
      }
    },
    new()
    {
      Slug = "dentures/complete",
      Order = 5,
      Ar = new()
      {
        Name = "طقم الأسنان الكامل",
        Heading = "طقم الأسنان الكامل في الإسكندرية",
        Summary = "يعوّض كل أسنان الفك العلوي أو السفلي أو كليهما. يستند على اللثة، ويمكن تثبيته على زرعات في بعض الحالات.",
        SearchDescription = "تركيب طقم أسنان كامل في العصافرة بحري بالإسكندرية مع د. محمد جلال: الخطوات، وفترة التعود، والطقم المثبت على زرعات.",
        Steps =
        [
          new("الكشف", "نفحص اللثة والعظم، ونحدد إن كانت هناك أسنان لا يمكن الاحتفاظ بها."),
          new("المقاسات والعضة", "نأخذ مقاس الفكين ونسجل العضة وشكل الابتسامة."),
          new("التجربة", "ترى الأسنان على الشمع وتوافق على الشكل واللون."),
          new("التسليم والضبط", "نسلمك الطقم ونضبطه في زيارات قصيرة.")
        ],
        GoodFor = ["فقدت كل أسنان الفك", "كان طقمك القديم واسعًا أو مكسورًا", "كنت تفضل حلًا بلا جراحة"],
        TellFirst = ["كان فمك جافًا", "كانت لديك قرحة لا تلتئم", "كنت تجد صعوبة في فتح الفم", "كان لديك حساسية من الأكريل"],
        Faqs =
        [
          new("هل يثبت الطقم السفلي مثل العلوي؟", "السفلي أقل ثباتًا في الغالب لأن مساحة استناده أصغر. قد تساعد الزرعات على تثبيته."),
          new("كم تستغرق فترة التعود؟", "بضعة أسابيع عند أغلب الناس. ابدأ بطعام لين وقطع صغيرة، وامضغ على الجانبين."),
          new("هل يمكن تركيب الطقم بعد الخلع مباشرة؟", "يمكن ذلك في بعض الحالات بطقم فوري، ويحتاج إلى ضبط بعد التئام اللثة.")
        ]
      },
      En = new()
      {
        Name = "Complete dentures",
        Heading = "Complete dentures in Alexandria",
        Summary = "A complete denture replaces all the teeth of the upper jaw, the lower jaw or both. It rests on the gums, and can be fixed on implants in some cases.",
        SearchDescription = "Complete dentures in Asafra Bahri, Alexandria, with Dr. Mohamed Galal: the steps, getting used to them, and dentures on implants.",
        Steps =
        [
          new("Examination", "We check the gums and bone, and whether any remaining teeth can't be kept."),
          new("Impressions and bite", "We take impressions of both jaws, and record the bite and the shape of your smile."),
          new("Trial", "You see the teeth in wax and approve their shape and colour."),
          new("Fitting and adjusting", "You get the denture, and we adjust it in short visits.")
        ],
        GoodFor = ["you lost all the teeth of a jaw", "your old denture is loose or broken", "you prefer a solution without surgery"],
        TellFirst = ["your mouth is dry", "you have a sore that doesn't heal", "you find it hard to open your mouth", "you are allergic to acrylic"],
        Faqs =
        [
          new("Does a lower denture hold as well as an upper one?", "Usually not, because it rests on a smaller area. Implants can help to hold it."),
          new("How long does it take to get used to it?", "A few weeks for most people. Start with soft food in small pieces, and chew on both sides."),
          new("Can I get a denture right after extractions?", "In some cases, with an immediate denture. It needs adjusting after the gums heal.")
        ]
      }
    },
    new()
    {
      Slug = "dentures/partial",
      Order = 6,
      Ar = new()
      {
        Name = "طقم الأسنان الجزئي",
        Heading = "طقم الأسنان الجزئي في الإسكندرية",
        Summary = "يعوّض بعض الأسنان المفقودة ويثبت بمشابك على الأسنان الباقية. تخلعه للتنظيف.",
        SearchDescription = "طقم الأسنان الجزئي المتحرك في العصافرة بحري بالإسكندرية مع د. محمد جلال: الأنواع والخطوات، والفرق بينه وبين الكوبري والزراعة.",
        Steps =
        [
          new("الكشف والأشعة", "نفحص الأسنان الباقية ونعالج ما يحتاج إلى علاج أولًا."),
          new("المقاسات", "نأخذ المقاس ونحدد مكان المشابك."),
          new("التجربة", "نتأكد من الثبات والعضة واللون."),
          new("التسليم والضبط", "تتعلم تركيبه وخلعه، ونضبطه إذا ضغط على اللثة.")
        ],
        GoodFor = ["فقدت عدة أسنان في أماكن مختلفة", "كانت لديك أسنان سليمة تحمل المشابك", "كنت لا تريد برد الأسنان أو الجراحة"],
        TellFirst = ["كانت أسنانك الباقية تتحرك", "كانت لثتك تنزف", "كان لديك حساسية من الأكريل أو من معدن"],
        Compare = CompareAr,
        Faqs =
        [
          new("هل تظهر المشابك؟", "قد تظهر حسب مكان الأسنان. توجد أنواع مرنة أو بلون اللثة تناسب بعض الحالات."),
          new("هل يضر الأسنان الباقية؟", "قد تتجمع حوله البكتيريا إذا لم يُنظف. نظّف الطقم والأسنان التي تحمله كل يوم."),
          new("هل يمكن إضافة سن إليه لاحقًا؟", "يمكن ذلك في بعض الأنواع. اسأل الطبيب قبل اختيار النوع.")
        ]
      },
      En = new()
      {
        Name = "Partial dentures",
        Heading = "Partial dentures in Alexandria",
        Summary = "A partial denture replaces some missing teeth and is held by clasps on the remaining ones. You take it out for cleaning.",
        SearchDescription = "Partial dentures in Asafra Bahri, Alexandria, with Dr. Mohamed Galal: types, steps, and how they compare with a bridge and an implant.",
        Steps =
        [
          new("Examination and X-ray", "We check the remaining teeth, and first treat those that need it."),
          new("Impressions", "We take the impression and plan where the clasps go."),
          new("Trial", "We check the hold, the bite and the colour."),
          new("Fitting and adjusting", "You learn to put it in and take it out, and we adjust it if it presses on the gum.")
        ],
        GoodFor = ["you lost several teeth in different places", "you have healthy teeth that can hold the clasps", "you don't want teeth reduced, or surgery"],
        TellFirst = ["your remaining teeth are loose", "your gums bleed", "you are allergic to acrylic or a metal"],
        Compare = CompareEn,
        Faqs =
        [
          new("Can people see the clasps?", "Sometimes, depending on where the teeth are. Flexible or gum-coloured types suit some cases."),
          new("Does it harm the remaining teeth?", "Bacteria can collect around it if it isn't cleaned. Clean the denture and the teeth that hold it every day."),
          new("Can a tooth be added later?", "With some types, yes. Ask the dentist before choosing one.")
        ]
      }
    },
    new()
    {
      Slug = "dental-treatment",
      Order = 7,
      Ar = new()
      {
        Name = "علاج الأسنان",
        Heading = "علاج الأسنان في الإسكندرية",
        Summary = "نعالج التسوس والألم بالحشو أو بعلاج الجذور، ونحافظ على السن الطبيعي كلما أمكن قبل التفكير في تعويضه.",
        SearchDescription = "علاج الأسنان في العصافرة بحري بالإسكندرية مع د. محمد جلال: الحشو وعلاج الجذور، ومتى تحتاج كلًا منهما.",
        Steps =
        [
          new("الكشف", "نسألك عن الألم ونفحص السن، ونطلب أشعة إذا لزم."),
          new("تحديد العلاج", "حشو للتسوس المحدود، أو علاج جذور إذا وصل التسوس إلى العصب."),
          new("العلاج", "تحت تخدير موضعي في الغالب."),
          new("الحماية", "قد يحتاج السن الضعيف إلى تاج بعد علاج الجذور.")
        ],
        GoodFor = ["كنت تشعر بألم مع البارد أو الساخن أو الحلو", "كان لديك تسوس أو حشو مكسور", "كان السن يؤلمك عند المضغ"],
        TellFirst = ["كان لديك تورم في الوجه أو حرارة", "كنتِ حاملًا", "كان لديك حساسية من دواء أو من البنج", "كنت تتناول أدوية للسيولة"],
        Faqs =
        [
          new("هل علاج الجذور مؤلم؟", "يُجرى عادة تحت تخدير موضعي. قد يبقى ألم بسيط عند المضغ لبضعة أيام."),
          new("هل أخلع السن أم أعالجه؟", "نحاول الاحتفاظ بالسن الطبيعي إذا بقي منه ما يكفي. يقرر الطبيب بعد الكشف والأشعة."),
          new("متى أذهب إلى الطوارئ؟", "إذا كان لديك تورم يزداد بسرعة، أو صعوبة في البلع أو التنفس، فاذهب إلى أقرب مستشفى فورًا.")
        ]
      },
      En = new()
      {
        Name = "Dental treatment",
        Heading = "Dental treatment in Alexandria",
        Summary = "We treat decay and pain with a filling or root canal treatment, and keep the natural tooth whenever possible before thinking of replacing it.",
        SearchDescription = "Dental treatment in Asafra Bahri, Alexandria, with Dr. Mohamed Galal: fillings and root canal treatment, and when you need each.",
        Steps =
        [
          new("Examination", "We ask about the pain, check the tooth, and take an X-ray if needed."),
          new("Choosing the treatment", "A filling for limited decay, or root canal treatment if it has reached the nerve."),
          new("Treatment", "Usually under local anaesthetic."),
          new("Protection", "A weak tooth may need a crown after root canal treatment.")
        ],
        GoodFor = ["you feel pain with cold, hot or sweet things", "you have decay or a broken filling", "the tooth hurts when you chew"],
        TellFirst = ["your face is swollen or you have a fever", "you are pregnant", "you are allergic to a medicine or an anaesthetic", "you take medicines to thin the blood"],
        Faqs =
        [
          new("Does root canal treatment hurt?", "It is usually done under local anaesthetic. The tooth can stay slightly sore when chewing for a few days."),
          new("Should the tooth be treated or taken out?", "We try to keep a natural tooth if enough of it is left. The dentist decides after the examination and X-ray."),
          new("When is it an emergency?", "If swelling grows quickly, or you find it hard to swallow or breathe, go to the nearest hospital at once.")
        ]
      }
    }
  ];
}
