// rea decompile_all
// name: FUN_180025bd0
// address: 0x180025bd0
// body: available
// range: 0x180025bd0-0x180025d54 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180025bd0(longlong param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined1 auStack_58 [32];
  undefined4 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  longlong local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_10 = DAT_18003c000 ^ (ulonglong)auStack_58;
  local_38 = 0;
  if (((*(uint *)(param_1 + 0x70) & 2) == 0) &&
     (uVar1 = **(ulonglong **)(param_1 + 0x40), uVar1 != 0)) {
    local_18 = 0xf;
    uVar2 = *(ulonglong *)(param_1 + 0x68);
    if (*(ulonglong *)(param_1 + 0x68) < uVar1) {
      uVar2 = uVar1;
    }
    local_20 = 0;
    local_30 = 0;
    FUN_180001aa0((ulonglong *)&local_30,(void *)**(undefined8 **)(param_1 + 0x20),
                  uVar2 - (longlong)**(undefined8 **)(param_1 + 0x20));
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    if (local_18 < 0x10) {
      if (local_20 + 1U != 0) {
        memmove(param_2,&local_30,local_20 + 1U);
        param_2[2] = local_20;
        param_2[3] = local_18;
        return param_2;
      }
    }
    else {
      *param_2 = CONCAT71(uStack_2f,local_30);
    }
    param_2[3] = local_18;
    param_2[2] = local_20;
  }
  else {
    if (((*(uint *)(param_1 + 0x70) & 4) == 0) && (**(longlong **)(param_1 + 0x38) != 0)) {
      local_18 = 0xf;
      local_20 = 0;
      local_30 = 0;
      FUN_180001aa0((ulonglong *)&local_30,(void *)**(undefined8 **)(param_1 + 0x18),
                    ((longlong)**(int **)(param_1 + 0x50) + **(longlong **)(param_1 + 0x38)) -
                    (longlong)**(undefined8 **)(param_1 + 0x18));
    }
    else {
      local_18 = 0xf;
      local_20 = 0;
      local_30 = 0;
    }
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    if (local_18 < 0x10) {
      if (local_20 + 1U != 0) {
        memmove(param_2,&local_30,local_20 + 1U);
      }
    }
    else {
      *param_2 = CONCAT71(uStack_2f,local_30);
    }
    param_2[3] = local_18;
    param_2[2] = local_20;
  }
  return param_2;
}

