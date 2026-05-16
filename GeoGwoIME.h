// filepath: /c:/Users/Administrator/Desktop/SimpleIME/GeoGwoIME_CPP/GeoGwoIME.h
/*
 * GeoGwoIME - Header File
 * 
 * This header file contains declarations for the GeoGwoIME project.
 * It includes necessary includes, constants, and function prototypes.
 */

#ifndef GEOGWOIME_H
#define GEOGWOIME_H

#include <windows.h>
#include <string>
#include <vector>
#include <unordered_map>

// Constants
static const wchar_t MAIN_WINDOW_CLASS[] = L"GeoGwoIME_MainWindow";
static const wchar_t CANDIDATE_WINDOW_CLASS[] = L"GeoGwoIME_CandidateWindow";
static const wchar_t EDIT_WINDOW_CLASS[] = L"Edit";

// Global Variables
extern HWND g_hMainWindow;
extern HWND g_hEdit;
extern HWND g_hStatusBar;
extern HWND g_hCandidateWindow;

extern std::wstring g_pinyinBuffer;
extern std::vector<std::wstring> g_candidates;
extern std::unordered_map<std::wstring, std::vector<std::wstring>> g_dictionary;

extern bool g_isChineseMode;
extern bool g_isFullWidth;
extern bool g_candidateWindowVisible;
extern int g_highlightedIndex;

// Function Prototypes
void InitializeDictionary();
bool LoadDictionaryFromFile(const wchar_t* filePath);
void SearchCandidates(const std::wstring& pinyinPrefix);
void UpdateStatusBar();
void ShowCandidateWindow();
void HideCandidateWindow();
void CommitCandidate(int index);
void CommitPinyin();
void HandleBackspace();
LRESULT CALLBACK EditSubclassProc(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam,
                                   UINT_PTR uIdSubclass, DWORD_PTR dwRefData);

#endif // GEOGWOIME_H