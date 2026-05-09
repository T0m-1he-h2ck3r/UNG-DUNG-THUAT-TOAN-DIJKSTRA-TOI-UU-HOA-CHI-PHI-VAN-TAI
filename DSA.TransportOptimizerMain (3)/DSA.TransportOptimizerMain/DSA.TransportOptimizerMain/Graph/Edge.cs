using System;

namespace DSA.TransportOptimizer.Graph
{
    public class Edge
    {
        // ─── DỮ LIỆU CƠ BẢN ─────────────────────────────
        public int FromIndex { get; set; }
        public int ToIndex { get; set; }
        public int Cost { get; set; }

        // ✅ THÊM
        public bool IsBidirectional { get; set; }

        // ─── PHỤC VỤ HIỂN THỊ ───────────────────────────
        public string FromName { get; set; }
        public string ToName { get; set; }

        // ─── CONSTRUCTOR ────────────────────────────────
        public Edge(
            int fromIndex,
            int toIndex,
            int cost,
            bool isBidirectional = false,
            string fromName = "",
            string toName = "")
        {
            FromIndex = fromIndex;
            ToIndex = toIndex;
            Cost = cost;

            // ✅ THÊM
            IsBidirectional = isBidirectional;

            FromName = fromName;
            ToName = toName;
        }

        // ─── HIỂN THỊ UI ────────────────────────────────
        public override string ToString()
        {
            string from = string.IsNullOrEmpty(FromName)
                ? FromIndex.ToString()
                : FromName;

            string to = string.IsNullOrEmpty(ToName)
                ? ToIndex.ToString()
                : ToName;

            // ✅ tự đổi mũi tên
            string arrow = IsBidirectional ? "↔" : "→";

            return $"{from} {arrow} {to} | Cost: {Cost}";
        }
    }
}