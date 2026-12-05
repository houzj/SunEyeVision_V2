// rea decompile_all
// name: FUN_180023d90
// address: 0x180023d90
// body: available
// range: 0x180023d90-0x180023f43 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180023d90(longlong *param_1,uint *param_2,longlong *param_3)

{
  short *psVar1;
  undefined2 uVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  char *pcVar5;
  short *psVar6;
  longlong lVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  char *pcVar10;
  undefined2 *puVar11;
  longlong lVar12;
  undefined1 auStack_58 [32];
  undefined2 *local_38;
  ulonglong local_30;
  
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_58;
  lVar7 = 0;
  uVar4 = *(longlong *)(param_3[2] + 0x10) + (ulonglong)((char)param_3[1] != '\0');
  puVar3 = (undefined8 *)*param_1;
  lVar12 = puVar3[2];
  if (uVar4 < *param_2) {
    uVar9 = *param_2 - uVar4;
    uVar4 = uVar9 + lVar12 + uVar4;
    if ((ulonglong)puVar3[3] < uVar4) {
      (**(code **)*puVar3)(puVar3,uVar4);
    }
    puVar3[2] = uVar4;
    local_38 = (undefined2 *)(puVar3[1] + lVar12 * 2);
    uVar2 = (undefined2)param_2[1];
    if (param_2[2] == 2) {
      uVar4 = uVar9;
      puVar11 = local_38;
      if (uVar9 != 0) {
        for (; uVar4 != 0; uVar4 = uVar4 - 1) {
          *puVar11 = uVar2;
          puVar11 = puVar11 + 1;
        }
        local_38 = local_38 + uVar9;
      }
      FUN_180024a10(param_3,&local_38);
    }
    else {
      if (param_2[2] == 3) {
        uVar8 = uVar9 >> 1;
        uVar4 = uVar8;
        puVar11 = local_38;
        if (uVar8 != 0) {
          for (; uVar4 != 0; uVar4 = uVar4 - 1) {
            *puVar11 = uVar2;
            puVar11 = puVar11 + 1;
          }
          local_38 = local_38 + uVar8;
        }
        FUN_180024a10(param_3,&local_38);
        uVar9 = uVar9 - uVar8;
      }
      else {
        FUN_180024a10(param_3,&local_38);
      }
      if (uVar9 != 0) {
        for (; uVar9 != 0; uVar9 = uVar9 - 1) {
          *local_38 = uVar2;
          local_38 = local_38 + 1;
        }
      }
    }
  }
  else {
    uVar4 = lVar12 + uVar4;
    if ((ulonglong)puVar3[3] < uVar4) {
      (**(code **)*puVar3)(puVar3,uVar4);
    }
    puVar3[2] = uVar4;
    psVar1 = (short *)(puVar3[1] + lVar12 * 2);
    psVar6 = psVar1;
    if ((char)param_3[1] != '\0') {
      psVar6 = psVar1 + 1;
      *psVar1 = (short)(char)param_3[1];
      *param_3 = *param_3 + -1;
    }
    lVar12 = param_3[2];
    pcVar10 = *(char **)(lVar12 + 8);
    pcVar5 = (char *)(*(longlong *)(lVar12 + 0x10) + *(longlong *)(lVar12 + 8));
    lVar12 = (longlong)pcVar5 - (longlong)pcVar10;
    if (pcVar5 < pcVar10) {
      lVar12 = lVar7;
    }
    if (lVar12 != 0) {
      do {
        lVar7 = lVar7 + 1;
        *psVar6 = (short)*pcVar10;
        pcVar10 = pcVar10 + 1;
        psVar6 = psVar6 + 1;
      } while (lVar7 != lVar12);
    }
  }
  return;
}

