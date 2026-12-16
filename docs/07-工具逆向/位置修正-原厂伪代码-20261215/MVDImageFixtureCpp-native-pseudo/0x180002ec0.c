// rea decompile_all
// name: FUN_180002ec0
// address: 0x180002ec0
// body: available
// range: 0x180002ec0-0x1800030d9 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180002ec0(undefined8 param_1)

{
  int iVar1;
  BOOL BVar2;
  HANDLE hFindFile;
  HANDLE hFile;
  longlong lVar3;
  longlong lVar4;
  CHAR *pCVar5;
  char *pcVar6;
  bool bVar7;
  undefined1 auStackY_4e8 [32];
  LARGE_INTEGER local_4a8;
  undefined8 local_4a0;
  _WIN32_FIND_DATAA local_498;
  char local_358;
  undefined1 local_357 [271];
  char local_248;
  undefined1 local_247 [271];
  char local_138;
  undefined1 local_137 [271];
  ulonglong local_28;
  
  local_28 = DAT_180008048 ^ (ulonglong)auStackY_4e8;
  lVar4 = 0;
  local_358 = '\0';
  local_4a0 = param_1;
  memset(local_357,0,0x103);
  local_138 = '\0';
  memset(local_137,0,0x103);
  sprintf_s(&local_358,0x104,"%s\\");
  sprintf_s(&local_138,0x104,"%s*.*");
  hFindFile = FindFirstFileA(&local_138,&local_498);
  if (hFindFile == (HANDLE)0xffffffffffffffff) {
    lVar4 = 0;
  }
  else {
    iVar1 = FindNextFileA(hFindFile,&local_498);
    while (bVar7 = iVar1 == 0, !bVar7) {
      lVar3 = 2;
      pCVar5 = local_498.cFileName;
      pcVar6 = ".";
      do {
        if (lVar3 == 0) break;
        lVar3 = lVar3 + -1;
        bVar7 = *pCVar5 == *pcVar6;
        pCVar5 = pCVar5 + 1;
        pcVar6 = pcVar6 + 1;
      } while (bVar7);
      if (!bVar7) {
        lVar3 = 3;
        pCVar5 = local_498.cFileName;
        pcVar6 = "..";
        do {
          if (lVar3 == 0) break;
          lVar3 = lVar3 + -1;
          bVar7 = *pCVar5 == *pcVar6;
          pCVar5 = pCVar5 + 1;
          pcVar6 = pcVar6 + 1;
        } while (bVar7);
        if (!bVar7) {
          local_248 = '\0';
          memset(local_247,0,0x103);
          sprintf_s(&local_248,0x104,"%s%s");
          if (((byte)local_498.dwFileAttributes & 0x10) == 0) {
            hFile = CreateFileA(&local_248,0x80000000,1,(LPSECURITY_ATTRIBUTES)0x0,3,0x80,
                                (HANDLE)0x0);
            if (hFile != (HANDLE)0xffffffffffffffff) {
              BVar2 = GetFileSizeEx(hFile,&local_4a8);
              if (BVar2 != 0) {
                lVar4 = lVar4 + local_4a8.QuadPart;
              }
              CloseHandle(hFile);
            }
          }
          else {
            lVar3 = FUN_180002ec0(local_4a0);
            lVar4 = lVar4 + lVar3;
          }
        }
      }
      iVar1 = FindNextFileA(hFindFile,&local_498);
    }
    FindClose(hFindFile);
  }
  return lVar4;
}

