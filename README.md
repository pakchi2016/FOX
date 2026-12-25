# FOX
## モットー
* 現地調達
· デフォルトの業務端末の昨日をフル活用して効率的な業務遂行を支援する。


 ## 設計
1. 基本方針
 * 二層のビルド方針：FOX 自身は Visual Studio と最新 .NET で組んで、ランタイム同梱の自己完結・単一ファイル（win-x64）として発行する。
 * 横並びのクラス配置：namespace TQF の下に 1ファイル＝1クラス で横並びに置き、入れ子クラスは原則作らない。外側からは using TQF; だけで辿れるようにする。
 * 起動とファイル運用：バックグラウンド常駐や重複起動は想定せず、App.xaml.cs の OnStartup から CentralCommand の初期化（エンコード登録や例外ハンドラ含む）を呼び出し、開くファイルを事前確認して他者が使用中なら警告を出して参照モードで開く。

2. 全体構成（4つの層）

| 層 | 主なクラス | 役割 |
|---|---|---|
| UI層 | MainWindow / CodeEditorView / CompletionPopup / UIManager | タブ1枚ごとに UserControl を持ち、補完は共通の Popup。変化を司令塔へ伝え、指示された表示を反映するだけ。 |
| 司令塔 | CentralCommand（唯一のシングルトン） | すべての入口と出口。各クラスの組み立て、データ更新、処理順の制御だけを担当する。 |
| データ棚 | Logistics（Editor / FileIO などの状態クラス） | 純粋なデータ置き場。値を書き込むのは CentralCommand だけ。 |
| 解析・機能層 | CodeTalker / スコープ解析 / 各 IFoxFeature | CentralCommand も UI も知らない独立クラス群。引数で受け取った情報から結果を返すだけ。 |

3. 毎イベントの処理の流れ
 * 受け取る：UI が検知したイベント（入力・カーソル移動・改行・} 入力・確定など）を CentralCommand が1本で受け取り、Logistics を更新する（保管は string）。
 * 1回だけ解析する：保存済みの文字列を .AsSpan()（ReadOnlySpan<char>）で CodeTalker へ通してフラットなトークン列に切り分け、続けて Stack で {} と () を追うスコープ解析にかける。出来上がる共通の設計図が ParsedDocument（トークン・ScopeKind・型・変数・有効範囲）。
 * 同じ箱を配る：EditorContext（本文・現在位置・選択長・Trigger・ParsedDocument）を作って、共通契約 IFoxFeature を実装した各機能へ渡す。
 * 2段で反映する：
   * 先に 本文を変える係（インデント等：IsEditPhase = true）を反映し、変わっていれば再解析して位置を揃え直す。
   * 次に 見た目だけ変える係（文字色・補完候補：IsEditPhase = false）の結果をまとめて、UIManager 経由で画面へ反映する。
4. 崩さないための約束（3つだけ）
 * 各機能は CentralCommand から値を貰いに行かず、引数で受け取って返すだけにする。
 * 実行クラスは private にしまい、ドットつなぎで外へ見せるのは状態（Logistics）だけにする。
 * 新機能を足すときはエディタ本体に触らず、IFoxFeature を1つ追加して CentralCommand のリストに1行足すだけで繋ぐ。
