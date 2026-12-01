#include <filesystem>
#include <fstream>
#include <iostream>
#include <map>
#include <queue>
#include <regex>
#include <set>
#include <string>
#include <vector>

#include "../../2025/Utilities.h"
using namespace std;

void PuzzleSolution(vector<string> input, vector<string> arguments) {
    // Parse the directed graph (A -> B means A must come before B)
    map<int, vector<int>> graph;  // adjacency list
    map<int, int> indegree;       // incoming edge count
    set<int> allNodes;

    regex edgePattern("\"(\\d+)\"\\s*->\\s*\"(\\d+)\"");

    for (const string& line : input) {
        smatch match;
        if (regex_search(line, match, edgePattern)) {
            int from = stoi(match[1].str());
            int to = stoi(match[2].str());

            graph[from].push_back(to);
            indegree[to]++;

            allNodes.insert(from);
            allNodes.insert(to);

            // Initialize indegree for from if not already there
            if (indegree.find(from) == indegree.end()) {
                indegree[from] = 0;
            }
        }
    }

    // Kahn's algorithm for topological sorting
    queue<int> q;
    vector<int> result;

    // Find all nodes with no incoming edges
    for (int node : allNodes) {
        if (indegree[node] == 0) {
            q.push(node);
        }
    }

    while (!q.empty()) {
        int node = q.front();
        q.pop();
        result.push_back(node);

        // Remove this node from graph and reduce indegree of neighbors
        if (graph.count(node)) {
            for (int neighbor : graph[node]) {
                indegree[neighbor]--;
                if (indegree[neighbor] == 0) {
                    q.push(neighbor);
                }
            }
        }
    }

    // Check if we have a valid topological sort (all nodes included)
    if (result.size() != allNodes.size()) {
        cout << "Error: Cycle detected in graph! Cannot perform topological sort." << endl;
        return;
    }

    // Output the result
    cout << "Topological sort order (" << result.size() << " tasks):" << endl;
    cout << "(";
    for (size_t i = 0; i < result.size(); i++) {
        if (i > 0) cout << " -> ";
        cout << result[i];
    }
    cout << ")" << endl;

    // Also output as comma-separated for easier copying
    cout << "\nSequence: [";
    for (size_t i = 0; i < result.size(); i++) {
        if (i > 0) cout << ", ";
        cout << result[i];
    }
    cout << "]" << endl;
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

    // Read input files (using sample2.txt and input2.txt)
    string currentPath = filesystem::current_path().string();
    string inputPath = currentPath + (readSample ? "/sample2.txt" : "/input2.txt");
    vector<string> input = ReadFile(inputPath);

    // Run puzzle solution
    PuzzleSolution(input, additionalArguments);
}

// g++ -std=c++23 -o pt2 ./pt2.cpp ../../2025/Utilities.cpp
