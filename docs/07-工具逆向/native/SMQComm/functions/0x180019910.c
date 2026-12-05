// rea decompile_all
// name: FUN_180019910
// address: 0x180019910
// body: available
// range: 0x180019910-0x180019a5f inclusive
// range: 0x180019a65-0x180019a89 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800199fa to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800199c0) */
/* WARNING: Removing unreachable block (ram,0x0001800199d5) */

undefined8 FUN_180019910(char *param_1,longlong param_2)

{
  undefined8 uVar1;
  undefined1 auStack_98 [48];
  int local_68 [2];
  undefined1 local_60 [16];
  undefined8 local_50;
  undefined8 local_48;
  undefined8 local_40;
  void *local_38;
  undefined4 local_30;
  undefined2 local_2c;
  undefined1 uStack_2a;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_98;
  if (param_2 == 0) {
    uVar1 = 0xe0000001;
  }
  else if ((*param_1 == '\0') && (Sleep(1), *param_1 == '\0')) {
    uVar1 = 0xe0000008;
  }
  else {
    if (param_1[1] == '\0') {
      local_20 = 0xf;
      local_38 = (void *)0x5f746c7561666564;
      local_30 = 0x67676f6c;
      local_2c = 0x7265;
      local_28 = 0xe;
      uStack_2a = 0;
      local_68[0] = FUN_1800195d0(param_1,&local_38,param_2);
      if (local_68[0] != 0) {
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_68,(ThrowInfo *)&DAT_18005a708);
      }
      LOCK();
      *(undefined4 *)(*(longlong *)(param_1 + 8) + 0x40) = 2;
      UNLOCK();
      local_48 = 0xf;
      local_50 = 0;
      local_60[0] = 0;
      FUN_180006430(local_60,"%Y-%m-%d %H:%M:%S.%e %-5L [%t] %v",0x21);
      FUN_180017c30(*(undefined8 *)(param_1 + 8),local_60);
      if (0xf < local_20) {
        operator_delete(local_38);
      }
      param_1[1] = '\x01';
    }
    uVar1 = 0;
  }
  return uVar1;
}

