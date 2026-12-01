#include <filesystem>
#include <fstream>
#include <iostream>
#include <map>
#include <queue>
#include <regex>
#include <set>
#include <sstream>
#include <stack>
#include <string>
#include <vector>

#include "../../2025/Utilities.h"
using namespace std;

struct Edge {
    string to;
    bool isEven;  // true if edge can be traversed on even timesteps
};

void PuzzleSolution(vector<string> input, vector<string> arguments) {
    bool allowIdling = true;  // Default: allow idling

    // Check if "noidle" argument is passed
    for (const auto& arg : arguments) {
        if (arg == "noidle") {
            allowIdling = false;
            cout << "Running WITHOUT idling capability\n";
        }
    }

    // Parse the graph
    map<string, vector<Edge>> graph;
    regex edgePattern("\"([^\"]+)\"\\s*--\\s*\"([^\"]+)\"\\s*\\[timestep=\"(even|odd)\"\\]");

    for (const string& line : input) {
        smatch match;
        if (regex_search(line, match, edgePattern)) {
            string from = match[1].str();
            string to = match[2].str();
            bool isEven = (match[3].str() == "even");

            // Undirected graph, add edge in both directions
            graph[from].push_back({to, isEven});
            graph[to].push_back({from, isEven});
        }
    }

    // BFS to find shortest paths with time constraints
    // State: (node, timestep % 2)
    // We track: distance to each state, and count of paths to each state

    map<pair<string, int>, int> dist;             // (node, parity) -> shortest distance
    map<pair<string, int>, long long> pathCount;  // (node, parity) -> count of shortest paths
    set<pair<string, int>> processed;             // Track fully processed states (node, parity)

    priority_queue<tuple<int, string, int>, vector<tuple<int, string, int>>, greater<tuple<int, string, int>>> pq;
    pq.push({0, "AA", 0});
    dist[{"AA", 0}] = 0;
    pathCount[{"AA", 0}] = 1;

    while (!pq.empty()) {
        auto [d, node, timestep] = pq.top();
        pq.pop();

        int parity = timestep % 2;
        auto state = make_pair(node, parity);

        // Skip if this state has already been fully processed
        // (Dijkstra guarantees first pop is optimal for this state)
        if (processed.count(state)) {
            continue;
        }
        processed.insert(state);

        // Note: No need for distance check - Dijkstra guarantees optimality on first pop

        // Try moving to adjacent nodes
        if (graph.count(node)) {
            for (const Edge& edge : graph[node]) {
                bool canTraverse = (timestep % 2 == 0 && edge.isEven) || (timestep % 2 == 1 && !edge.isEven);

                if (canTraverse) {
                    int newTimestep = timestep + 1;
                    int newParity = newTimestep % 2;
                    int newDist = d + 1;

                    auto newState = make_pair(edge.to, newParity);

                    if (!dist.count(newState) || dist[newState] > newDist) {
                        dist[newState] = newDist;
                        pathCount[newState] = pathCount[state];
                        pq.push({newDist, edge.to, newTimestep});
                    } else if (dist[newState] == newDist) {
                        pathCount[newState] += pathCount[state];
                    }
                }
            }
        }

        // Try idling (waiting at current intersection)
        if (allowIdling) {
            int newTimestep = timestep + 1;
            int newParity = newTimestep % 2;
            int newDist = d + 1;

            auto newState = make_pair(node, newParity);

            if (!dist.count(newState) || dist[newState] > newDist) {
                dist[newState] = newDist;
                pathCount[newState] = pathCount[state];
                pq.push({newDist, node, newTimestep});
            } else if (dist[newState] == newDist) {
                pathCount[newState] += pathCount[state];
            }
        }
    }

    // Find the shortest distance to ZZ
    int minDist = INT_MAX;
    long long totalPaths = 0;

    for (int parity = 0; parity <= 1; parity++) {
        auto state = make_pair(string("ZZ"), parity);
        if (dist.count(state)) {
            if (dist[state] < minDist) {
                minDist = dist[state];
                totalPaths = pathCount[state];
            } else if (dist[state] == minDist) {
                totalPaths += pathCount[state];
            }
        }
    }

    cout << "Shortest distance to ZZ: " << minDist << endl;
    cout << "Number of shortest paths: " << totalPaths << endl;

    // Additional analysis
    if (allowIdling) {
        cout << "\nIdling analysis:" << endl;
        cout << "- Total states explored: " << dist.size() << endl;
        cout << "- ZZ reachable at parity 0: " << (dist.count({"ZZ", 0}) ? "Yes" : "No");
        if (dist.count({"ZZ", 0})) cout << " (distance: " << dist[{"ZZ", 0}] << ")";
        cout << endl;
        cout << "- ZZ reachable at parity 1: " << (dist.count({"ZZ", 1}) ? "Yes" : "No");
        if (dist.count({"ZZ", 1})) cout << " (distance: " << dist[{"ZZ", 1}] << ")";
        cout << endl;
    }
}

int main(int argc, char* argv[]) {
    // Decide between sample or actual input
    bool readSample = false;
    vector<string> additionalArguments;
    if (argc > 1 && string(argv[1]) == "sample") {
        readSample = true;
        cout << "Using sample input\n";
    }

    // Gather additional inputs
    for (int i = (readSample ? 2 : 1); i < argc; i++) {
        additionalArguments.push_back(argv[i]);
    }

    // Read input files
    string currentPath = filesystem::current_path().string();
    string inputPath = currentPath + (readSample ? "/sampleInput.txt" : "/input.txt");
    vector<string> input = ReadFile(inputPath);

    // Run puzzle solution
    PuzzleSolution(input, additionalArguments);
}

// g++ -o pt1.exe .\pt1.cpp ..\Utilities.cpp
// g++ -std=c++23 -o pt1 ./pt1.cpp ../../2025/Utilities.cpp
