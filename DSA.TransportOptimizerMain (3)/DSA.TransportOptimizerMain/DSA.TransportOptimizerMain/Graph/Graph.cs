using System;
using System.Collections.Generic;
namespace DSA.TransportOptimizer.Graph
{
    public class Location
    {
        public string Id { get; set; }   // khóa chính
        public string Name { get; set; }      // dữ liệu kiểu string
        public string Description { get; set; }

        public Location(string id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
        public string getId()
        {
            return Id;
        }
        public string getName()
        {
            return Name;
        }
        public string getDescription()
        {
            return Description;
        }
    }

    public class Vertex
    {
        public string Label { get; set; }
        public bool IsInTree;
        public Vertex(string label)
        {
            this.Label = label;
            IsInTree = false;
        }
    }
    public class Graph
    {
        private int[,] adjMatrix;
        private Vertex[] vertices;
        private int numverts;
        private int maxVertices;
        const int INF = 999999;
        private Location[] locations;

        public int[,] AdjMatrix => adjMatrix;
        public int INFValue => INF;

        public Graph(int maxVertices)
        {
            this.maxVertices = maxVertices;

            vertices = new Vertex[maxVertices];
            adjMatrix = new int[maxVertices, maxVertices];
            locations = new Location[maxVertices];
            for (int i = 0; i < maxVertices; i++)
                for (int j = 0; j < maxVertices; j++)
                    if (i == j) adjMatrix[i, j] = 0;
                    else adjMatrix[i, j] = INF;
            numverts = 0;
        }
        public int MaxVertices => maxVertices;
        public int NumVerts => numverts;
        public bool InsertVertex(Location loc)
        {
            //Kiểm tra trùng
            for (int i = 0; i < numverts; i++)
            {
                if (locations[i].getId() == loc.getId())
                {
                    Console.WriteLine("Trùng ID");
                    return false;
                }
                if (vertices[i].Label.Equals(loc.getName(), StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Trùng tên");
                    return false;
                }
            }

            //Kiểm tra full 
            if (numverts >= maxVertices)
            {
                Console.WriteLine("Graph full");
                // Nếu dùng WinForms, bạn có thể dùng: MessageBox.Show("Graph full");
                return false;
            }

            //Add
            vertices[numverts] = new Vertex(loc.getName());
            locations[numverts] = loc;
            numverts++;
            return true;
        }
        public int FindVertex(string key)
        {
            for (int i = 0; i < numverts; i++)
            {
                if (locations[i].getId() == key) //ID
                    return i;
                if (vertices[i].Label.Equals(key, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }
        // Xóa có 2 kiểu: theo cột dòng (index) hoặc theo tên vs id
        // T ko bt là lấy cái nào nên làm cả 2 nhé, có gì đọc ròi chốt sau
        public void RemoveVertex1(int index) //theo index
        {
            if (index < 0 || index >= numverts)
            {
                Console.WriteLine("Vị trí không hợp lệ");
                return;
            }
            // Dồn mảng vertices và locations
            for (int i = index; i < numverts - 1; i++)
            {
                vertices[i] = vertices[i + 1];
                locations[i] = locations[i + 1];
            }
            //Xóa hàng
            for (int i = index; i < numverts - 1; i++)
            {
                for (int j = 0; j < numverts; j++)
                {
                    adjMatrix[i, j] = adjMatrix[i + 1, j];
                }
            }
            //Xóa cột
            for (int j = index; j < numverts - 1; j++)
            {
                for (int i = 0; i < numverts; i++)
                {
                    adjMatrix[i, j] = adjMatrix[i, j + 1];
                }
            }
            numverts--;
        }
        public void RemoveVertexByKey(string key)
        {
            int index = FindVertex(key);
            if (index == -1)
            {
                Console.WriteLine("Không tìm thấy địa điểm");
                return;
            }
            RemoveVertex1(index);
        }

        public int[,] GetAdjMatrix() { return adjMatrix; }
        public int GetNumVerts() { return numverts; }
        public int GetINF() { return INF; }
        public int GetWeight(int from, int to) { return adjMatrix[from, to]; }

        public Vertex GetVertex(int index)
        {
            if (index < 0 || index >= numverts) return null;
            return vertices[index];
        }

        public Location GetLocation(int index)
        {
            if (index < 0 || index >= numverts) return null;
            return locations[index];
        }

        public Location[] GetAllLocations()
        {
            Location[] result = new Location[numverts];
            for (int i = 0; i < numverts; i++)
                result[i] = locations[i];
            return result;
        }

        public Vertex[] GetAllVertices()
        {
            Vertex[] result = new Vertex[numverts];
            for (int i = 0; i < numverts; i++)
                result[i] = vertices[i];
            return result;
        }

        public List<Edge> GetAllEdges()
        {
            List<Edge> edges = new List<Edge>();
            bool[,] visited = new bool[numverts, numverts];

            for (int i = 0; i < numverts; i++)
            {
                for (int j = 0; j < numverts; j++)
                {
                    if (i == j) continue;
                    if (adjMatrix[i, j] == INF || visited[i, j]) continue;

                    bool isBidirectional = adjMatrix[j, i] != INF;

                    edges.Add(new Edge(
                        fromIndex: i,
                        toIndex: j,
                        cost: adjMatrix[i, j],
                        isBidirectional: isBidirectional,     // ← Phải là bool
                        fromName: locations[i].Name,
                        toName: locations[j].Name
                    ));

                    // Đánh dấu đã xử lý để tránh trùng
                    visited[i, j] = true;
                    if (isBidirectional)
                        visited[j, i] = true;
                }
            }
            return edges;
        }

        public int VertexCount { get { return numverts; } }



        // THÀNH VIÊN 2
        private bool ValidateEdge(int fromIndex, int toIndex, int cost)
        {
            // Kiểm tra 1: Index có hợp lệ không?
            if (fromIndex < 0 || toIndex < 0)
            {
                Console.WriteLine("Lỗi: Index không được âm!");
                return false;
            }

            // Kiểm tra 2: Điểm đó có tồn tại trong đồ thị không?
            if (fromIndex >= numverts || toIndex >= numverts)
            {
                Console.WriteLine("Lỗi: Địa điểm không tồn tại!");
                return false;
            }

            // Kiểm tra 3: Không được nối 1 điểm với chính nó
            if (fromIndex == toIndex)
            {
                Console.WriteLine("Lỗi: Điểm đầu và điểm cuối không được trùng nhau!");
                return false;
            }

            // Kiểm tra 4: Chi phí không được âm
            if (cost < 0)
            {
                Console.WriteLine("Lỗi: Chi phí không được âm!");
                return false;
            }

            return true; // Tất cả đều ổn!
        }

        public bool InsertEdge(int fromIndex, int toIndex, int cost, bool isBidirectional = false)
        {
            if (!ValidateEdge(fromIndex, toIndex, cost))
                return false;

            // Kiểm tra trùng cạnh — xét cả 2 chiều nếu là bidirectional
            if (adjMatrix[fromIndex, toIndex] != INF)
            {
                Console.WriteLine("Lỗi: Cạnh này đã tồn tại!");
                return false;
            }
            if (isBidirectional && adjMatrix[toIndex, fromIndex] != INF)
            {
                Console.WriteLine("Lỗi: Cạnh ngược chiều đã tồn tại!");
                return false;
            }

            adjMatrix[fromIndex, toIndex] = cost;

            if (isBidirectional)
                adjMatrix[toIndex, fromIndex] = cost;

            Console.WriteLine("Thêm cạnh thành công!");
            return true;
        }

        public bool RemoveEdge(int fromIndex, int toIndex, bool isBidirectional = false)
        {
            if (fromIndex < 0 || toIndex < 0 || fromIndex >= numverts || toIndex >= numverts)
            {
                Console.WriteLine("Lỗi: Địa điểm không tồn tại!");
                return false;
            }

            if (adjMatrix[fromIndex, toIndex] == INF)
            {
                Console.WriteLine("Lỗi: Cạnh này không tồn tại!");
                return false;
            }

            adjMatrix[fromIndex, toIndex] = INF;

            // Chỉ xóa chiều ngược khi được chỉ định rõ là 2 chiều
            if (isBidirectional && adjMatrix[toIndex, fromIndex] != INF)
                adjMatrix[toIndex, fromIndex] = INF;

            Console.WriteLine("Xóa cạnh thành công!");
            return true;
        }

        public bool UpdateEdgeCost(int fromIndex, int toIndex, int newCost, bool isBidirectional = false)
        {
            if (fromIndex < 0 || toIndex < 0 || fromIndex >= numverts || toIndex >= numverts)
            {
                Console.WriteLine("Lỗi: Địa điểm không tồn tại!");
                return false;
            }

            if (newCost < 0)
            {
                Console.WriteLine("Lỗi: Chi phí không được âm!");
                return false;
            }

            if (adjMatrix[fromIndex, toIndex] == INF)
            {
                Console.WriteLine("Lỗi: Cạnh này không tồn tại, không thể cập nhật!");
                return false;
            }

            adjMatrix[fromIndex, toIndex] = newCost;

            // Chỉ cập nhật chiều ngược khi được chỉ định rõ là 2 chiều
            if (isBidirectional && adjMatrix[toIndex, fromIndex] != INF)
                adjMatrix[toIndex, fromIndex] = newCost;

            Console.WriteLine("Cập nhật chi phí thành công!");
            return true;
        }

        //TV1 M4
        public int CountEdges()
        {
            int edgeCount = 0;
            bool[,] visited = new bool[numverts, numverts];
            for (int i = 0; i < numverts; i++)
            {
                for (int j = 0; j < numverts; j++)
                {
                    if (i == j) continue;
                    if (adjMatrix[i, j] == INF) continue;
                    if (visited[i, j]) continue;
                    edgeCount++;
                    visited[i, j] = true;
                    if (adjMatrix[j, i] != INF)
                        visited[j, i] = true;
                }
            }
            return edgeCount;
        }
        public string GetAdjMatrixDisplay()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            // Dòng header chứa nhãn các đỉnh
            sb.Append(new string(' ', 15));
            for (int i = 0; i < numverts; i++)
            {
                sb.Append(vertices[i].Label.PadLeft(12));
            }
            sb.AppendLine();

            // Dòng gạch ngang phân cách
            sb.Append(new string('-', 15 + (numverts * 12)));
            sb.AppendLine();

            // In các hàng của ma trận
            for (int i = 0; i < numverts; i++)
            {
                sb.Append(vertices[i].Label.PadRight(15));
                for (int j = 0; j < numverts; j++)
                {
                    int weight = adjMatrix[i, j];
                    if (weight == INF)
                    {
                        sb.Append("INF".PadLeft(12));
                    }
                    else
                    {
                        sb.Append(weight.ToString().PadLeft(12));
                    }
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
        public void LoadDemoData()
        {
            // Reset
            numverts = 0;
            for (int i = 0; i < vertices.Length; i++)
            {
                for (int j = 0; j < vertices.Length; j++)
                {
                    if (i == j) adjMatrix[i, j] = 0;
                    else adjMatrix[i, j] = INF;
                }
            }

            vertices = new Vertex[vertices.Length];
            locations = new Location[vertices.Length];

            // ===== DANH SÁCH ĐỊA ĐIỂM MIỀN NAM =====
            Location[] sampleLocation = new Location[]
            {
        new Location("L01", "TP HCM", "Trung tâm kinh tế"),
        new Location("L02", "Đồng Nai", "Công nghiệp"),
        new Location("L03", "Bình Dương", "KCN lớn"),
        new Location("L04", "Long An", "Cửa ngõ miền Tây"),
        new Location("L05", "Tiền Giang", "Miền Tây"),
        new Location("L06", "Cần Thơ", "Trung tâm miền Tây"),
        new Location("L07", "Vĩnh Long", "Trung chuyển"),
        new Location("L08", "An Giang", "Biên giới"),
        new Location("L09", "Kiên Giang", "Du lịch biển"),
        new Location("L10", "Bà Rịa", "Cảng biển"),
        new Location("L11", "Tây Ninh", "Biên giới Campuchia"),
        new Location("L12", "Bến Tre", "Dừa")
            };

            for (int i = 0; i < sampleLocation.Length; i++)
            {
                InsertVertex(sampleLocation[i]);
            }

            // ===== CÁC TUYẾN ĐƯỜNG =====

            // TP HCM trung tâm
            InsertEdge(0, 1, 30, true);   // HCM - Đồng Nai
            InsertEdge(0, 2, 20, true);   // HCM - Bình Dương
            InsertEdge(0, 3, 40, true);   // HCM - Long An
            InsertEdge(0, 10, 90, true);  // HCM - Tây Ninh

            // Nhánh Đông Nam Bộ
            InsertEdge(1, 9, 50, true);   // Đồng Nai - Bà Rịa
            InsertEdge(2, 1, 25, true);   // Bình Dương - Đồng Nai

            // Nhánh miền Tây
            InsertEdge(3, 4, 30, true);   // Long An - Tiền Giang
            InsertEdge(4, 6, 25, true);   // Tiền Giang - Vĩnh Long
            InsertEdge(6, 5, 20, true);   // Vĩnh Long - Cần Thơ
            InsertEdge(5, 7, 60, true);   // Cần Thơ - An Giang
            InsertEdge(7, 8, 70, true);   // An Giang - Kiên Giang

            // Nhánh phụ
            InsertEdge(4, 11, 15, true);  // Tiền Giang - Bến Tre
            InsertEdge(11, 6, 35, false); // Bến Tre → Vĩnh Long (1 chiều)

            // ===== CẠNH TẠO "ĐƯỜNG VÒNG RẺ HƠN" =====

            // đường trực tiếp (đắt)
            InsertEdge(0, 5, 200, false); // HCM → Cần Thơ (đắt)

            // đường vòng (rẻ hơn)
            // HCM → Long An → Tiền Giang → Vĩnh Long → Cần Thơ
            // = 40 + 30 + 25 + 20 = 115 (rẻ hơn 200)

            // ===== CẠNH BẪY (TEST DIJKSTRA) =====
            InsertEdge(2, 5, 300, false); // Bình Dương → Cần Thơ (đắt, dễ bị chọn sai nếu greedy lỗi)

            // ===== CẠNH 1 CHIỀU =====
            InsertEdge(8, 5, 120, false); // Kiên Giang → Cần Thơ (không quay lại)
        }

        //TV2 M4

        public bool ToggleEdgeDirection(int from, int to)
        {
            if (from < 0 || to < 0 || from >= numverts || to >= numverts)
            {
                Console.WriteLine("Lỗi: Địa điểm không tồn tại!");
                return false;
            }

            // Thêm check from == to
            if (from == to)
            {
                Console.WriteLine("Lỗi: Điểm đầu và điểm cuối không được trùng nhau!");
                return false;
            }

            if (adjMatrix[from, to] == INF)
            {
                Console.WriteLine("Lỗi: Cạnh này không tồn tại!");
                return false;
            }

            int cost = adjMatrix[from, to];

            if (adjMatrix[to, from] != INF)
            {
                adjMatrix[to, from] = INF;
                Console.WriteLine("Đã chuyển từ 2 chiều → 1 chiều!");
            }
            else
            {
                adjMatrix[to, from] = cost;
                Console.WriteLine("Đã chuyển từ 1 chiều → 2 chiều!");
            }

            return true;
        }

        public string ExportToCSV(string filePath)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("fromId,toId,cost,isBidirectional");

            bool[,] visited = new bool[numverts, numverts];

            for (int i = 0; i < numverts; i++)
            {
                for (int j = 0; j < numverts; j++)
                {
                    if (i == j) continue;
                    if (adjMatrix[i, j] == INF) continue;
                    if (visited[i, j]) continue;

                    bool isBidirectional = adjMatrix[j, i] != INF;

                    // Thêm .ToLower()
                    sb.AppendLine($"{locations[i].Id},{locations[j].Id},{adjMatrix[i, j]},{isBidirectional.ToString().ToLower()}");

                    visited[i, j] = true;
                    if (isBidirectional)
                        visited[j, i] = true;
                }
            }

            // Thêm try-catch
            try
            {
                System.IO.File.WriteAllText(filePath, sb.ToString());
                return $"Export thành công: {filePath}";
            }
            catch (Exception ex)
            {
                return $"Lỗi ghi file: {ex.Message}";
            }
        }

        // Đổi bool → string, thêm try-catch đọc file
        public string ImportFromCSV(string filePath)
        {

            if (!System.IO.File.Exists(filePath))
                return "Lỗi: File không tồn tại!";

            int successCount = 0;
            int failCount = 0;

            string[] lines;
            try
            {
                lines = System.IO.File.ReadAllLines(filePath);
            }
            catch (Exception ex)
            {
                return $"Lỗi khi đọc file: {ex.Message}";
            }

            for (int i = 0; i < lines.Length; i++)
            {
                if (i == 0) continue;
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] parts = lines[i].Split(',');
                if (parts.Length != 4) { failCount++; continue; }

                string fromId = parts[0].Trim();
                string toId = parts[1].Trim();

                if (!int.TryParse(parts[2].Trim(), out int cost)) { failCount++; continue; }

                bool isBidirectional = parts[3].Trim().ToLower() == "true";

                int fromIndex = FindVertex(fromId);
                int toIndex = FindVertex(toId);

                if (fromIndex == -1 || toIndex == -1) { failCount++; continue; }

                bool ok = InsertEdge(fromIndex, toIndex, cost, isBidirectional);
                if (ok) successCount++;
                else failCount++;
            }

            return $"Import xong: {successCount} thành công, {failCount} thất bại.";
        }
    }
}