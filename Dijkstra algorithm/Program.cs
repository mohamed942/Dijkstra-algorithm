namespace Dijkstra_algorithm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Dictionary<string, Dictionary<string, int>> graph = new Dictionary<string, Dictionary<string,int>>();
            graph.Add("start", new Dictionary<string, int>() { {"A", 6 }, {"B", 2 } });
            graph.Add("A", new Dictionary<string, int>() { { "finish", 1 } });
            graph.Add("B", new Dictionary<string, int>() { { "A", 3 }, { "finish", 5 } });


            Dictionary<string, int> costs = new Dictionary<string, int>();
            costs.Add("A", 6);
            costs.Add("B", 2);
            costs.Add("finish", int.MinValue);

            Dictionary<string, string> parents = new Dictionary<string, string>();
            parents.Add("A", "start");
            parents.Add("B", "start");
            parents.Add("finish", null);

            Dictionary<string, int> processed = new Dictionary<string, int>();

            KeyValuePair<string,int> node = find_lowest_cost_node(costs, processed);
            KeyValuePair<string, int> none = new KeyValuePair<string, int>("", 0);
            while (node.Key != none.Key)
            {
                int cost = costs[node.Key];
                foreach (var neighbor in graph[node.Key])
                {
                    int new_cost = cost + neighbor.Value;
                    if (new_cost < costs[neighbor.Key])
                    {
                        costs[neighbor.Key] = new_cost;
                        parents[neighbor.Key] = node.Key;
                    }
                }
                processed.Add(node.Key, cost);
                node = find_lowest_cost_node(costs, processed);
            }
            Console.WriteLine(costs["finish"]);
            Console.ReadKey();

        }


        public static KeyValuePair<string,int> find_lowest_cost_node(Dictionary<string,int> costs, Dictionary<string, int> processed)
        {
            int lowest_cost = int.MinValue;
            KeyValuePair<string,int> lowest_cost_node = new KeyValuePair<string,int>("",0);
            foreach (var cost in costs)
            {
                if (cost.Value < lowest_cost && !processed.ContainsKey(cost.Key))
                {
                    lowest_cost = cost.Value;
                    lowest_cost_node = cost;
                }
            }
            return lowest_cost_node;
        }
    }
}
