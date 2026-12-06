// rea decompile_all
// name: FUN_1800240b0
// address: 0x1800240b0
// body: available
// range: 0x1800240b0-0x180024249 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800240b0(longlong *param_1,uint *param_2,char *param_3)

{
  short *psVar1;
  undefined2 uVar2;
  undefined8 *puVar3;
  short *psVar4;
  char *pcVar5;
  longlong lVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined2 *puVar10;
  ulonglong uVar11;
  undefined1 auStack_58 [32];
  undefined2 *local_38;
  ulonglong local_30;
  
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_58;
  lVar6 = 0;
  uVar11 = (ulonglong)(int)((*param_3 != '\0') + 3);
  puVar3 = (undefined8 *)*param_1;
  if (uVar11 < *param_2) {
    uVar8 = *param_2 - uVar11;
    lVar6 = puVar3[2];
    uVar11 = uVar8 + lVar6 + uVar11;
    if ((ulonglong)puVar3[3] < uVar11) {
      (**(code **)*puVar3)(puVar3,uVar11);
    }
    puVar3[2] = uVar11;
    local_38 = (undefined2 *)(puVar3[1] + lVar6 * 2);
    uVar2 = (undefined2)param_2[1];
    if (param_2[2] == 2) {
      uVar11 = uVar8;
      puVar10 = local_38;
      if (uVar8 != 0) {
        for (; uVar11 != 0; uVar11 = uVar11 - 1) {
          *puVar10 = uVar2;
          puVar10 = puVar10 + 1;
        }
        local_38 = local_38 + uVar8;
      }
      FUN_180024eb0(param_3,&local_38);
    }
    else {
      if (param_2[2] == 3) {
        uVar7 = uVar8 >> 1;
        uVar11 = uVar7;
        puVar10 = local_38;
        if (uVar7 != 0) {
          for (; uVar11 != 0; uVar11 = uVar11 - 1) {
            *puVar10 = uVar2;
            puVar10 = puVar10 + 1;
          }
          local_38 = local_38 + uVar7;
        }
        FUN_180024eb0(param_3,&local_38);
        uVar8 = uVar8 - uVar7;
      }
      else {
        FUN_180024eb0(param_3,&local_38);
      }
      if (uVar8 != 0) {
        for (; uVar8 != 0; uVar8 = uVar8 - 1) {
          *local_38 = uVar2;
          local_38 = local_38 + 1;
        }
      }
    }
  }
  else {
    lVar9 = puVar3[2];
    uVar11 = lVar9 + uVar11;
    if ((ulonglong)puVar3[3] < uVar11) {
      (**(code **)*puVar3)(puVar3,uVar11);
    }
    puVar3[2] = uVar11;
    psVar1 = (short *)(puVar3[1] + lVar9 * 2);
    psVar4 = psVar1;
    if (*param_3 != '\0') {
      psVar4 = psVar1 + 1;
      *psVar1 = (short)*param_3;
    }
    pcVar5 = *(char **)(param_3 + 8);
    lVar9 = (longlong)(pcVar5 + 3) - (longlong)pcVar5;
    if (pcVar5 + 3 < pcVar5) {
      lVar9 = lVar6;
    }
    if (lVar9 != 0) {
      do {
        lVar6 = lVar6 + 1;
        *psVar4 = (short)*pcVar5;
        pcVar5 = pcVar5 + 1;
        psVar4 = psVar4 + 1;
      } while (lVar6 != lVar9);
    }
  }
  return;
}

