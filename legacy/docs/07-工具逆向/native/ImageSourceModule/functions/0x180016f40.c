// rea decompile_all
// name: CMyAlgorithmManager::AddImage2CircleList
// address: 0x180016f40
// body: available
// range: 0x180016f40-0x18001707a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* private: int __cdecl CMyAlgorithmManager::AddImage2CircleList(char const * __ptr64) __ptr64 */

int __thiscall CMyAlgorithmManager::AddImage2CircleList(CMyAlgorithmManager *this,char *param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  LPCRITICAL_SECTION lpCriticalSection_00;
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  
                    /* 0x16f40  5  ?AddImage2CircleList@CMyAlgorithmManager@@AEAAHPEBD@Z */
  if (param_1 == (char *)0x0) {
    iVar2 = -0x1fffffff;
  }
  else {
    cVar1 = HSlog_ShouldLog(1);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar3 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar3 = DAT_18003cee0;
      }
      HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] Add file [%s]",puVar3,
                     *(undefined4 *)(this + 0x24938),"CMyAlgorithmManager::AddImage2CircleList",
                     0xbe3,param_1);
    }
    lpCriticalSection = (LPCRITICAL_SECTION)(this + 0x24898);
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(lpCriticalSection);
    }
    lpCriticalSection_00 = (LPCRITICAL_SECTION)(this + 0x248e8);
    if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(lpCriticalSection_00);
    }
    FUN_18000b820((longlong)(this + 0x248c0),param_1);
    if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection_00);
    }
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection);
    }
    iVar2 = 0;
  }
  return iVar2;
}

