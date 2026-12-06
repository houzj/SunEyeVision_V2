// rea decompile_all
// name: CMyAlgorithmManager::CopyFileFunction
// address: 0x18001a430
// body: available
// range: 0x18001a430-0x18001a622 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: int __cdecl CMyAlgorithmManager::CopyFileFunction(char const * __ptr64,char const *
   __ptr64) __ptr64 */

int __thiscall
CMyAlgorithmManager::CopyFileFunction(CMyAlgorithmManager *this,char *param_1,char *param_2)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 *puVar4;
  LPCWSTR ***lpExistingFileName;
  LPCWSTR lpNewFileName;
  undefined1 auStack_a8 [32];
  char *local_88;
  undefined4 local_80;
  DWORD local_78;
  undefined8 local_68;
  WCHAR local_60;
  undefined6 uStack_5e;
  ulonglong local_50;
  ulonglong local_48;
  LPCWSTR **local_40 [2];
  ulonglong local_30;
  ulonglong local_28;
  ulonglong local_20;
  
                    /* 0x1a430  15  ?CopyFileFunction@CMyAlgorithmManager@@QEAAHPEBD0@Z */
  local_68 = 0xfffffffffffffffe;
  local_20 = DAT_18003c000 ^ (ulonglong)auStack_a8;
  if ((param_1 == (char *)0x0) || (param_2 == (char *)0x0)) {
    cVar1 = HSlog_ShouldLog(4);
    if (cVar1 != '\0') {
      if ((DAT_18003cf00 & 1) == 0) {
        DAT_18003cf00 = DAT_18003cf00 | 1;
        FUN_180001360();
        atexit(FUN_18002cbc0);
      }
      puVar4 = &DAT_18003cee0;
      if (0xf < DAT_18003cef8) {
        puVar4 = DAT_18003cee0;
      }
      local_80 = 0xfbb;
      local_88 = "CMyAlgorithmManager::CopyFileFunction";
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] CopyFileFunction fail, param error.",puVar4,
                     *(undefined4 *)(this + 0x24938));
    }
    DVar3 = 0xe0000001;
  }
  else {
    FUN_18000aca0(local_40,param_1);
    FUN_18000aca0(&local_60,param_2);
    DVar3 = 0;
    if ((local_30 < 0x105) && (local_50 < 0x105)) {
      lpNewFileName = &local_60;
      if (7 < local_48) {
        lpNewFileName = (LPCWSTR)CONCAT62(uStack_5e,local_60);
      }
      lpExistingFileName = local_40;
      if (7 < local_28) {
        lpExistingFileName = (LPCWSTR ***)local_40[0];
      }
      BVar2 = CopyFileW((LPCWSTR)lpExistingFileName,lpNewFileName,0);
      if (BVar2 == 0) {
        DVar3 = GetLastError();
        cVar1 = HSlog_ShouldLog(4);
        if (cVar1 != '\0') {
          puVar4 = FUN_180001320();
          if (0xf < (ulonglong)puVar4[3]) {
            puVar4 = (undefined8 *)*puVar4;
          }
          local_80 = 0xfd0;
          local_88 = "CMyAlgorithmManager::CopyFileFunction";
          local_78 = DVar3;
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] CopyFile ERROR [%d]",puVar4,
                         *(undefined4 *)(this + 0x24938));
        }
        if (DVar3 == 0x70) {
          DVar3 = 0xe000020c;
        }
      }
    }
    else {
      DVar3 = 0xe0000209;
    }
    if (7 < local_48) {
      operator_delete((void *)CONCAT62(uStack_5e,local_60));
    }
    local_48 = 7;
    local_50 = 0;
    local_60 = L'\0';
    if (7 < local_28) {
      operator_delete(local_40[0]);
    }
  }
  return DVar3;
}

