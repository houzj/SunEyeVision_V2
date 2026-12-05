// rea decompile_all
// name: FUN_1800255d0
// address: 0x1800255d0
// body: available
// range: 0x1800255d0-0x180025785 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800255d0(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  short sVar1;
  undefined8 *puVar2;
  short *psVar3;
  char *pcVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong lVar8;
  longlong lVar9;
  undefined1 auStack_58 [32];
  short *local_38;
  ulonglong local_30;
  
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_58;
  puVar2 = (undefined8 *)*param_1;
  uVar5 = *param_3;
  lVar9 = puVar2[2];
  if (uVar5 < *param_2) {
    uVar7 = *param_2 - uVar5;
    uVar5 = uVar7 + lVar9 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    local_38 = (short *)(puVar2[1] + lVar9 * 2);
    sVar1 = (short)param_2[1];
    if (param_2[2] == 2) {
      uVar5 = uVar7;
      psVar3 = local_38;
      if (uVar7 != 0) {
        for (; uVar5 != 0; uVar5 = uVar5 - 1) {
          *psVar3 = sVar1;
          psVar3 = psVar3 + 1;
        }
        local_38 = local_38 + uVar7;
      }
      FUN_180025ad0(param_3,&local_38);
    }
    else {
      if (param_2[2] == 3) {
        uVar6 = uVar7 >> 1;
        uVar5 = uVar6;
        psVar3 = local_38;
        if (uVar6 != 0) {
          for (; uVar5 != 0; uVar5 = uVar5 - 1) {
            *psVar3 = sVar1;
            psVar3 = psVar3 + 1;
          }
          local_38 = local_38 + uVar6;
        }
        FUN_180025ad0(param_3,&local_38);
        uVar7 = uVar7 - uVar6;
      }
      else {
        FUN_180025ad0(param_3,&local_38);
      }
      if (uVar7 != 0) {
        for (; uVar7 != 0; uVar7 = uVar7 - 1) {
          *local_38 = sVar1;
          local_38 = local_38 + 1;
        }
      }
    }
  }
  else {
    uVar5 = lVar9 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    local_38 = (short *)(puVar2[1] + lVar9 * 2);
    if (param_3[2] != 0) {
      pcVar4 = (char *)param_3[1];
      lVar8 = 0;
      lVar9 = (longlong)(param_3[2] + param_3[1]) - (longlong)pcVar4;
      if ((char *)(param_3[2] + param_3[1]) < pcVar4) {
        lVar9 = lVar8;
      }
      psVar3 = local_38;
      if (lVar9 != 0) {
        do {
          lVar8 = lVar8 + 1;
          local_38 = psVar3 + 1;
          *psVar3 = (short)*pcVar4;
          pcVar4 = pcVar4 + 1;
          psVar3 = local_38;
        } while (lVar8 != lVar9);
      }
    }
    for (uVar5 = param_3[4]; uVar5 != 0; uVar5 = uVar5 - 1) {
      *local_38 = (short)param_3[3];
      local_38 = local_38 + 1;
    }
    FUN_1800263e0(param_3 + 5,&local_38);
  }
  return;
}

