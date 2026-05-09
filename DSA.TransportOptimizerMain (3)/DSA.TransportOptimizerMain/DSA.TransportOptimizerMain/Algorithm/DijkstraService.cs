using System;
using System.Collections.Generic;
using System.Text;
using DSA.TransportOptimizer.Graph;
namespace DSA.TransportOptimizer.Algorithm
{
    // =====================================================================
    // =====================================================================
    public class PathResult
    {
        public int TotalCost { get; set; }                                      

        // Ví dụ: [0, 2, 4, 7]
        public List<int> PathIndices { get; set; }                              

        public List<string> PathLabels { get; set; }                         

        // Ví dụ: [(0→2, cost=3), (2→4, cost=5), ...]
        public List<(int From, int To, int Cost)> EdgePath { get; set; }

        // Có tìm được đường không?
        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public PathResult()
        {
            PathIndices = new List<int>();
            PathLabels = new List<string>();
            EdgePath = new List<(int, int, int)>();
            IsSuccess = false;
            TotalCost = 0;
            Message = "";
        }

        public string GetFormattedPath()
        {
            StringBuilder sb = new StringBuilder();

            if (PathLabels.Count == 0)
                return "Không có dữ liệu";

            sb.AppendLine($"START: {PathLabels[0]}");
            sb.AppendLine();

            for (int i = 0; i < EdgePath.Count; i++)
            {
                var edge = EdgePath[i];
                string from = PathLabels[i];
                string to = PathLabels[i + 1];

                sb.AppendLine($"{i + 1}. {from} → {to} (Cost: {edge.Cost})");
            }

            sb.AppendLine();
            sb.AppendLine($"END: {PathLabels[PathLabels.Count - 1]}");
            sb.AppendLine("----------------------");
            sb.AppendLine($"TOTAL COST: {TotalCost}");
            sb.AppendLine($"STOPS: {PathLabels.Count}");

            return sb.ToString();
        }
    }

    // =====================================================================
    //  M4 — PHẦN 1: MinHeap
    //
    //  MinHeap là cấu trúc dữ liệu dạng cây nhị phân min-heap:
    //  → Phần tử có dist NHỎ NHẤT luôn nằm ở gốc (index 0)
    //  → ExtractMin() lấy đỉnh gần nhất trong O(log n)
    //     thay vì O(n) của GetMinDistanceVertex() thông thường
    //
    //  Liên kết với M3:
    //    M3 dùng GetMinDistanceVertex — duyệt toàn bộ mảng O(n) mỗi vòng
    //    M4 thay bằng MinHeap — rút đỉnh min trong O(log n)
    //    Kết quả đường đi PHẢI GIỐNG NHAU — chỉ khác tốc độ
    // =====================================================================
    public class MinHeap
    {
        // Node lưu trong heap: (index đỉnh, khoảng cách hiện tại)
        private List<(int vertex, int dist)> heap;

        public int Count => heap.Count;

        public MinHeap()
        {
            heap = new List<(int, int)>();
        }

        // Thêm một đỉnh vào heap, rồi vun đống lên (BubbleUp)
        public void Insert(int vertex, int dist)
        {
            heap.Add((vertex, dist));
            BubbleUp(heap.Count - 1);
        }

        // Lấy và xóa đỉnh có dist nhỏ nhất (gốc heap)
        public (int vertex, int dist) ExtractMin()
        {
            if (heap.Count == 0)
                throw new InvalidOperationException("Heap rỗng!");

            var min = heap[0];

            // Đưa phần tử cuối lên gốc, rồi vun đống xuống (BubbleDown)
            int last = heap.Count - 1;
            heap[0] = heap[last];
            heap.RemoveAt(last);

            if (heap.Count > 0)
                BubbleDown(0);

            return min;
        }

        // Cập nhật dist của một đỉnh đã có trong heap
        // (khi tìm được đường ngắn hơn → cần cập nhật và sắp xếp lại)
        public void UpdateDist(int vertex, int newDist)
        {
            for (int i = 0; i < heap.Count; i++)
            {
                if (heap[i].vertex == vertex)
                {
                    heap[i] = (vertex, newDist);
                    // Vun lên vì dist nhỏ hơn
                    BubbleUp(i);
                    return;
                }
            }
        }

