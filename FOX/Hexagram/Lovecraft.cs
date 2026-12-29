using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FOX.Hexagram
{
    using System.Text;
    using System.Text.Json;
    using System.Text.Json.Nodes;

    /// <summary>
    /// 禁断の知識と魔導書システムを統括する創始者の領域（ハワード・フィリップス・ラヴクラフト / 『クトゥルフ神話』創始者）。
    /// </summary>
    /// <remarks>
    /// <para>
    /// 宇宙的恐怖と太古の叡智を体系化した原典群および、それらを解読・編纂する学者たちの知性を集約する中枢クラス。
    /// </para>
    /// <para>
    /// <i>"The most merciful thing in the world, I think, is the inability of the human mind to correlate all its contents."</i><br/>
    /// （この世で最も慈悲深いことは、人間の心がその中身すべてを関連づける能力を欠いていることだと私は思う）
    /// </para>
    /// </remarks>
    public static class Lovecraft
    {
        /// <summary>
        /// 原典テキストを解析し、扱いやすいラテン語版（<see cref="JsonObject"/>）へと翻訳する「ルーン学の父」（オラウス・ウォルミウス / 『ネクロノミコン』ラテン語訳者）。
        /// </summary>
        /// <remarks>
        /// <para>
        /// 1228年にギリシャ語版『ネクロノミコン』をラテン語へと翻訳した実在のデンマーク人学者にして古物収集家。
        /// 生のテキストストリームやファイルから難解な記述（JSON）を解読し、プログラムが扱える構造化された写本へと変換する役割を担う。
        /// </para>
        /// <para>
        /// <i>"From the forbidden Greek we render it into the tongue of scholars, so that the hidden architecture may be comprehended."</i><br/>
        /// （禁じられしギリシャ語より学者の言葉へと翻訳せん。隠された構造が正しく理解されるように）
        /// </para>
        /// </remarks>
        public static class Wormius
        {
            /// <summary>
            /// 驚異の部屋（ムゼウム・ウォルミアヌム）の収集品たる巻物（<paramref name="scrollStream"/>）を解読し、
            /// ラテン語訳された完全な写本（<see cref="JsonObject"/>）へと翻訳します。
            /// </summary>
            /// <remarks>
            /// 呼び出し元でストリームの寿命を管理できるよう、<paramref name="scrollStream"/> は閉じずに開いたまま返却します。<br/>
            /// <i>"In Museum Wormianum, every strange relic and ciphered scroll is cataloged and laid bare."</i><br/>
            /// （ムゼウム・ウォルミアヌムにおいては、あらゆる奇妙な遺物と暗号化された巻物が目録に記され、解き明かされる）
            /// </remarks>
            /// <param name="scrollStream">JSON データの読み込み元となる巻物ストリーム（閉じずに呼び出し元へ返す）。</param>
            /// <param name="manuscriptTitle">解読失敗時の記録（エラーメッセージ）に刻まれる写本の題名やリソース名（任意）。</param>
            /// <returns>ウォルミウスのルーン解読法（<see cref="Runes"/>）によって構造化された <see cref="JsonObject"/>（latinCodex）。</returns>
            /// <exception cref="InvalidDataException">記述が破損している（JSON構文エラー）、またはルートがオブジェクト形式（<c>{ }</c>）でない場合にスローされます。</exception>
            public static JsonObject Museum(Stream scrollStream, string? manuscriptTitle = null)
            {
                ArgumentNullException.ThrowIfNull(scrollStream);
                string codexName = string.IsNullOrWhiteSpace(manuscriptTitle) ? "Unknown Scroll" : manuscriptTitle;

                // 書記生（StreamReader）が巻物の文字列を最後まで読み上げる（ストリーム自体は閉じない）
                using StreamReader scribe = new(scrollStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: -1, leaveOpen: true);
                string rawScript = scribe.ReadToEnd();

                JsonNode? parsedNode;
                try
                {
                    // ルーン解読規則（Runes）を適用して原典を翻訳・解析する
                    parsedNode = JsonNode.Parse(rawScript, nodeOptions: null, documentOptions: Runes);
                }
                catch (JsonException ex)
                {
                    throw new InvalidDataException($"写本の解読に失敗しました。文字が狂気に歪んでいます ({codexName}): {ex.Message}", ex);
                }

                if (parsedNode is not JsonObject latinCodex)
                {
                    throw new InvalidDataException($"写本の構造が不正です。ルートはオブジェクト形式 ({{ }}) でなければなりません ({codexName})。");
                }

                return latinCodex;
            }

            /// <summary>
            /// 書庫の指定パス（<paramref name="archivePath"/>）に保管された写本ファイルを開き、
            /// ラテン語訳された写本（<see cref="JsonObject"/>）へと翻訳します。
            /// </summary>
            /// <remarks>
            /// 内部で <see cref="Museum(Stream, string?)"/> を呼び出し、ファイルの開閉を安全に完結させます。
            /// </remarks>
            /// <param name="archivePath">JSON の読み込み元となる書庫のファイルパス。</param>
            /// <returns>翻訳・構造化された <see cref="JsonObject"/>（latinCodex）。</returns>
            public static JsonObject Museum(string archivePath)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(archivePath);

                using FileStream scrollStream = File.OpenRead(archivePath);
                return Museum(scrollStream, archivePath);
            }

            /// <summary>
            /// ルーン文字を歴史史料として体系的に解読・記録した「ルーン学の父」の解読規則。
            /// 手書きの注釈（コメント）と末尾カンマを許容して柔軟に原典を読み解きます。
            /// </summary>
            private static readonly JsonDocumentOptions Runes = new()
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
        }


        /// <summary>
        /// 設定の比較・マージを司る知識の守護者（ヘンリー・アーミテイジ / ミスカトニック大学オーン図書館長）。
        /// </summary>
        /// <remarks>
        /// <para>
        /// 禁断の古文書群を管理する老練の図書館長にして魔導書の解読者。
        /// 現場で培われた生きた知識（実運用設定）と、太古の原型書（埋め込みテンプレート）を精密に照合し、
        /// 矛盾や欠落のない完全な術式へと編纂する役割を担う。
        /// </para>
        /// <para>
        /// <i>"Not to destroy the forbidden lore, nor to let it run wild—but to collate, verify, and bind it into order."</i><br/>
        /// （禁断の知識を滅ぼすでもなく、野放しにするでもなく――ただ照合し、検証し、秩序ある形へと綴じ込むのだ）
        /// </para>
        /// </remarks>
        public static class Armitage
        {
            /// <summary>
            /// 実運用中の設定（<paramref name="activeCodex"/>）を正として保持しつつ、
            /// テンプレート（<paramref name="archetypeTome"/>）から新規追加された項目のみを補完した新たな術式を編纂します。
            /// </summary>
            /// <remarks>
            /// <para>
            /// <b>【マージ規則】</b><br/>
            /// ・既存のキー：<paramref name="activeCodex"/>（実運用）の値をそのまま維持します。<br/>
            /// ・新規のキー：<paramref name="archetypeTome"/>（テンプレート）から不足している設定項目を追加します。
            /// </para>
            /// <para>
            /// <i>"The living text held in Arkham remained our true guide; we took from the ancient British archetype only the missing verses needed to make the ward complete."</i><br/>
            /// （アーカムの現行写本を我々の真の指針としつつ、結界を完成させるために欠けていた節だけを古の原型から補ったのだ）
            /// </para>
            /// </remarks>
            /// <param name="activeCodex">正とする比較元。実運用の中でユーザーが追記・変更した最新のJsonObject。</param>
            /// <param name="archetypeTome">補完用の比較先。埋め込みリソースとして保持されているテンプレートのJsonObject。</param>
            /// <returns>
            /// 実運用の設定値を維持したまま、アップデートで追加された新項目が統合された最新の <see cref="JsonObject"/>（compiledRite）。
            /// </returns>
            public static JsonObject Collate(JsonObject activeCodex, JsonObject archetypeTome)
            {
                // 元の activeCodex を汚染しないよう、複製（写本）をベースとして編纂を開始する
                var compiledRite = (JsonObject)activeCodex.DeepClone();
                Transcribe(compiledRite, archetypeTome);
                return compiledRite;
            }

            /// <summary>
            /// 編纂中の術式（<paramref name="compiledRite"/>）の既存記述を保護しながら、
            /// 原型書（<paramref name="archetypeTome"/>）にのみ存在する未知の項目（新規キー）を再帰的に書写・統合します。
            /// </summary>
            /// <remarks>
            /// <i>"Transcribe only what is absent from the living record, never overwriting the hard-won wisdom of the field."</i><br/>
            /// （生きた記録に欠けているものだけを書き写せ。現場で培われた知恵を決して上書きしてはならない）
            /// </remarks>
            /// <param name="compiledRite">照合・補完された結果が書き込まれる編纂中の術式ノード（初期値は実運用設定の複製）。</param>
            /// <param name="archetypeTome">テンプレート側の設定ノード（新規キーの供給源）。</param>
            private static void Transcribe(JsonObject compiledRite, JsonObject archetypeTome)
            {
                foreach (var (glyph, archetypeVerse) in archetypeTome)
                {
                    // 1. 編纂中の術式にその秘文字（キー）が存在しない場合 -> 原型の節を丸ごと複製して書き写す
                    if (!compiledRite.TryGetPropertyValue(glyph, out JsonNode? existingVerse))
                    {
                        compiledRite[glyph] = archetypeVerse?.DeepClone();
                        continue;
                    }

                    // 2. 両方にキーが存在し、かつ「両方とも JsonObject（章立て・入れ子構造）」の場合 -> 再帰的に章の中身を照合する
                    if (existingVerse is JsonObject existingChapter && archetypeVerse is JsonObject archetypeChapter)
                    {
                        Transcribe(existingChapter, archetypeChapter);
                    }
                }
            }
        }


        /// <summary>
        /// 設定書き出しメソッド（アブドゥル・アルハズレッド/魔道書『ネクロノミコン』執筆者　狂えるアラブ人（The Mad Arab））
        /// </summary>
        public static class Alhazred
        {
            public static readonly JsonSerializerOptions All_has_read = new()
            {
                WriteIndented = true,
                // 日本語や記号（& や + など）を \uXXXX にエスケープせずそのまま出力する設定
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }
        /// <summary>
        /// 設定クローンメソッド（ジョン・ディー/魔道書『ネクロノミコン』の英語訳者）
        /// </summary>
        public static void JohnDee()
        {

        }

    }
}
