using System;
using System.Collections.Generic;
using System.Numerics;
using ArrowDynamics.Core;
using Box2DSharp.Dynamics;

namespace ArrowDynamics.Playtest
{
    /// <summary>
    /// Plans a flight route around obstacles, the way a player threads an arrow through a window
    /// or under a lintel: an occupancy grid of the world as it stands, A* with a clearance margin,
    /// then the fewest straight legs that keep clear. The bot flies it with slow-motion steering.
    /// </summary>
    public sealed class Router
    {
        public const float Cell = 0.5f;
        private readonly Sim _s;
        private readonly int _w, _h;
        private readonly object[] _owner;   // what fills each cell (null = air)
        private readonly bool[] _near;      // within one cell of something solid
        private readonly byte[] _clear;     // cells to the nearest solid, capped at MaxClear
        private const int MaxClear = 8;     // 4 m: beyond this, open sky costs the same everywhere

        private static readonly object Beam = new object();

        public Router(Sim s)
        {
            _s = s;
            _w = (int)MathF.Ceiling(s.def.size.x / Cell) + 1;
            _h = (int)MathF.Ceiling((s.def.size.y + 6f) / Cell) + 1;
            _owner = new object[_w * _h];
            _near = new bool[_w * _h];
            _clear = new byte[_w * _h];
            for (int y = 0; y < _h; y++)
                for (int x = 0; x < _w; x++)
                    _owner[y * _w + x] = s.SolidAt(Centre(x, y));
            foreach (var z in s.zones)
            {
                if (!z.active || (z.def.kind != ZoneKind.Laser && z.def.kind != ZoneKind.Barrier)) continue;
                for (int y = Math.Max(0, (int)(z.y0 / Cell)); y <= Math.Min(_h - 1, (int)(z.y1 / Cell)); y++)
                    for (int x = Math.Max(0, (int)(z.x0 / Cell)); x <= Math.Min(_w - 1, (int)(z.x1 / Cell)); x++)
                        _owner[y * _w + x] ??= Beam;
            }
            Distances();
            for (int y = 0; y < _h; y++)
                for (int x = 0; x < _w; x++)
                {
                    if (_owner[y * _w + x] != null) continue;
                    for (int dy = -1; dy <= 1 && !_near[y * _w + x]; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy;
                            if (nx < 0 || ny < 0 || nx >= _w || ny >= _h || _owner[ny * _w + nx] != null) { _near[y * _w + x] = true; break; }
                        }
                }
        }

        private void Distances()
        {
            var q = new Queue<int>();
            for (int i = 0; i < _clear.Length; i++)
            {
                if (_owner[i] != null) { _clear[i] = 0; q.Enqueue(i); }
                else _clear[i] = MaxClear;
            }
            // Treat the top edge of the level as open sky and the sides as walls.
            while (q.Count > 0)
            {
                int i = q.Dequeue(); int x = i % _w, y = i / _w;
                int d = _clear[i] + 1;
                if (d >= MaxClear) continue;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (!In(nx, ny)) continue;
                        int j = ny * _w + nx;
                        if (_clear[j] > d) { _clear[j] = (byte)d; q.Enqueue(j); }
                    }
            }
        }

        private static Vector2 Centre(int x, int y) => new Vector2((x + 0.5f) * Cell, (y + 0.5f) * Cell);
        private bool In(int x, int y) => x >= 0 && y >= 0 && x < _w && y < _h;

        /// <summary>
        /// Waypoints from <paramref name="from"/> to the goal (the last one inside or at it), or
        /// null if there is no way through with clearance.
        /// </summary>
        public List<Vector2> Route(Vector2 from, Vector2 goalAt, object goal)
        {
            int sx = (int)(from.X / Cell), sy = (int)(from.Y / Cell);
            if (!In(sx, sy)) return null;
            bool IsGoal(int i, int x, int y)
            {
                var o = _owner[i];
                if (o != null && goal != null && (o == goal || (o is ActorPart ap && ap.actor == goal))) return true;
                return Vector2.Distance(Centre(x, y), goalAt) < 0.6f;
            }
            var cost = new float[_w * _h];
            var prev = new int[_w * _h];
            Array.Fill(cost, float.MaxValue);
            Array.Fill(prev, -1);
            var open = new PriorityQueue<int, float>();
            int start = sy * _w + sx;
            cost[start] = 0f;
            open.Enqueue(start, Vector2.Distance(from, goalAt));
            int found = -1, expanded = 0;
            while (open.Count > 0 && expanded++ < 200000)
            {
                int i = open.Dequeue();
                int x = i % _w, y = i / _w;
                if (IsGoal(i, x, y)) { found = i; break; }
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        int nx = x + dx, ny = y + dy;
                        if (!In(nx, ny)) continue;
                        int j = ny * _w + nx;
                        bool goalCell = IsGoal(j, nx, ny);
                        if (!goalCell && _owner[j] != null) continue;
                        // Squeezing diagonally between two solid cells is not a gap an arrow can use.
                        if (dx != 0 && dy != 0 && (_owner[y * _w + nx] != null && _owner[ny * _w + x] != null)) continue;
                        float step = (dx != 0 && dy != 0 ? 1.414f : 1f) * Cell;
                        // Prefer open air: an arrow wobbles as it is steered, so hugging a wall or the ground is fragile.
                        float tight = goalCell ? 0f : (MaxClear - _clear[j]) / (float)MaxClear;
                        float c = cost[i] + step * (1f + 4f * tight * tight + (_near[j] && !goalCell ? 6f : 0f));
                        if (c < cost[j])
                        {
                            cost[j] = c; prev[j] = i;
                            open.Enqueue(j, c + Vector2.Distance(Centre(nx, ny), goalAt));
                        }
                    }
            }
            if (found < 0) return null;
            var cells = new List<int>();
            for (int i = found; i >= 0; i = prev[i]) cells.Add(i);
            cells.Reverse();
            var pts = new List<Vector2>();
            foreach (int i in cells) pts.Add(Centre(i % _w, i / _w));
            pts[0] = from;
            pts[pts.Count - 1] = goalAt;
            // Fewest straight legs that stay clear.
            var legs = new List<Vector2> { pts[0] };
            int k = 0;
            while (k < pts.Count - 1)
            {
                int far = k + 1;
                for (int j = pts.Count - 1; j > k + 1; j--)
                {
                    int lo = MaxClear;
                    for (int q = k; q <= j; q++) lo = Math.Min(lo, _clear[cells[q]]);
                    if (Clear(pts[k], pts[j], goal, Math.Max(1, lo))) { far = j; break; }
                }
                legs.Add(pts[far]);
                k = far;
            }
            return legs;
        }

        private bool Clear(Vector2 a, Vector2 b, object goal, float minClear = 3f)
        {
            float len = Vector2.Distance(a, b);
            int n = Math.Max(2, (int)(len / (Cell * 0.5f)));
            for (int i = 1; i < n; i++)
            {
                var p = Vector2.Lerp(a, b, i / (float)n);
                int x = (int)(p.X / Cell), y = (int)(p.Y / Cell);
                if (!In(x, y)) return false;
                int c = y * _w + x;
                var o = _owner[c];
                if (o != null && goal != null && (o == goal || (o is ActorPart ap && ap.actor == goal))) continue;
                bool ends = Vector2.Distance(p, b) < 2.5f || Vector2.Distance(p, a) < 1.5f;
                // Keep legs as clear as the cells they replace: no straight line may cut closer to a wall
                // than the planned path came, so legs are only merged across open air.
                if (o != null || (!ends && _clear[c] < Math.Min(3, (int)minClear))) return false;
            }
            return true;
        }
    }
}
