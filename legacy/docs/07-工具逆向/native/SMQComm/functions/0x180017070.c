// rea decompile_all
// name: FUN_180017070
// address: 0x180017070
// body: available
// range: 0x180017070-0x180017184 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong * FUN_180017070(undefined8 param_1,ulonglong *param_2,longlong *param_3,byte *param_4)

{
  int iVar1;
  ulonglong *puVar2;
  byte *pbVar3;
  undefined4 uVar4;
  ulonglong uVar5;
  undefined1 auStack_58 [32];
  ulonglong local_38 [4];
  
  local_38[2] = DAT_18005c000 ^ (ulonglong)auStack_58;
  pbVar3 = (byte *)*param_3;
  local_38[1] = 0x80;
  uVar4 = 0;
  if (pbVar3 == param_4) {
    *param_2 = 0;
    *(undefined4 *)(param_2 + 1) = 0;
    return param_2;
  }
  if (*pbVar3 == 0x2d) {
    uVar4 = 1;
  }
  else {
    if (*pbVar3 != 0x3d) goto LAB_1800170da;
    uVar4 = 2;
  }
  *param_3 = (longlong)(pbVar3 + 1);
LAB_1800170da:
  if (((byte *)*param_3 == param_4) || (iVar1 = isdigit((uint)*(byte *)*param_3), iVar1 == 0)) {
    *param_2 = 0;
  }
  else {
    pbVar3 = (byte *)((char *)*param_3 + 1);
    uVar5 = (ulonglong)(*(char *)*param_3 + -0x30);
    *param_3 = (longlong)pbVar3;
    local_38[0] = uVar5;
    if (pbVar3 != param_4) {
      do {
        iVar1 = isdigit((uint)*pbVar3);
        if (iVar1 == 0) break;
        uVar5 = (longlong)(*(char *)*param_3 + -0x30) + uVar5 * 10;
        pbVar3 = (byte *)((char *)*param_3 + 1);
        *param_3 = (longlong)pbVar3;
      } while (pbVar3 != param_4);
      local_38[0] = uVar5;
    }
    puVar2 = local_38 + 1;
    if (uVar5 < 0x81) {
      puVar2 = local_38;
    }
    *param_2 = *puVar2;
  }
  *(undefined4 *)(param_2 + 1) = uVar4;
  return param_2;
}

