#include <filesystem>
#include <fstream>
#include <iostream>
#include <string>
#include <vector>

#include "../Utilities.h"
using namespace std;

struct Shape {
    vector<string> Lines;
    int NumOfBlocks = 0;

    Shape(vector<string> lines) : Lines(lines) {
        for (const auto& line : lines) {
            for (const auto& _char : line) {
                if (_char == '#') {
                    NumOfBlocks++;
                }
            }
        }
    }
};

struct Region {
    int Width;
    int Height;
    int Shape1Count;
    int Shape2Count;
    int Shape3Count;
    int Shape4Count;
    int Shape5Count;

    Region(int width, int height, int s1, int s2, int s3, int s4, int s5)
        : Width(width),
          Height(height),
          Shape1Count(s1),
          Shape2Count(s2),
          Shape3Count(s3),
          Shape4Count(s4),
          Shape5Count(s5) {}
};

void PuzzleSolution(vector<string> input, vector<string> arguments) {
    // Your puzzle solution here
    vector<Shape> shapes;
    vector<Region> regions;
    for (int i = 0; i < 30; i += 5) {
        vector<string> range(input.begin() + i + 1, input.begin() + i + 4);
        shapes.push_back(Shape(range));
    }
    for (int i = 30; i < input.size(); i++) {
        vector<string> split = SplitString(input[i], ":");
        int width = stoi(SplitString(split[0], "x")[0]);
        int height = stoi(SplitString(split[0], "x")[1]);
        int one = stoi(SplitString(split[1].substr(1), " ")[0]);
        int two = stoi(SplitString(split[1].substr(1), " ")[1]);
        int three = stoi(SplitString(split[1].substr(1), " ")[2]);
        int four = stoi(SplitString(split[1].substr(1), " ")[3]);
        int five = stoi(SplitString(split[1].substr(1), " ")[4]);
        regions.push_back(Region(width, height, one, two, three, four, five));
    }

    int total = 0;
    for (const auto& region : regions) {
        int totalRequiredBlocks =
            region.Shape1Count * shapes[0].NumOfBlocks + region.Shape2Count * shapes[1].NumOfBlocks +
            region.Shape3Count * shapes[2].NumOfBlocks + region.Shape4Count * shapes[3].NumOfBlocks +
            region.Shape5Count * shapes[4].NumOfBlocks;
        int available = region.Height * region.Width;
        bool isBigEnough = available >= totalRequiredBlocks;
        bool enoughGridSpace =
            region.Height * region.Width / 9 - (region.Shape1Count + region.Shape2Count + region.Shape3Count +
                                                region.Shape4Count + region.Shape5Count) >
            0;
        cout << "Available grid: " << enoughGridSpace << endl;
        if (enoughGridSpace) {
            total += 1;
        }
    }
    cout << "Total possible: " << total << endl;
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
