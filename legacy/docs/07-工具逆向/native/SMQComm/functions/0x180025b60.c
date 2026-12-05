// rea decompile_all
// name: FUN_180025b60
// address: 0x180025b60
// body: available
// range: 0x180025b60-0x180025d14 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180025b60(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  undefined2 uVar1;
  undefined8 *puVar2;
  short *psVar3;
  short *psVar4;
  char *pcVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined2 *puVar10;
  longlong lVar11;
  undefined1 auStack_58 [32];
  undefined2 *local_38;
  ulonglong local_30;
  
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_58;
  puVar2 = (undefined8 *)*param_1;
  uVar6 = *param_3;
  lVar11 = puVar2[2];
  if (uVar6 < *param_2) {
    uVar8 = *param_2 - uVar6;
    uVar6 = uVar8 + lVar11 + uVar6;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    local_38 = (undefined2 *)(puVar2[1] + lVar11 * 2);
    uVar1 = (undefined2)param_2[1];
    if (param_2[2] == 2) {
      uVar6 = uVar8;
      puVar10 = local_38;
      if (uVar8 != 0) {
        for (; uVar6 != 0; uVar6 = uVar6 - 1) {
          *puVar10 = uVar1;
          puVar10 = puVar10 + 1;
        }
        local_38 = local_38 + uVar8;
      }
      FUN_1800264b0(param_3,&local_38);
    }
    else {
      if (param_2[2] == 3) {
        uVar7 = uVar8 >> 1;
        uVar6 = uVar7;
        puVar10 = local_38;
        if (uVar7 != 0) {
          for (; uVar6 != 0; uVar6 = uVar6 - 1) {
            *puVar10 = uVar1;
            puVar10 = puVar10 + 1;
          }
          local_38 = local_38 + uVar7;
        }
        FUN_1800264b0(param_3,&local_38);
        uVar8 = uVar8 - uVar7;
      }
      else {
        FUN_1800264b0(param_3,&local_38);
      }
      if (uVar8 != 0) {
        for (; uVar8 != 0; uVar8 = uVar8 - 1) {
          *local_38 = uVar1;
          local_38 = local_38 + 1;
        }
      }
    }
  }
  else {
    uVar6 = lVar11 + uVar6;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    psVar4 = (short *)(puVar2[1] + lVar11 * 2);
    if (param_3[2] != 0) {
      pcVar5 = (char *)param_3[1];
      lVar9 = 0;
      lVar11 = (longlong)(param_3[2] + param_3[1]) - (longlong)pcVar5;
      if ((char *)(param_3[2] + param_3[1]) < pcVar5) {
        lVar11 = lVar9;
      }
      psVar3 = psVar4;
      if (lVar11 != 0) {
        do {
          lVar9 = lVar9 + 1;
          psVar4 = psVar3 + 1;
          *psVar3 = (short)*pcVar5;
          pcVar5 = pcVar5 + 1;
          psVar3 = psVar4;
        } while (lVar9 != lVar11);
      }
    }
    for (uVar6 = param_3[4]; uVar6 != 0; uVar6 = uVar6 - 1) {
      *psVar4 = (short)param_3[3];
      psVar4 = psVar4 + 1;
    }
    FUN_180024c80(psVar4,(int)param_3[5],*(undefined4 *)((longlong)param_3 + 0x2c),0);
  }
  return;
}

