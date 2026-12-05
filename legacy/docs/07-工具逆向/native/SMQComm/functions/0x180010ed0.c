// rea decompile_all
// name: FUN_180010ed0
// address: 0x180010ed0
// body: available
// range: 0x180010ed0-0x180010fb5 inclusive
// range: 0x180010fb7-0x180011054 inclusive
// range: 0x180011056-0x180011066 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180010fb1 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180011050 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180010ed0(FILE *param_1)

{
  int _FileHandle;
  longlong lVar1;
  char *pcVar2;
  int *piVar3;
  char local_a8;
  undefined7 uStack_a7;
  FILE *local_98;
  ulonglong uStack_90;
  undefined **local_88 [3];
  undefined1 local_70 [16];
  undefined8 local_60;
  undefined8 local_58;
  undefined8 local_50;
  undefined **local_48 [3];
  undefined1 local_30 [40];
  
  local_50 = 0xfffffffffffffffe;
  if (param_1 == (FILE *)0x0) {
    uStack_90 = 0xf;
    local_a8 = '\0';
    local_98 = param_1;
    FUN_180006430(&local_a8,"Failed getting file size. fd is null",0x24);
    std::exception::exception((exception *)local_48);
    local_48[0] = spdlog::spdlog_ex::vftable;
    FUN_18001aad0(local_30,&local_a8);
    if (0xf < uStack_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    uStack_90 = 0xf;
    local_98 = (FILE *)0x0;
    local_a8 = '\0';
    std::exception::exception((exception *)local_88,(exception *)local_48);
    local_88[0] = spdlog::spdlog_ex::vftable;
    local_58 = 0xf;
    local_60 = 0;
    local_70[0] = 0;
    FUN_180006350(local_70,local_30,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_88,(ThrowInfo *)&DAT_18005a640);
  }
  _FileHandle = _fileno(param_1);
  lVar1 = _filelengthi64(_FileHandle);
  if (lVar1 < 0) {
    uStack_90 = 0xf;
    local_98 = (FILE *)0x0;
    local_a8 = '\0';
    FUN_1800066a0(&local_a8,0x20);
    pcVar2 = &local_a8;
    if (0xf < uStack_90) {
      pcVar2 = (char *)CONCAT71(uStack_a7,local_a8);
    }
    builtin_strncpy(pcVar2,"Failed getting file size from fd",0x20);
    local_98 = (FILE *)0x20;
    pcVar2 = &local_a8;
    if (0xf < uStack_90) {
      pcVar2 = (char *)CONCAT71(uStack_a7,local_a8);
    }
    pcVar2[0x20] = '\0';
    piVar3 = _errno();
    FUN_180010cd0(local_48,&local_a8,*piVar3);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_48,(ThrowInfo *)&DAT_18005a640);
  }
  return;
}

