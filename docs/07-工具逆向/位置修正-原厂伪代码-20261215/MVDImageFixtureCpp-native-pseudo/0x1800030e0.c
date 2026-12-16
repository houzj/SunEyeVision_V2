// rea decompile_all
// name: FUN_1800030e0
// address: 0x1800030e0
// body: available
// range: 0x1800030e0-0x18000329f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800030e0(undefined8 param_1)

{
  int iVar1;
  HANDLE hFindFile;
  longlong lVar2;
  CHAR *pCVar3;
  char *pcVar4;
  bool bVar5;
  undefined1 auStack_4c8 [32];
  CHAR *local_4a8;
  _WIN32_FIND_DATAA local_498;
  char local_358;
  undefined1 local_357 [271];
  char local_248;
  undefined1 local_247 [271];
  char local_138;
  undefined1 local_137 [271];
  ulonglong local_28;
  
  local_28 = DAT_180008048 ^ (ulonglong)auStack_4c8;
  local_248 = '\0';
  memset(local_247,0,0x103);
  local_138 = '\0';
  memset(local_137,0,0x103);
  sprintf_s(&local_248,0x104,"%s\\");
  sprintf_s(&local_138,0x104,"%s*.*");
  hFindFile = FindFirstFileA(&local_138,&local_498);
  if (hFindFile != (HANDLE)0xffffffffffffffff) {
    iVar1 = FindNextFileA(hFindFile,&local_498);
    while (bVar5 = iVar1 == 0, !bVar5) {
      lVar2 = 2;
      pCVar3 = local_498.cFileName;
      pcVar4 = ".";
      do {
        if (lVar2 == 0) break;
        lVar2 = lVar2 + -1;
        bVar5 = *pCVar3 == *pcVar4;
        pCVar3 = pCVar3 + 1;
        pcVar4 = pcVar4 + 1;
      } while (bVar5);
      if (!bVar5) {
        lVar2 = 3;
        pCVar3 = local_498.cFileName;
        pcVar4 = "..";
        do {
          if (lVar2 == 0) break;
          lVar2 = lVar2 + -1;
          bVar5 = *pCVar3 == *pcVar4;
          pCVar3 = pCVar3 + 1;
          pcVar4 = pcVar4 + 1;
        } while (bVar5);
        if (!bVar5) {
          local_358 = '\0';
          memset(local_357,0,0x103);
          local_4a8 = local_498.cFileName;
          sprintf_s(&local_358,0x104,"%s%s");
          if (((byte)local_498.dwFileAttributes & 0x10) == 0) {
            DeleteFileA(&local_358);
          }
          else {
            FUN_1800030e0(param_1);
          }
        }
      }
      iVar1 = FindNextFileA(hFindFile,&local_498);
    }
    FindClose(hFindFile);
  }
  return;
}

