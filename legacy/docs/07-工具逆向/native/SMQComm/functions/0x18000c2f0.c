// rea decompile_all
// name: FUN_18000c2f0
// address: 0x18000c2f0
// body: available
// range: 0x18000c2f0-0x18000c487 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18000c2f0(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  void *_Src;
  size_t sVar4;
  void *pvVar5;
  ulonglong uVar6;
  undefined1 auStack_68 [32];
  void *local_48;
  ulonglong local_40;
  
  local_40 = DAT_18005c000 ^ (ulonglong)auStack_68;
  puVar2 = (undefined8 *)*param_1;
  uVar6 = *param_3;
  if (uVar6 < *param_2) {
    sVar4 = *param_2 - uVar6;
    lVar3 = puVar2[2];
    uVar6 = sVar4 + lVar3 + uVar6;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    cVar1 = (char)param_2[1];
    pvVar5 = (void *)(puVar2[1] + lVar3);
    local_48 = pvVar5;
    if (param_2[2] == 2) {
      memset(pvVar5,(int)cVar1,sVar4);
      local_48 = (void *)((longlong)pvVar5 + sVar4);
      FUN_18000cbb0(param_3,&local_48);
    }
    else {
      if (param_2[2] == 3) {
        uVar6 = sVar4 >> 1;
        memset(pvVar5,(int)cVar1,uVar6);
        local_48 = (void *)((longlong)pvVar5 + uVar6);
        FUN_18000cbb0(param_3,&local_48);
        sVar4 = sVar4 - uVar6;
      }
      else {
        FUN_18000cbb0(param_3,&local_48);
      }
      memset(local_48,(int)cVar1,sVar4);
    }
  }
  else {
    lVar3 = puVar2[2];
    uVar6 = lVar3 + uVar6;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    pvVar5 = (void *)(puVar2[1] + lVar3);
    if (param_3[2] != 0) {
      _Src = (void *)param_3[1];
      sVar4 = (param_3[2] - (longlong)_Src) + (longlong)_Src;
      memmove(pvVar5,_Src,sVar4);
      pvVar5 = (void *)((longlong)pvVar5 + sVar4);
    }
    sVar4 = param_3[4];
    memset(pvVar5,(int)(char)param_3[3],sVar4);
    FUN_180007050(sVar4 + (longlong)pvVar5,(int)param_3[5],*(undefined4 *)((longlong)param_3 + 0x2c)
                  ,0);
  }
  return;
}

