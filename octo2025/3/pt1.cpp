#include <filesystem>
#include <fstream>
#include <iostream>
#include <sstream>
#include <stack>
#include <string>
#include <vector>

#include "../../2025/Utilities.h"
using namespace std;

// Input:
// -59640 -80328 -80388 - / -61773 58754 + -

// Result
// ((-59640 / (-80328 - -80388)) - (-61773 + 58754))

// Final result = 2025

void PuzzleSolution(vector<string> input, vector<string> arguments) {
    // Parse the RPN expression from the input
    string line = input[0];
    vector<string> tokens;

    // Split by spaces
    stringstream ss(line);
    string token;
    while (ss >> token) {
        tokens.push_back(token);
    }

    // Evaluate using a stack
    stack<long long> st;

    for (const string& token : tokens) {
        // Check if token is an operator (single character that's +, -, *, or /)
        bool isOperator = (token.length() == 1) && (token == "+" || token == "-" || token == "*" || token == "/");

        if (isOperator) {
            // Pop two operands (right first, then left)
            long long right = st.top();
            st.pop();
            long long left = st.top();
            st.pop();

            long long result;
            if (token == "+") {
                result = left + right;
            } else if (token == "-") {
                result = left - right;
            } else if (token == "*") {
                result = left * right;
            } else if (token == "/") {
                result = left / right;
            }

            st.push(result);
        } else {
            // It's a number (possibly negative)
            long long num = stoll(token);
            st.push(num);
        }
    }

    cout << "Result: " << st.top() << endl;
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
