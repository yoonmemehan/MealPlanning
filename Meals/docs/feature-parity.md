# Source feature mapping

| Source capability | Combined location | Verification |
| --- | --- | --- |
| Customer registration/login | Auth controller + shared API auth | API registration, MVC role routing |
| Profile, password, preferences | Profile screens + UserProfileService | Profile/preference checks; password format self-test |
| Menus/recommendations | Menu screen + RecommendationService | Published menu reaches customer; draft hidden |
| Orders, edits, cancellation | Menu and Order screens + UserOrderService | Quantity, dish role, cancellation, cutoff checks |
| QR/history | Order screens | Owner access, other-user rejection, rendered ticket/history |
| Feedback | My Orders + feedback API | Rating validation, feedback after pickup, dashboard |
| Staff account management | AdminAccount | Creation, deactivation, token invalidation |
| Food management | AdminFood + food API | Shared foods load; original food-update API retained |
| Menu creation/edit/publish | AdminMenu + MenuService | Save, publish, draft visibility |
| Dashboard/feedback analytics | AdminDashboard | Revenue/rating data and browser rendering |
| Cooking summary | KitchenPanel/Summary | Shared order totals |
| CSV/Excel export | KitchenPanel export actions | Nonempty downloads |
| QR/manual check-in | KitchenPanel/Checkin + QrCheckinService | Payment required, collection, duplicate/skipped rejection |
| Payment confirmation | KitchenPanel/Checkin | CASH/KPAY and concurrent pickup exactly once |

The two source DTO families remain namespaced separately to preserve their wire contracts, but both use the single root EF model. Original source directories and zip archives remain unchanged. This is a feature migration, not a redesign of the source screens.

Not verified against original data: real account login, historical totals, source image locations, and real menus/orders. The configured original database is missing locally. The development database and synthetic tests provide functional verification while preserving that distinction.
