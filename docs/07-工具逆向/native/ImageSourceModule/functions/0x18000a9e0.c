// rea decompile_all
// name: FUN_18000a9e0
// address: 0x18000a9e0
// body: available
// range: 0x18000a9e0-0x18000ab90 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_18000a9e0(longlong *param_1)

{
  ulonglong uVar1;
  LPCWSTR **pppWVar2;
  bool bVar3;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 local_60;
  LPCWSTR *local_58 [2];
  longlong local_48;
  ulonglong local_40;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
  local_60 = 0xfffffffffffffffe;
  local_18 = DAT_18003c000 ^ (ulonglong)auStack_88;
  local_68 = 0;
  FUN_18000a8e0((ulonglong *)local_58);
  pppWVar2 = local_58;
  if (7 < local_40) {
    pppWVar2 = (LPCWSTR **)local_58[0];
  }
  FUN_18000acd0(&local_38,(LPCWSTR)pppWVar2);
  uVar1 = FUN_18000add0(local_58,0x5c);
  if (uVar1 == 0xffffffffffffffff) {
    uVar1 = FUN_18000add0(local_58,0x2f);
    if (uVar1 == 0xffffffffffffffff) {
      param_1[3] = 7;
      param_1[2] = 0;
      *(undefined2 *)param_1 = 0;
      if (local_40 < 8) {
        if (local_48 + 1 != 0) {
          memmove(param_1,local_58,(local_48 + 1) * 2);
        }
      }
      else {
        *param_1 = (longlong)local_58[0];
        local_58[0] = (LPCWSTR *)0x0;
      }
      param_1[2] = local_48;
      param_1[3] = local_40;
      local_40 = 7;
      local_48 = 0;
      local_58[0] = (LPCWSTR *)((ulonglong)local_58[0] & 0xffffffffffff0000);
      if (0xf < local_20) {
        operator_delete((void *)CONCAT71(uStack_37,local_38));
      }
      bVar3 = local_40 < 8;
      goto LAB_18000ab5d;
    }
    FUN_180001c30((longlong *)local_58,param_1,0,uVar1);
    if (0xf < local_20) {
      operator_delete((void *)CONCAT71(uStack_37,local_38));
      bVar3 = local_40 < 8;
      goto LAB_18000ab5d;
    }
  }
  else {
    FUN_180001c30((longlong *)local_58,param_1,0,uVar1);
    if (0xf < local_20) {
      operator_delete((void *)CONCAT71(uStack_37,local_38));
    }
  }
  bVar3 = local_40 < 8;
LAB_18000ab5d:
  local_20 = 0xf;
  local_28 = 0;
  local_38 = 0;
  if (!bVar3) {
    operator_delete(local_58[0]);
  }
  return param_1;
}

