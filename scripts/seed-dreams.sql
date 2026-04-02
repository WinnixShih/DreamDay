-- DreamLog 假資料 seed script
-- Emotion: Happy=0, Peaceful=1, Anxious=2, Fearful=3, Excited=4, Neutral=5
-- DreamType: Normal=0, Nightmare=1, LucidDream=2
-- 執行方式: docker exec -i dreamlog-postgres psql -U postgres -d dreamjournal < scripts/seed-dreams.sql

INSERT INTO "Dreams" ("Id", "ShortId", "Title", "Content", "DreamDate", "Emotion", "DreamType", "Tags", "IsPublic", "ResonanceCount", "CreatedAt", "UpdatedAt")
VALUES
  (
    gen_random_uuid(), 'dr001abc',
    '飛翔在雲端之上',
    '夢見自己站在一片廣闊的草地上，突然感到身體變得很輕，腳尖一踮就飛了起來。我穿越了白色的積雲，感受到涼爽的風從耳邊掠過。遠處有座發光的城市，建築物像是水晶一樣閃爍著藍色的光芒。我試著飛向那裡，卻發現距離永遠無法縮短，就在快要放棄的時候，醒來了。',
    '2026-03-28', 4, 0,
    ARRAY['飛翔', '自由', '城市', '冒險'],
    true, 12,
    NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days'
  ),
  (
    gen_random_uuid(), 'dr002abc',
    '被遺忘的圖書館',
    '我在一座巨大的古老圖書館迷路了。書架高到看不見頂，每一本書都散發出柔和的金色光芒。我隨手取下一本，書頁一翻開，文字竟然開始浮在空中，慢慢飛走。一個戴著圓眼鏡的老人出現在走廊盡頭，他說：「你一直在找的答案，就在你已經讀過的書裡。」然後就消失了。',
    '2026-03-27', 1, 0,
    ARRAY['圖書館', '書', '神秘', '智慧'],
    true, 28,
    NOW() - INTERVAL '4 days', NOW() - INTERVAL '4 days'
  ),
  (
    gen_random_uuid(), 'dr003abc',
    '海底的透明宮殿',
    '我在深海中漫步，但奇怪的是我可以自由呼吸。周圍是無數色彩斑斕的魚類，以及搖曳的珊瑚叢。前方出現了一座完全透明的宮殿，裡面空無一人，卻放著一把椅子和一杯茶，茶還是熱的。坐下來的瞬間，覺得一切都很平靜，彷彿這裡才是真正的家。',
    '2026-03-26', 1, 2,
    ARRAY['海洋', '宮殿', '清醒夢', '平靜'],
    true, 45,
    NOW() - INTERVAL '5 days', NOW() - INTERVAL '5 days'
  ),
  (
    gen_random_uuid(), 'dr004abc',
    '追逐我的黑影',
    '夢裡天色是黑灰色的，街道空曠寂靜。我感覺身後有什麼東西在跟著我，轉身卻什麼都沒有。跑起來以後，腳步聲越來越近，我拐進一條小巷，前方是死路。閉上眼睛等待，結果什麼都沒發生。睜開眼睛，發現那個影子就是我自己的影子。',
    '2026-03-25', 3, 1,
    ARRAY['惡夢', '追逐', '黑暗', '自我'],
    true, 67,
    NOW() - INTERVAL '6 days', NOW() - INTERVAL '6 days'
  ),
  (
    gen_random_uuid(), 'dr005abc',
    '與故人重逢的咖啡廳',
    '夢裡走進一家從來沒去過的咖啡廳，卻有一種熟悉的感覺。窗邊坐著一個很久沒聯絡的朋友，我們聊了很久，聊高中時的事，聊那些後來失聯的原因。分開前他說：「你還是老樣子。」我不知道這是褒是貶，但醒來之後莫名很想哭。',
    '2026-03-24', 0, 0,
    ARRAY['重逢', '友情', '回憶', '咖啡廳'],
    true, 89,
    NOW() - INTERVAL '7 days', NOW() - INTERVAL '7 days'
  ),
  (
    gen_random_uuid(), 'dr006abc',
    '時光倒流的教室',
    '我回到了國中的教室，但我知道自己現在是成年人。坐在同學旁邊，卻叫不出他們的名字。老師在黑板上寫的題目我全都不會，我舉手說：「老師，我已經忘記怎麼做了。」老師轉過身來，是我現在的主管的臉，他說：「你不需要記得，只需要相信自己。」',
    '2026-03-23', 2, 0,
    ARRAY['學校', '時間', '焦慮', '成長'],
    true, 33,
    NOW() - INTERVAL '8 days', NOW() - INTERVAL '8 days'
  ),
  (
    gen_random_uuid(), 'dr007abc',
    '森林裡的發光蘑菇',
    '走進一片濃密的森林，四周非常暗，只有地面的蘑菇在發出柔和的藍綠色螢光。每走一步，腳下的草地都會亮起來，像是在回應我的存在。遠處傳來細細的音樂聲，像是有人在用樹葉吹奏。我跟著音樂走，最後來到一片空地，月光灑下來，一切都很安靜，很美。',
    '2026-03-22', 1, 2,
    ARRAY['森林', '蘑菇', '螢光', '清醒夢', '自然'],
    true, 51,
    NOW() - INTERVAL '9 days', NOW() - INTERVAL '9 days'
  ),
  (
    gen_random_uuid(), 'dr008abc',
    '考試前的空白考卷',
    '夢到重要考試，坐下來發現考卷是全白的，沒有任何題目。所有人都開始寫，只有我一個人什麼都看不到。想開口問，喉嚨卻發不出聲音。時間一分一秒過去，最後監考老師走來，拿走我的空白考卷，什麼也沒說。',
    '2026-03-21', 2, 1,
    ARRAY['考試', '焦慮', '空白', '無力感'],
    true, 142,
    NOW() - INTERVAL '10 days', NOW() - INTERVAL '10 days'
  );
