// rea decompile_all
// name: FUN_18000a650
// address: 0x18000a650
// body: available
// range: 0x18000a650-0x18000a76e inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000a650(undefined8 param_1,undefined8 *param_2,ulonglong param_3)

{
  ulonglong uVar1;
  uint uVar2;
  undefined2 *puVar3;
  ulonglong uVar4;
  undefined1 auStack_68 [32];
  undefined8 local_48;
  undefined1 local_38;
  undefined1 local_37 [2];
  undefined1 auStack_35 [13];
  ulonglong local_28;
  
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_68;
  local_38 = 0x25;
  puVar3 = (undefined2 *)local_37;
  if ((param_3 >> 0x20 & 8) != 0) {
    local_37[0] = 0x23;
    puVar3 = (undefined2 *)(local_37 + 1);
  }
  if (-1 < (int)param_3) {
    *puVar3 = 0x2a2e;
    puVar3 = puVar3 + 1;
  }
  *(undefined1 *)puVar3 = 0x4c;
  *(char *)((longlong)puVar3 + 1) = (char)(param_3 >> 0x28);
  *(undefined1 *)(puVar3 + 1) = 0;
LAB_18000a6c0:
  do {
    if ((int)param_3 < 0) {
      uVar2 = FUN_180002380(param_2[1],param_2[3],&local_38,param_1);
    }
    else {
      local_48 = param_1;
      uVar2 = FUN_180002380(param_2[1],param_2[3],&local_38,param_3 & 0xffffffff);
    }
    if (-1 < (int)uVar2) goto code_r0x00018000a6fa;
  } while (param_2[3] + 1 <= (ulonglong)param_2[3]);
  goto LAB_18000a70d;
code_r0x00018000a6fa:
  uVar1 = param_2[3];
  if (uVar2 < uVar1) {
    uVar4 = (ulonglong)uVar2;
    if (uVar1 < uVar4) {
      (**(code **)*param_2)(param_2,uVar4);
    }
    param_2[2] = uVar4;
    return;
  }
  if (uVar1 < uVar2 + 1) {
LAB_18000a70d:
    (**(code **)*param_2)(param_2);
  }
  goto LAB_18000a6c0;
}

