(function () {
  const LANG_KEY = 'sc_lang';
  const dict = {
    en: {
      // Landing
      'sys_operational': 'System Operational',
      'hero_badge': 'Workplace Dining & Wellness Platform',
      'hero_title_1': 'Smart, Healthy & Efficient',
      'hero_title_2': 'Corporate Canteen Dining',
      'hero_sub': 'Streamline daily meal pre-orders, automate allergy & dietary alerts, and enable instant QR check-in across your organization.',
      'staff_console': 'Staff Console',
      'admin_portal_title': 'Admin & Kitchen Portal',
      'admin_portal_desc': 'Manage menus, cooking quantities, Excel/CSV exports, accounts, and live QR verification.',
      'admin_portal_cta': 'Sign in to Staff Console',
      'member_portal': 'Member Portal',
      'user_portal_title': 'Employee & Customer Portal',
      'user_portal_desc': 'Browse daily menus, receive smart dietary recommendations, pre-order meals, and view QR tickets.',
      'user_portal_cta': 'Sign in as Employee / Guest',
      'trust_security': 'Role-Based Security',
      'trust_dietary': 'Private Dietary Alerts',
      'trust_qr': 'Contactless QR Pickup',

      // Auth
      'welcome_back': 'Welcome Back',
      'login_sub': 'Sign in with your Employee ID or Gmail address',
      'emp_or_gmail': 'Employee ID or Gmail',
      'password': 'Password',
      'forgot_pw': 'Forgot password?',
      'sign_in': 'Sign In',
      'no_account': "Don't have an account? (External Customer)",
      'create_account': 'Create Account',
      'create_cust_account': 'Create Customer Account',
      'signup_sub': 'Register to pre-order meals and get QR tickets',
      'full_name': 'Full Name',
      'gmail_addr': 'Gmail Address',
      'phone_num': 'Phone Number',
      'create_pw': 'Create Password',
      'confirm_pw': 'Confirm Password',
      'already_account': 'Already have an account?',
      'back_to_signin': 'Back to Sign In',

      // Sidebar & Layout
      'nav_workspace': 'WORKSPACE',
      'nav_operations': 'OPERATIONS',
      'nav_personal': 'PERSONAL',
      'nav_explore_menus': 'Explore menus',
      'nav_my_orders': 'My orders',
      'my_orders_title': 'My Orders',
      'my_orders_sub': 'Track your order history and meal ratings',
      'qr_tickets_title': 'QR Tickets',
      'qr_tickets_sub': 'Your active meal pickup QR tickets',
      'nav_order_history': 'Order History',
      'nav_payment_history': 'Payment History',
      'order_history_title': 'Order History',
      'order_history_sub': 'All your meal orders and payment statuses',
      'payment_history_title': 'Payment History',
      'payment_history_sub': 'Your payment and refund records',
      'th_date': 'Date',
      'th_order_code': 'Order Code',
      'th_dish': 'Dish',
      'th_method': 'Method',
      'th_amount': 'Amount',
      'th_status': 'Status',
      'nav_qr_tickets': 'QR Tickets',
      'nav_dietary': 'Dietary preferences',
      'nav_my_account': 'My account',
      'nav_overview': 'Overview',
      'nav_accounts': 'Accounts & access',
      'nav_food_cat': 'Food catalogue',
      'nav_menus_pub': 'Menus & publishing',
      'nav_cooking': 'Cooking summary',
      'nav_pickup': 'Pickup & payment',

      // Menu
      'menu_title': 'Daily & Upcoming Menu',
      'menu_sub': 'Filter by date and meal time to view smart recommendations',
      'scope_all': 'All',
      'scope_today': 'Today',
      'scope_this_week': 'This Week',
      'scope_upcoming': 'Upcoming',
      'all_dates': 'All Dates',
      'all_meals': 'All Meals',
      'breakfast': 'Breakfast',
      'lunch': 'Lunch',
      'order_now': 'Order Now',
      'cutoff_closed': 'Cutoff Closed',
      'free_covered': 'Free (Company Covered)',
      'dietary_profile_btn': 'Dietary Profile',
      'no_menu_title': 'No Menu Available (Holiday / Closed)',
      'no_menu_desc': 'Ordering is closed because no menu is scheduled for this date. Please check back later.',
      'disclaimer_text': 'Notice: These recommendations are for meal selection guidance only and are not a substitute for professional medical advice.',

      // Orders
      'orders_title': 'My Orders & QR Tickets',
      'orders_sub': 'Track active pickup tickets, order history, and meal ratings',
      'active_qr': 'Active QR Tickets',
      'order_history': 'Order History',
      'order_meal_btn': '+ Order Meal',
      'show_qr': 'Show QR',
      'no_orders_yet': 'No orders found yet.',
      'explore_menu_link': 'Explore Menu',
      'hf_confirmed': 'Confirmed',
      'hf_picked': 'Picked Up',
      'hf_cancelled': 'Cancelled',
      'hf_skipped': 'Skipped Meals',

      // Profile & Dietary
      'dietary_title': 'Dietary, Wellness & Allergy Profile',
      'dietary_sub': 'Private to your account. Hidden from Admin & Kitchen staff.',
      'allergies_title': 'Allergies (Red Alert)',
      'restrictions_title': 'Restrictions (Yellow Caution)',
      'wellness_title': 'Wellness Goals',
      'save_prefs': 'Save Preferences',
      'save_profile': 'Save Profile Changes',
      'change_pw': 'Change Password',
      'update_pw': 'Update Password',
      'cust_acc_details': 'Customer Account Details',
      'emp_acc_details': 'Employee Account Details',
      'personal_info': 'Personal Information',
      'read_only': 'Read Only',
      'editable': 'Editable',
      'dietary_profile_arrow': 'Dietary Profile →',
      'cur_pw': 'Current Password',
      'new_pw': 'New Password',
      'confirm_new_pw': 'Confirm New Password',
      'pw_policy_sub': 'Managed under Company Security Policy (8+ chars, Uppercase, Number & Symbol)',
      'pw_policy_badge': 'Password Policy',
      'policy_strength': 'Policy strength',
      'med_disclaimer_title': 'Medical Disclaimer',
      'med_disclaimer_1': 'Allergy alerts depend on the accuracy of your profile and food ingredient data. Always verify before eating.',
      'med_disclaimer_2': 'If you have severe allergies or medical conditions, please consult your doctor before ordering.',
      'med_disclaimer_3': 'The canteen is not liable for reactions resulting from ignored warnings or incomplete profile information.'
    },
    my: {
      // Landing
      'sys_operational': 'စနစ် ပုံမှန်အလုပ်လုပ်နေသည်',
      'hero_badge': 'လုပ်ငန်းခွင် စားသောက်မှုနှင့် ကျန်းမာရေးပလက်ဖောင်း',
      'hero_title_1': 'စမတ်ကျပြီး ကျန်းမာရေးနှင့်ညီညွတ်သော',
      'hero_title_2': 'ကုမ္ပဏီ ကန်တင်းစနစ်',
      'hero_sub': 'နေ့စဉ်ထမင်းဟင်း ကြိုတင်မှာယူခြင်း၊ ဓာတ်မတည့်မှု သတိပေးချက်များနှင့် QR ဖြင့် လွယ်ကူစွာ ထုတ်ယူနိုင်ပါသည်။',
      'staff_console': 'ဝန်ထမ်းစီမံခန့်ခွဲမှု',
      'admin_portal_title': 'Admin နှင့် မီးဖိုဆောင် Portal',
      'admin_portal_desc': 'မီနူးများ၊ ချက်ပြုတ်ရမည့်အရေအတွက်၊ Excel/CSV ထုတ်ယူခြင်းနှင့် QR စစ်ဆေးခြင်းများ ပြုလုပ်ရန်။',
      'admin_portal_cta': 'Staff Console သို့ ဝင်ရောက်ရန်',
      'member_portal': 'အသုံးပြုသူ Portal',
      'user_portal_title': 'ဝန်ထမ်းနှင့် ပြင်ပဧည့်သည် Portal',
      'user_portal_desc': 'နေ့စဉ်မီနူးများကြည့်ရန်၊ ကျန်းမာရေးအကြံပြုချက်များရယူရန်၊ ကြိုတင်မှာယူရန်နှင့် QR လက်မှတ်ကြည့်ရန်။',
      'user_portal_cta': 'ဝန်ထမ်း / ဧည့်သည်အဖြစ် ဝင်ရောက်ရန်',
      'trust_security': 'လုံခြုံစိတ်ချရသော စနစ်',
      'trust_dietary': 'ကိုယ်ရေးကိုယ်တာ ကျန်းမာရေးသတိပေးချက်',
      'trust_qr': 'QR ဖြင့် မြန်ဆန်စွာ ထုတ်ယူနိုင်မှု',

      // Auth
      'welcome_back': 'ပြန်လည်ကြိုဆိုပါတယ်',
      'login_sub': 'Employee ID သို့မဟုတ် Gmail ဖြင့် ဝင်ရောက်ပါ',
      'emp_or_gmail': 'Employee ID သို့မဟုတ် Gmail',
      'password': 'စကားဝှက် (Password)',
      'forgot_pw': 'စကားဝှက်မေ့နေပါသလား?',
      'sign_in': 'ဝင်ရောက်မည်',
      'no_account': 'အကောင့်မရှိသေးဘူးလား? (ပြင်ပဧည့်သည်)',
      'create_account': 'အကောင့်သစ်ဖွင့်မည်',
      'create_cust_account': 'ပြင်ပဧည့်သည် အကောင့်ဖွင့်ရန်',
      'signup_sub': 'အစားအစာ ကြိုတင်မှာယူရန်နှင့် QR လက်မှတ်ရယူရန် စာရင်းသွင်းပါ',
      'full_name': 'အမည်အပြည့်အစုံ',
      'gmail_addr': 'Gmail လိပ်စာ',
      'phone_num': 'ဖုန်းနံပါတ်',
      'create_pw': 'စကားဝှက်အသစ်သတ်မှတ်ပါ',
      'confirm_pw': 'စကားဝှက် ထပ်မံအတည်ပြုပါ',
      'already_account': 'အကောင့်ရှိပြီးသားလား?',
      'back_to_signin': 'Sign In သို့ ပြန်သွားရန်',

      // Sidebar & Layout
      'nav_workspace': 'လုပ်ငန်းခွင်',
      'nav_operations': 'လုပ်ငန်းဆောင်ရွက်မှု',
      'nav_personal': 'ကိုယ်ရေးကိုယ်တာ',
      'nav_explore_menus': 'မီနူးများ ကြည့်ရန်',
      'nav_my_orders': 'ကျွန်ုပ်၏ မှာယူမှုများ',
      'my_orders_title': 'ကျွန်ုပ်၏ မှာယူမှုများ',
      'my_orders_sub': 'သင့်၏ မှာယူမှုမှတ်တမ်းနှင့် အဆင့်သတ်မှတ်ချက်များ',
      'qr_tickets_title': 'QR လက်မှတ်များ',
      'qr_tickets_sub': 'အစားအစာထုတ်ယူရန် အသုံးပြုနိုင်သော QR လက်မှတ်များ',
      'nav_order_history': 'မှာယူမှု မှတ်တမ်း',
      'nav_payment_history': 'ငွေပေးချေမှု မှတ်တမ်း',
      'order_history_title': 'မှာယူမှု မှတ်တမ်း',
      'order_history_sub': 'သင့်၏ အစားအသောက် မှာယူမှုနှင့် ငွေပေးချေမှု အခြေအနေများ',
      'payment_history_title': 'ငွေပေးချေမှု မှတ်တမ်း',
      'payment_history_sub': 'သင့်၏ ငွေပေးချေမှုနှင့် ပြန်အမ်းငွေ မှတ်တမ်းများ',
      'th_date': 'ရက်စွဲ',
      'th_order_code': 'အော်ဒါကုဒ်',
      'th_dish': 'ဟင်းပွဲ',
      'th_method': 'ငွေပေးချေမှု',
      'th_amount': 'ပမာဏ',
      'th_status': 'အခြေအနေ',
      'nav_qr_tickets': 'QR လက်မှတ်များ',
      'nav_dietary': 'ကျန်းမာရေးနှင့် ဓာတ်မတည့်မှု',
      'nav_my_account': 'ကျွန်ုပ်၏အကောင့်',
      'nav_overview': 'ခြုံငုံသုံးသပ်ချက်',
      'nav_accounts': 'အကောင့်များ စီမံရန်',
      'nav_food_cat': 'အစားအစာစာရင်း',
      'nav_menus_pub': 'မီနူးများ ထုတ်ပြန်ရန်',
      'nav_cooking': 'ချက်ပြုတ်မှု အကျဉ်းချုပ်',
      'nav_pickup': 'QR စစ်ဆေးမှုနှင့် ငွေပေးချေမှု',

      // Menu
      'menu_title': 'နေ့စဉ်နှင့် လာမည့် မီနူးများ',
      'menu_sub': 'ရက်စွဲနှင့် အစားအစာအချိန်အလိုက် ရွေးချယ်ကြည့်ရှုပါ',
      'scope_all': 'အားလုံး',
      'scope_today': 'ယနေ့',
      'scope_this_week': 'ယခုအပတ်',
      'scope_upcoming': 'လာမည့်ရက်များ',
      'all_dates': 'ရက်စွဲအားလုံး',
      'all_meals': 'အချိန်အားလုံး',
      'breakfast': 'မနက်စာ',
      'lunch': 'နေ့လယ်စာ',
      'order_now': 'မှာယူမည်',
      'cutoff_closed': 'မှာယူချိန်ကုန်ဆုံးပြီ',
      'free_covered': 'အခမဲ့ (ကုမ္ပဏီမှ ကျခံသည်)',
      'dietary_profile_btn': 'ကျန်းမာရေးပရိုဖိုင်',
      'no_menu_title': 'မီနူးမရှိသေးပါ (ပိတ်ရက် / ယာယီပိတ်ထားသည်)',
      'no_menu_desc': 'ယနေ့အတွက် မီနူးမရှိသေးပါ။ နောက်မှ ပြန်လည်စစ်ဆေးပေးပါ။',
      'disclaimer_text': 'သတိပြုရန် - ဤအကြံပြုချက်များသည် အစားအသောက်ရွေးချယ်မှု အကူအညီသာဖြစ်ပြီး ဆေးဘက်ဆိုင်ရာ ဆရာဝန်အကြံပြုချက် အစားထိုးမဟုတ်ပါ။',

      // Orders
      'orders_title': 'ကျွန်ုပ်၏ မှာယူမှုများနှင့် QR လက်မှတ်များ',
      'orders_sub': 'လက်ရှိ QR လက်မှတ်များ၊ မှာယူမှုမှတ်တမ်းနှင့် အဆင့်သတ်မှတ်ချက်များ',
      'active_qr': 'လက်ရှိ QR လက်မှတ်များ',
      'order_history': 'မှာယူမှု မှတ်တမ်း',
      'order_meal_btn': '+ ထပ်မံမှာယူမည်',
      'show_qr': 'QR ပြရန်',
      'no_orders_yet': 'မှာယူထားသော မှတ်တမ်း မရှိသေးပါ။',
      'explore_menu_link': 'မီနူးကြည့်ရန်',
      'hf_confirmed': 'အတည်ပြုပြီး',
      'hf_picked': 'ထုတ်ယူပြီး',
      'hf_cancelled': 'ပယ်ဖျက်ပြီး',
      'hf_skipped': 'မစားပါ',

      // Profile & Dietary
      'dietary_title': 'ကျန်းမာရေး၊ အစားအသောက်နှင့် ဓာတ်မတည့်မှု',
      'dietary_sub': 'သင့်အကောင့်အတွက်သာ သီးသန့်ဖြစ်ပြီး Admin နှင့် မီးဖိုဆောင်မှ မမြင်နိုင်ပါ။',
      'allergies_title': 'ဓာတ်မတည့်မှုများ (အနီရောင် သတိပေးချက်)',
      'restrictions_title': 'ရှောင်ကြဉ်လိုသည်များ (အဝါရောင် သတိပေးချက်)',
      'wellness_title': 'ကျန်းမာရေး ရည်မှန်းချက်များ',
      'save_prefs': 'သိမ်းဆည်းမည်',
      'save_profile': 'အချက်အလက် သိမ်းဆည်းမည်',
      'change_pw': 'စကားဝှက် ပြောင်းလဲရန်',
      'update_pw': 'စကားဝှက် အသစ်ပြောင်းမည်',
      'cust_acc_details': 'ပြင်ပဧည့်သည် အကောင့်အချက်အလက်',
      'emp_acc_details': 'ဝန်ထမ်း အကောင့်အချက်အလက်',
      'personal_info': 'ကိုယ်ရေးအချက်အလက်',
      'read_only': 'ကြည့်ရှုရန်သာ',
      'editable': 'ပြင်ဆင်နိုင်သည်',
      'dietary_profile_arrow': 'ကျန်းမာရေးပရိုဖိုင် →',
      'cur_pw': 'လက်ရှိစကားဝှက်',
      'new_pw': 'စကားဝှက်အသစ်',
      'confirm_new_pw': 'စကားဝှက်အသစ် ထပ်မံအတည်ပြုပါ',
      'pw_policy_sub': 'ကုမ္ပဏီ လုံခြုံရေးမူဝါဒ (အနည်းဆုံး ၈ လုံး၊ စာလုံးကြီး၊ ဂဏန်းနှင့် သင်္ကေတ ပါဝင်ရမည်)',
      'pw_policy_badge': 'စကားဝှက် မူဝါဒ',
      'policy_strength': 'စကားဝှက် ခိုင်မာမှု',
      'med_disclaimer_title': 'ဆေးဘက်ဆိုင်ရာ သတိပေးချက်',
      'med_disclaimer_1': 'ဓာတ်မတည့်မှု သတိပေးချက်များသည် သင့်ပရိုဖိုင်နှင့် အစားအသောက်ပါဝင်ပစ္စည်း အချက်အလက်များ မှန်ကန်မှုအပေါ် မူတည်ပါသည်။ မစားမီ အမြဲစစ်ဆေးပါ။',
      'med_disclaimer_2': 'ပြင်းထန်သော ဓာတ်မတည့်မှု သို့မဟုတ် ရောဂါအခံရှိပါက မမှာယူမီ ဆရာဝန်နှင့် တိုင်ပင်ပါ။',
      'med_disclaimer_3': 'သတိပေးချက်များကို လျစ်လျူရှုခြင်း သို့မဟုတ် ပရိုဖိုင်အချက်အလက် မပြည့်စုံခြင်းကြောင့် ဖြစ်ပေါ်လာသော တုံ့ပြန်မှုများအတွက် ကန်တင်းမှ တာဝန်မယူပါ။'
    }
  };

  window.getAppLang = function () {
    return localStorage.getItem(LANG_KEY) || 'en';
  };

  window.setAppLang = function (lang) {
    localStorage.setItem(LANG_KEY, lang);
    applyAppLang(lang);
  };

  const prefEnMap = {
    'မြေပဲ Allergy': 'Peanut Allergy',
    'ပင်လယ်စာ / ပုစွန် Allergy': 'Seafood / Shrimp Allergy',
    'ကြက်ဥ Allergy': 'Egg Allergy',
    'နို့ထွက်ပစ္စည်း Allergy': 'Dairy / Milk Allergy',
    'အမဲသားမစား': 'No Beef',
    'ဝက်သားမစား': 'No Pork',
    'သတ်သတ်လွတ် (Vegetarian)': 'Vegetarian',
    'Halal': 'Halal',
    'အချိုလျှော့ (Low Sugar)': 'Low Sugar',
    'အငန်လျှော့ (Low Salt)': 'Low Salt',
    'အဆီလျှော့ (Low Oil)': 'Low Oil',
    'အစပ်ရှောင် (Low Spice)': 'Low Spice'
  };

  function applyAppLang(lang) {
    const t = dict[lang] || dict.en;
    document.querySelectorAll('[data-i18n]').forEach(el => {
      const key = el.getAttribute('data-i18n');
      if (t[key]) el.textContent = t[key];
    });
    document.querySelectorAll('[data-pref-name]').forEach(el => {
      const raw = el.getAttribute('data-pref-name');
      el.textContent = lang === 'en' ? (prefEnMap[raw] || raw) : raw;
    });
    document.querySelectorAll('[data-i18n-placeholder]').forEach(el => {
      const key = el.getAttribute('data-i18n-placeholder');
      if (t[key]) el.setAttribute('placeholder', t[key]);
    });
    document.querySelectorAll('.lang-toggle-btn').forEach(btn => {
      const isEn = btn.getAttribute('data-lang') === 'en';
      const active = (lang === 'en' && isEn) || (lang === 'my' && !isEn);
      btn.classList.toggle('bg-blue-600', active);
      btn.classList.toggle('text-white', active);
      btn.classList.toggle('shadow-sm', active);
      btn.classList.toggle('text-slate-600', !active);
      btn.classList.toggle('hover:text-slate-900', !active);
    });
  }

  document.addEventListener('DOMContentLoaded', function () {
    applyAppLang(window.getAppLang());
  });
})();