        public bool IsEmpty() => heap.Count == 0;

        // ── Hàm nội bộ ──────────────────────────────────────────────────

        // BubbleUp: Đẩy node lên cho đến khi heap-property được thỏa
        // (node cha phải có dist <= node con)
        private void BubbleUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (heap[parent].dist <= heap[i].dist) break;

                // Hoán đổi với cha
                var tmp = heap[i];
                heap[i] = heap[parent];
                heap[parent] = tmp;
                i = parent;
            }
        }

        // BubbleDown: Đẩy node xuống cho đến khi heap-property được thỏa
        private void BubbleDown(int i)
        {
            int n = heap.Count;
            while (true)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int smallest = i;

                if (left < n && heap[left].dist < heap[smallest].dist) smallest = left;
                if (right < n && heap[right].dist < heap[smallest].dist) smallest = right;

                if (smallest == i) break;

                var tmp = heap[i];
                heap[i] = heap[smallest];
                heap[smallest] = tmp;
                i = smallest;
            }
        }
    }



    // =====================================================================
    //  DijkstraSolver — TV3-03 + TV3-02 + TV3-04
    //  Phụ thuộc: Graph của TV1 (cần có GetWeight, VertexCount,
    //             GetVertex, GetLocation, FindVertex)
    // =====================================================================
    public class DijkstraService                                                 // đổi DijkstraSolver → DijkstraService
    {
        private const int INF = 999999; // Đồng bộ với Graph của TV1

        private DSA.TransportOptimizer.Graph.Graph graph;

        public DijkstraService(DSA.TransportOptimizer.Graph.Graph graph)
        {
            this.graph = graph;
        }

        // -----------------------------------------------------------------
        //  TV3-03 | GetMinDistanceVertex
        //  Mục đích : Tìm đỉnh CHƯA chốt có khoảng cách nhỏ nhất hiện tại
        //  Đầu vào  : dist[] — mảng khoảng cách hiện tại
        //  Đầu ra   : index của đỉnh tìm được, hoặc -1 nếu không còn đỉnh nào
        // -----------------------------------------------------------------
        public int GetMinDistanceVertex(int[] dist)
        {
            int n = graph.VertexCount;   // Lưu ý 3: lấy từ graph, không hardcode
            int min = INF;
            int index = -1;

            for (int i = 0; i < n; i++)
            {
                // Lưu ý 4: dùng graph.GetVertex(i).IsInTree, không dùng mảng riêng
                if (graph.GetVertex(i).IsInTree == false && dist[i] < min)
                {
                    min = dist[i];
                    index = i;
                }
            }

            return index; // -1 nếu tất cả đỉnh đã chốt hoặc dist đều = INF
        }

        // -----------------------------------------------------------------
        //  TV3-02 | RunDijkstra
        //  Mục đích : Tìm chi phí nhỏ nhất từ đỉnh nguồn đến tất cả đỉnh còn lại
        //  Đầu vào  : startKey — ID hoặc tên đỉnh xuất phát
        //             destKey  — ID hoặc tên đỉnh đích
        //  Đầu ra   : PathResult chứa đường đi + chi phí (hoặc IsSuccess=false)
        // -----------------------------------------------------------------
        public PathResult RunDijkstra(int startIndex, int endIndex)             // đổi tham số string → int để khớp với TV4
        {
            int n = graph.VertexCount; // Lưu ý 3

            // Lưu ý 6: lấy đỉnh nguồn và đích đúng cách
            int src = startIndex;   // ← dùng thẳng
            int dest = endIndex;    // ← dùng thẳng

            // Validate
            if (src < 0 || src >= graph.VertexCount)
                return new PathResult { IsSuccess = false, Message = "Đỉnh xuất phát không hợp lệ!" };
            if (dest < 0 || dest >= graph.VertexCount)
                return new PathResult { IsSuccess = false, Message = "Đỉnh đích không hợp lệ!" };

            // --- KHỞI TẠO ---
            int[] dist = new int[n];
            int[] previous = new int[n];

            for (int i = 0; i < n; i++)
            {
                dist[i] = INF;  // Lưu ý 2: dùng đúng INF = 999999
                previous[i] = -1;

                // Lưu ý 5: bắt buộc reset IsInTree trước khi chạy
                graph.GetVertex(i).IsInTree = false;
            }

            dist[src] = 0; // Đỉnh nguồn tự khoảng cách = 0

            // --- LẶP CHÍNH (lặp n lần) ---
            for (int loop = 0; loop < n; loop++)
            {
                // Bước 1: Chọn đỉnh u chưa chốt có dist[u] nhỏ nhất (TV3-03)
                int u = GetMinDistanceVertex(dist);

                // Không còn đỉnh nào tiếp cận được → dừng sớm
                if (u == -1) break;

                // Bước 2: Chốt đỉnh u
                graph.GetVertex(u).IsInTree = true;

                // Bước 3: Cập nhật khoảng cách các đỉnh kề với u
                for (int v = 0; v < n; v++)
                {
                    int weight = graph.GetWeight(u, v);

                    if (graph.GetVertex(v).IsInTree == false
                        && weight != INF
                        && dist[u] != INF)
                    {
                        int newDist = dist[u] + weight;

                        if (newDist < dist[v])
                        {
                            dist[v] = newDist;
                            previous[v] = u;
                        }
                    }
                }
            }

            // --- XỬ LÝ KẾT QUẢ ---

            // Lưu ý 10: kiểm tra không có đường đi
            if (dist[dest] == INF)
            {
                return new PathResult
                {
                    IsSuccess = false,
                    Message = "Không tồn tại đường đi!"
                };
            }

            // Có đường đi → dựng PathResult
            PathResult result = BuildPathResult(dist, previous, src, dest);
            return result;
        }

        // -----------------------------------------------------------------
        //  TV3-04 | BuildPath
        //  Mục đích : Truy vết từ mảng previous[] để xây dựng lại lộ trình
        //             từ đỉnh nguồn đến đỉnh đích
        //  Đầu vào  : previous[] — mảng đỉnh trước đó (kết quả từ RunDijkstra)
        //             dest       — index đỉnh đích cần truy vết
        //  Đầu ra   : List<int> — danh sách index các đỉnh theo thứ tự đi qua
        //
        //  Cách hoạt động (ví dụ minh hoạ):
        //    previous[] = [-1, 0, 1, 2]   dest = 3
        //    Bước 1: current=3 → path=[3],     previous[3]=2
        //    Bước 2: current=2 → path=[2,3],   previous[2]=1
        //    Bước 3: current=1 → path=[1,2,3], previous[1]=0
        //    Bước 4: current=0 → path=[0,1,2,3], previous[0]=-1 → dừng
        //    Kết quả: [0, 1, 2, 3]  tức A → B → C → D
        //
        //  Trường hợp đặc biệt:
        //    - dest không có trong previous (previous[dest]==-1 ngay)
        //      → chỉ trả về [dest] (đỉnh đích chính là nguồn, hoặc cô lập)
        // -----------------------------------------------------------------
        public List<int> BuildPath(int[] previous, int dest)
        {
            // Kiểm tra đầu vào hợp lệ
            if (previous == null || dest < 0 || dest >= previous.Length)
            {
                Console.WriteLine("Lỗi: Dữ liệu truy vết không hợp lệ!");
                return new List<int>();
            }

            List<int> path = new List<int>();
            int current = dest;

            // Đi ngược từ đích về nguồn qua mảng previous[]
            while (current != -1)
            {
                path.Insert(0, current); // prepend: chèn vào đầu để giữ thứ tự nguồn→đích
                current = previous[current];
            }

            return path;
        }

        // -----------------------------------------------------------------
        //  BuildPathResult (nội bộ)
        //  Mục đích : Đóng gói toàn bộ kết quả vào PathResult để TV4 hiển thị
        //  Gọi BuildPath (TV3-04) và mapping index → tên địa điểm
        // -----------------------------------------------------------------
        private PathResult BuildPathResult(int[] dist, int[] previous, int src, int dest)
        {
            PathResult result = new PathResult();

            result.IsSuccess = true;
            result.TotalCost = dist[dest];

            result.Message = $"Tìm đường thành công! Tổng chi phí: {result.TotalCost}";

            // Gọi TV3-04: dựng danh sách index đỉnh trên đường đi
            result.PathIndices = BuildPath(previous, dest);

            // Mapping index → tên địa điểm để TV4 hiển thị lên UI
            foreach (int idx in result.PathIndices)
            {
                result.PathLabels.Add(graph.GetLocation(idx).Name);
            }

            // Dựng danh sách cạnh đã đi qua (From → To, Cost) để hiển thị từng bước
            for (int i = 0; i < result.PathIndices.Count - 1; i++)
            {
                int from = result.PathIndices[i];
                int to = result.PathIndices[i + 1];
                int cost = graph.GetWeight(from, to);

                result.EdgePath.Add((from, to, cost));
            }

            return result;
        }

        // ── M4 — PHẦN 2: Dijkstra tối ưu bằng MinHeap ─────────────────────
        //
        //  So sánh với M3:
        //  ┌─────────────────────────────┬──────────────┬──────────────┐
        //  │                             │  M3 (thường) │ M4 (MinHeap) │
        //  ├─────────────────────────────┼──────────────┼──────────────┤
        //  │ Chọn đỉnh min mỗi vòng      │   O(n)       │  O(log n)    │
        //  │ Tổng độ phức tạp            │   O(n²)      │  O(n log n)  │
        //  │ Kết quả đường đi            │   GIỐNG NHAU                │
        //  └─────────────────────────────┴─────────────────────────────┘
        //
        //  Với đồ thị nhỏ (5 đỉnh demo) sẽ không thấy khác biệt tốc độ,
        //  nhưng khi đồ thị lớn (100+ đỉnh) MinHeap nhanh hơn rõ rệt.
        // ──────────────────────────────────────────────────────────────────
        public PathResult RunDijkstraWithMinHeap(int src, int dest)
        {
            int n = graph.VertexCount;

            // Validate
            if (src < 0 || src >= n)
                return new PathResult { IsSuccess = false, Message = "Đỉnh xuất phát không hợp lệ!" };
            if (dest < 0 || dest >= n)
                return new PathResult { IsSuccess = false, Message = "Đỉnh đích không hợp lệ!" };

            // Khởi tạo
            int[] dist = new int[n];
            int[] previous = new int[n];
            bool[] visited = new bool[n];  // MinHeap dùng mảng visited riêng thay vì IsInTree

            for (int i = 0; i < n; i++)
            {
                dist[i] = INF;
                previous[i] = -1;
                visited[i] = false;
            }
            dist[src] = 0;

            // Đẩy đỉnh nguồn vào heap
            MinHeap heap = new MinHeap();
            heap.Insert(src, 0);

            // Lặp cho đến khi heap rỗng
            while (!heap.IsEmpty())
            {
                // Lấy đỉnh u có dist nhỏ nhất — O(log n)
                var (u, uDist) = heap.ExtractMin();

                // Bỏ qua nếu đã xử lý (có thể có bản cũ trong heap)
                if (visited[u]) continue;
                visited[u] = true;

                // Dừng sớm nếu đã đến đích
                if (u == dest) break;

                // Cập nhật các đỉnh kề v
                for (int v = 0; v < n; v++)
                {
                    int w = graph.GetWeight(u, v);
                    if (!visited[v] && w != INF && dist[u] != INF)
                    {
                        int newDist = dist[u] + w;
                        if (newDist < dist[v])
                        {
                            dist[v] = newDist;
                            previous[v] = u;
                            // Đẩy vào heap (hoặc cập nhật nếu đã có)
                            heap.Insert(v, newDist);
                        }
                    }
                }
            }

            if (dist[dest] == INF)
                return new PathResult { IsSuccess = false, Message = "Không tồn tại đường đi!" };

            var result = BuildPathResult(dist, previous, src, dest);
            result.Message = $"[MinHeap] Tìm đường thành công! Tổng chi phí: {dist[dest]}";
            return result;
        }

        // ── M4 — PHẦN 3: Log từng bước thuật toán ─────────────────────────
        //
        //  Mục đích: Ghi lại từng bước cập nhật dist[] để hiển thị lên UI
        //  TV4 sẽ lấy List<string> này và hiển thị vào TextBox đa dòng
        //
        //  Mỗi dòng log thể hiện:
        //    [Vòng X] Chốt đỉnh U (dist=...) → Cập nhật V: INF → newDist
        // ──────────────────────────────────────────────────────────────────
        public List<string> GetStepLogs(int src, int dest)
        {
            var logs = new List<string>();
            int n = graph.VertexCount;

            if (src < 0 || src >= n || dest < 0 || dest >= n)
            {
                logs.Add("Lỗi: Đỉnh không hợp lệ!");
                return logs;
            }

            // Khởi tạo
            int[] dist = new int[n];
            int[] previous = new int[n];
            for (int i = 0; i < n; i++)
            {
                dist[i] = INF;
                previous[i] = -1;
                graph.GetVertex(i).IsInTree = false;
            }
            dist[src] = 0;

            logs.Add("══════════════════════════════════════════════");
            logs.Add($"  DIJKSTRA — Từ [{graph.GetLocation(src).Name}] → [{graph.GetLocation(dest).Name}]");
            logs.Add("══════════════════════════════════════════════");
            logs.Add("");
            logs.Add("  [KHỞI TẠO]");
            logs.Add($"  dist[]     = {FormatDistArray(dist, n)}");
            logs.Add($"  previous[] = {FormatPrevArray(previous, n)}");
            logs.Add("");

            // Lặp chính — ghi log mỗi bước
            for (int loop = 0; loop < n; loop++)
            {
                int u = GetMinDistanceVertex(dist);
                if (u == -1)
                {
                    logs.Add($"  [Vòng {loop + 1}] Không còn đỉnh nào tiếp cận được → Dừng sớm.");
                    break;
                }

                string uName = graph.GetLocation(u).Name;
                logs.Add($"  ──────────────────────────────────────────");
                logs.Add($"  [Vòng {loop + 1}] Chốt đỉnh: {uName} (dist = {dist[u]})");

                graph.GetVertex(u).IsInTree = true;
                bool anyUpdate = false;

                for (int v = 0; v < n; v++)
                {
                    int w = graph.GetWeight(u, v);
                    if (!graph.GetVertex(v).IsInTree && w != INF && dist[u] != INF)
                    {
                        int newDist = dist[u] + w;
                        if (newDist < dist[v])
                        {
                            string vName = graph.GetLocation(v).Name;
                            string oldDist = dist[v] == INF ? "INF" : dist[v].ToString();
                            logs.Add($"    → Cập nhật {vName}: {oldDist} → {newDist}  (qua {uName}, cạnh={w})");
                            dist[v] = newDist;
                            previous[v] = u;
                            anyUpdate = true;
                        }
                    }
                }

                if (!anyUpdate)
                    logs.Add($"    → Không có đỉnh nào được cập nhật.");

                logs.Add($"  dist[]     = {FormatDistArray(dist, n)}");
                logs.Add($"  previous[] = {FormatPrevArray(previous, n)}");
            }

            logs.Add("");
            logs.Add("══════════════════════════════════════════════");

            // Kết quả cuối
            if (dist[dest] == INF)
            {
                logs.Add($"  KẾT QUẢ: Không có đường đi từ {graph.GetLocation(src).Name} đến {graph.GetLocation(dest).Name}");
            }
            else
            {
                var path = BuildPath(previous, dest);
                var names = new List<string>();
                foreach (int idx in path) names.Add(graph.GetLocation(idx).Name);
                logs.Add($"  KẾT QUẢ: {string.Join(" → ", names)}");
                logs.Add($"  TỔNG CHI PHÍ: {dist[dest]}");
            }
            logs.Add("══════════════════════════════════════════════");

            return logs;
        }

        // ── Helper format mảng để in log ──────────────────────────────────
        private string FormatDistArray(int[] dist, int n)
        {
            var parts = new List<string>();
            for (int i = 0; i < n; i++)
            {
                string name = graph.GetLocation(i).Name;
                string val = dist[i] == INF ? "INF" : dist[i].ToString();
                parts.Add($"{name}:{val}");
            }
            return "[ " + string.Join(", ", parts) + " ]";
        }

        private string FormatPrevArray(int[] previous, int n)
        {
            var parts = new List<string>();
            for (int i = 0; i < n; i++)
            {
                string name = graph.GetLocation(i).Name;
                string prev = previous[i] == -1 ? "-" : graph.GetLocation(previous[i]).Name;
                parts.Add($"{name}:{prev}");
            }
            return "[ " + string.Join(", ", parts) + " ]";
        }
    }
}