// rea decompile_all
// name: FUN_18000b840
// address: 0x18000b840
// body: available
// range: 0x18000b840-0x18000b8fd inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_18000b840(longlong *param_1,undefined4 *param_2,longlong param_3,longlong param_4,
                       ulonglong param_5)

{
  int iVar1;
  ulonglong uVar2;
  undefined1 auStack_88 [32];
  longlong *local_68;
  undefined1 *local_60;
  undefined1 *local_58;
  undefined1 **local_50;
  undefined1 *local_48;
  longlong local_40;
  undefined1 local_38 [2];
  undefined1 local_36 [2];
  undefined4 local_34;
  ulonglong local_30;
  
  local_30 = DAT_18001c000 ^ (ulonglong)auStack_88;
  local_34 = *param_2;
  uVar2 = 0;
  if (param_5 != 0) {
    do {
      if (param_3 == param_4) break;
      local_50 = &local_48;
      local_58 = local_36;
      local_60 = local_38;
      local_68 = &local_40;
      iVar1 = (**(code **)(*param_1 + 0x30))(param_1,&local_34,param_3,param_4);
      if (iVar1 != 0) {
        if (iVar1 == 3) {
          return uVar2 + (param_4 - param_3);
        }
        break;
      }
      if (local_48 == local_36) {
        uVar2 = uVar2 + 1;
      }
      param_3 = local_40;
    } while (uVar2 < param_5);
  }
  return uVar2 & 0xffffffff;
}

