// rea decompile_all
// name: CMyAlgorithmManager::CopyFileLinux
// address: 0x18001a630
// body: available
// range: 0x18001a630-0x18001a848 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: bool __cdecl CMyAlgorithmManager::CopyFileLinux(char const * __ptr64,char const *
   __ptr64) __ptr64 */

bool __thiscall
CMyAlgorithmManager::CopyFileLinux(CMyAlgorithmManager *this,char *param_1,char *param_2)

{
  char cVar1;
  int iVar2;
  FILE *_File;
  FILE *_File_00;
  size_t sVar3;
  undefined8 *puVar4;
  bool bVar5;
  undefined1 auStack_478 [32];
  char *local_458;
  undefined4 local_450;
  undefined8 local_448;
  undefined1 local_438;
  undefined1 local_437 [1023];
  ulonglong local_38;
  
                    /* 0x1a630  16  ?CopyFileLinux@CMyAlgorithmManager@@QEAA_NPEBD0@Z */
  local_448 = 0xfffffffffffffffe;
  local_38 = DAT_18003c000 ^ (ulonglong)auStack_478;
  bVar5 = true;
  _File = fopen(param_1,"r");
  _File_00 = fopen(param_2,"w+");
  if ((_File == (FILE *)0x0) || (_File_00 == (FILE *)0x0)) {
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
      local_450 = 0xff6;
      local_458 = "CMyAlgorithmManager::CopyFileLinux";
      HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] return false",puVar4,
                     *(undefined4 *)(this + 0x24938));
    }
    bVar5 = false;
  }
  else {
    local_438 = 0;
    memset(local_437,0,0x3ff);
    sVar3 = fread(&local_438,1,0x400,_File);
    iVar2 = (int)sVar3;
    while (0 < iVar2) {
      fwrite(&local_438,1,(longlong)(int)sVar3,_File_00);
      sVar3 = fread(&local_438,1,0x400,_File);
      iVar2 = (int)sVar3;
    }
  }
  if (_File != (FILE *)0x0) {
    fclose(_File);
  }
  if (_File_00 != (FILE *)0x0) {
    fclose(_File_00);
  }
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
    local_450 = 0x1006;
    local_458 = "CMyAlgorithmManager::CopyFileLinux";
    HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] return true",puVar4,*(undefined4 *)(this + 0x24938));
  }
  return bVar5;
}

