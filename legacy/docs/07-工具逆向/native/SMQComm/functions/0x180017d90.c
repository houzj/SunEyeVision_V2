// rea decompile_all
// name: FUN_180017d90
// address: 0x180017d90
// body: available
// range: 0x180017d90-0x180017e9f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_180017d90(longlong param_1,longlong *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined1 *puVar2;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined1 *local_70;
  undefined8 local_68;
  undefined1 local_60 [24];
  undefined8 local_48;
  undefined8 local_40;
  longlong *local_38;
  undefined8 *local_30;
  ulonglong local_28;
  
  local_40 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_98;
  local_78 = 0;
  *param_2 = 0;
  param_2[1] = 0;
  local_68 = *(undefined8 *)(param_1 + 0x30);
  local_70 = *(undefined1 **)(param_1 + 0x28);
  local_38 = param_2;
  local_30 = param_3;
  FUN_18001e4a0(param_2,param_3,&local_70,&local_68);
  local_78 = 1;
  LOCK();
  *(undefined4 *)(*param_2 + 0x40) = *(undefined4 *)(param_1 + 0x40);
  UNLOCK();
  LOCK();
  *(undefined4 *)(*param_2 + 0x44) = *(undefined4 *)(param_1 + 0x44);
  UNLOCK();
  local_70 = local_60;
  local_48 = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x60);
  if (puVar1 == (undefined8 *)0x0) {
    local_48 = 0;
  }
  else {
    if (puVar1 == (undefined8 *)(param_1 + 0x48)) {
      puVar2 = local_60;
    }
    else {
      puVar2 = (undefined1 *)0x0;
    }
    local_48 = (**(code **)*puVar1)(puVar1,puVar2);
  }
  FUN_180017ce0(*param_2,local_60);
  if (0xf < (ulonglong)param_3[3]) {
    operator_delete((void *)*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  return param_2;
}

