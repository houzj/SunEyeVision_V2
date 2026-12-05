// rea decompile_all
// name: CMyAlgorithmManager::ThridImageThreadProcess
// address: 0x180017080
// body: available
// range: 0x180017080-0x18001719b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: int __cdecl CMyAlgorithmManager::ThridImageThreadProcess(void) __ptr64 */

int __thiscall CMyAlgorithmManager::ThridImageThreadProcess(CMyAlgorithmManager *this)

{
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  
                    /* 0x17080  47  ?ThridImageThreadProcess@CMyAlgorithmManager@@QEAAHXZ */
  this[0x25d34] = (CMyAlgorithmManager)0x0;
  do {
    WaitForSingleObject(*(HANDLE *)(this + 0x25d38),0x7fffffff);
    if (this[0x25d34] == (CMyAlgorithmManager)0x1) {
      return 0;
    }
    iVar2 = AddShareMemoryImgToList(this,*(char **)(this + 0x25d28));
    if ((iVar2 != 0) && (cVar1 = HSlog_ShouldLog(4), cVar1 != '\0')) {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar3 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar3 = DAT_18003cee0;
      }
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] AddShareMemoryImgToList return erro [%x]",puVar3,
                     *(undefined4 *)(this + 0x24938),"CMyAlgorithmManager::ThridImageThreadProcess",
                     0xc0e,iVar2);
    }
    if (*(HANDLE *)(this + 0x25d48) != (HANDLE)0x0) {
      SetEvent(*(HANDLE *)(this + 0x25d48));
    }
  } while (this[0x25d34] == (CMyAlgorithmManager)0x0);
  return 0;
}

