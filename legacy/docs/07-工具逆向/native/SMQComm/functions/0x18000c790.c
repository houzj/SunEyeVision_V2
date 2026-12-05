// rea decompile_all
// name: FUN_18000c790
// address: 0x18000c790
// body: available
// range: 0x18000c790-0x18000c940 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000c790(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  void *_Src;
  uint uVar4;
  uint uVar5;
  char *pcVar6;
  size_t sVar7;
  void *pvVar8;
  ulonglong uVar9;
  undefined1 auStack_68 [32];
  void *local_48;
  ulonglong local_40;
  
  local_40 = DAT_18005c000 ^ (ulonglong)auStack_68;
  puVar2 = (undefined8 *)*param_1;
  uVar9 = *param_3;
  if (uVar9 < *param_2) {
    sVar7 = *param_2 - uVar9;
    lVar3 = puVar2[2];
    uVar9 = sVar7 + lVar3 + uVar9;
    if ((ulonglong)puVar2[3] < uVar9) {
      (**(code **)*puVar2)(puVar2,uVar9);
    }
    puVar2[2] = uVar9;
    cVar1 = (char)param_2[1];
    pvVar8 = (void *)(puVar2[1] + lVar3);
    local_48 = pvVar8;
    if (param_2[2] == 2) {
      memset(pvVar8,(int)cVar1,sVar7);
      local_48 = (void *)((longlong)pvVar8 + sVar7);
      FUN_18000cd90(param_3,&local_48);
    }
    else {
      if (param_2[2] == 3) {
        uVar9 = sVar7 >> 1;
        memset(pvVar8,(int)cVar1,uVar9);
        local_48 = (void *)((longlong)pvVar8 + uVar9);
        FUN_18000cd90(param_3,&local_48);
        sVar7 = sVar7 - uVar9;
      }
      else {
        FUN_18000cd90(param_3,&local_48);
      }
      memset(local_48,(int)cVar1,sVar7);
    }
  }
  else {
    lVar3 = puVar2[2];
    uVar9 = lVar3 + uVar9;
    if ((ulonglong)puVar2[3] < uVar9) {
      (**(code **)*puVar2)(puVar2,uVar9);
    }
    puVar2[2] = uVar9;
    pvVar8 = (void *)(puVar2[1] + lVar3);
    if (param_3[2] != 0) {
      _Src = (void *)param_3[1];
      sVar7 = (param_3[2] - (longlong)_Src) + (longlong)_Src;
      memmove(pvVar8,_Src,sVar7);
      pvVar8 = (void *)((longlong)pvVar8 + sVar7);
    }
    sVar7 = param_3[4];
    memset(pvVar8,(int)(char)param_3[3],sVar7);
    pcVar6 = (char *)((longlong)*(int *)((longlong)param_3 + 0x2c) + sVar7 + (longlong)pvVar8);
    uVar5 = (uint)param_3[5];
    do {
      pcVar6 = pcVar6 + -1;
      *pcVar6 = ((byte)uVar5 & 7) + 0x30;
      uVar4 = uVar5 >> 3;
      uVar5 = uVar5 >> 3;
    } while (uVar4 != 0);
  }
  return;
}

