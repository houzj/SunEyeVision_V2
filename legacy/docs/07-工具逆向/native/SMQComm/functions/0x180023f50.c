// rea decompile_all
// name: FUN_180023f50
// address: 0x180023f50
// body: available
// range: 0x180023f50-0x1800240ae inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180023f50(longlong *param_1,uint *param_2,undefined8 *param_3)

{
  undefined2 uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined2 *puVar7;
  undefined1 auStack_58 [32];
  undefined2 *local_38;
  ulonglong local_30;
  
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_58;
  puVar2 = (undefined8 *)*param_1;
  uVar5 = param_3[1];
  if (uVar5 < *param_2) {
    uVar4 = *param_2 - uVar5;
    lVar3 = puVar2[2];
    uVar5 = uVar4 + lVar3 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    local_38 = (undefined2 *)(puVar2[1] + lVar3 * 2);
    uVar1 = (undefined2)param_2[1];
    if (param_2[2] == 2) {
      uVar5 = uVar4;
      puVar7 = local_38;
      if (uVar4 != 0) {
        for (; uVar5 != 0; uVar5 = uVar5 - 1) {
          *puVar7 = uVar1;
          puVar7 = puVar7 + 1;
        }
        puVar7 = local_38 + uVar4;
      }
      memmove(puVar7,(void *)*param_3,(param_3[1] * 2 >> 1) * 2);
    }
    else {
      if (param_2[2] == 3) {
        uVar6 = uVar4 >> 1;
        uVar5 = uVar6;
        puVar7 = local_38;
        if (uVar6 != 0) {
          for (; uVar5 != 0; uVar5 = uVar5 - 1) {
            *puVar7 = uVar1;
            puVar7 = puVar7 + 1;
          }
          local_38 = local_38 + uVar6;
        }
        FUN_180024a80(param_3,&local_38);
        uVar4 = uVar4 - uVar6;
      }
      else {
        FUN_180024a80(param_3,&local_38);
      }
      if (uVar4 != 0) {
        for (; uVar4 != 0; uVar4 = uVar4 - 1) {
          *local_38 = uVar1;
          local_38 = local_38 + 1;
        }
      }
    }
  }
  else {
    lVar3 = puVar2[2];
    uVar5 = lVar3 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    memmove((void *)(puVar2[1] + lVar3 * 2),(void *)*param_3,(param_3[1] * 2 >> 1) * 2);
  }
  return;
}

