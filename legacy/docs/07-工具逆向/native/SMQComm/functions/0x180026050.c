// rea decompile_all
// name: FUN_180026050
// address: 0x180026050
// body: available
// range: 0x180026050-0x180026219 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180026050(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  undefined2 uVar1;
  undefined8 *puVar2;
  uint uVar3;
  short *psVar4;
  short *psVar5;
  uint uVar6;
  char *pcVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  longlong lVar11;
  undefined2 *puVar12;
  longlong lVar13;
  undefined1 auStack_58 [32];
  undefined2 *local_38;
  ulonglong local_30;
  
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_58;
  puVar2 = (undefined8 *)*param_1;
  uVar8 = *param_3;
  lVar13 = puVar2[2];
  if (uVar8 < *param_2) {
    uVar10 = *param_2 - uVar8;
    uVar8 = uVar10 + lVar13 + uVar8;
    if ((ulonglong)puVar2[3] < uVar8) {
      (**(code **)*puVar2)(puVar2,uVar8);
    }
    puVar2[2] = uVar8;
    local_38 = (undefined2 *)(puVar2[1] + lVar13 * 2);
    uVar1 = (undefined2)param_2[1];
    if (param_2[2] == 2) {
      uVar8 = uVar10;
      puVar12 = local_38;
      if (uVar10 != 0) {
        for (; uVar8 != 0; uVar8 = uVar8 - 1) {
          *puVar12 = uVar1;
          puVar12 = puVar12 + 1;
        }
        local_38 = local_38 + uVar10;
      }
      FUN_1800266e0(param_3,&local_38);
    }
    else {
      if (param_2[2] == 3) {
        uVar9 = uVar10 >> 1;
        uVar8 = uVar9;
        puVar12 = local_38;
        if (uVar9 != 0) {
          for (; uVar8 != 0; uVar8 = uVar8 - 1) {
            *puVar12 = uVar1;
            puVar12 = puVar12 + 1;
          }
          local_38 = local_38 + uVar9;
        }
        FUN_1800266e0(param_3,&local_38);
        uVar10 = uVar10 - uVar9;
      }
      else {
        FUN_1800266e0(param_3,&local_38);
      }
      if (uVar10 != 0) {
        for (; uVar10 != 0; uVar10 = uVar10 - 1) {
          *local_38 = uVar1;
          local_38 = local_38 + 1;
        }
      }
    }
  }
  else {
    uVar8 = lVar13 + uVar8;
    if ((ulonglong)puVar2[3] < uVar8) {
      (**(code **)*puVar2)(puVar2,uVar8);
    }
    puVar2[2] = uVar8;
    psVar5 = (short *)(puVar2[1] + lVar13 * 2);
    if (param_3[2] != 0) {
      pcVar7 = (char *)param_3[1];
      lVar11 = 0;
      lVar13 = (longlong)(param_3[2] + param_3[1]) - (longlong)pcVar7;
      if ((char *)(param_3[2] + param_3[1]) < pcVar7) {
        lVar13 = lVar11;
      }
      psVar4 = psVar5;
      if (lVar13 != 0) {
        do {
          lVar11 = lVar11 + 1;
          psVar5 = psVar4 + 1;
          *psVar4 = (short)*pcVar7;
          pcVar7 = pcVar7 + 1;
          psVar4 = psVar5;
        } while (lVar11 != lVar13);
      }
    }
    for (uVar8 = param_3[4]; uVar8 != 0; uVar8 = uVar8 - 1) {
      *psVar5 = (short)param_3[3];
      psVar5 = psVar5 + 1;
    }
    psVar5 = psVar5 + *(int *)((longlong)param_3 + 0x2c);
    uVar6 = (uint)param_3[5];
    do {
      psVar5 = psVar5 + -1;
      *psVar5 = (short)(char)(((byte)uVar6 & 7) + 0x30);
      uVar3 = uVar6 >> 3;
      uVar6 = uVar6 >> 3;
    } while (uVar3 != 0);
  }
  return;
}

