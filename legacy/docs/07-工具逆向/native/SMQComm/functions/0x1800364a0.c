// rea decompile_all
// name: FUN_1800364a0
// address: 0x1800364a0
// body: available
// range: 0x1800364a0-0x18003668f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_1800364a0(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 *param_4,
             undefined8 param_5)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  uint uVar7;
  int iVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  ulonglong _Size;
  bool bVar12;
  longlong *local_58;
  undefined8 *local_50;
  undefined8 local_48;
  undefined8 local_40;
  undefined8 local_38;
  
  local_38 = 0xfffffffffffffffe;
  local_40 = param_5;
  local_48 = param_5;
  puVar9 = (undefined8 *)*param_1;
  bVar12 = true;
  local_58 = param_1;
  local_50 = puVar9;
  if (*(char *)((longlong)puVar9[1] + 0x19) == '\0') {
    uVar2 = param_4[2];
    uVar3 = param_4[3];
    puVar11 = (undefined8 *)puVar9[1];
    do {
      puVar9 = puVar11;
      puVar11 = puVar9 + 4;
      uVar4 = puVar9[6];
      if (0xf < (ulonglong)puVar9[7]) {
        puVar11 = (undefined8 *)*puVar11;
      }
      puVar10 = param_4;
      if (0xf < uVar3) {
        puVar10 = (undefined8 *)*param_4;
      }
      _Size = uVar4;
      if (uVar2 < uVar4) {
        _Size = uVar2;
      }
      if (_Size == 0) {
        uVar7 = 0;
      }
      else {
        uVar7 = memcmp(puVar10,puVar11,_Size);
      }
      if (uVar7 == 0) {
        if (uVar2 < uVar4) {
          uVar7 = 0xffffffff;
        }
        else {
          uVar7 = (uint)(uVar2 != uVar4);
        }
      }
      bVar12 = (int)uVar7 < 0;
      if (bVar12) {
        puVar11 = (undefined8 *)*puVar9;
      }
      else {
        puVar11 = (undefined8 *)puVar9[2];
      }
    } while (*(char *)((longlong)puVar11 + 0x19) == '\0');
  }
  plVar6 = local_58;
  puVar11 = puVar9;
  if (bVar12 != false) {
    if (puVar9 == (undefined8 *)*local_50) {
      puVar9 = (undefined8 *)FUN_180036820(local_58,&local_58,1,puVar9);
      *param_2 = *puVar9;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
      puVar11 = (undefined8 *)*puVar9;
      if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar11[2] + 0x19);
        puVar10 = (undefined8 *)puVar11[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar10[2] + 0x19);
          puVar11 = puVar10;
          puVar10 = (undefined8 *)puVar10[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar9[1] + 0x19);
        puVar10 = (undefined8 *)puVar9[1];
        puVar11 = puVar9;
        while ((puVar5 = puVar10, cVar1 == '\0' && (puVar11 == (undefined8 *)*puVar5))) {
          cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar10 = (undefined8 *)puVar5[1];
          puVar11 = puVar5;
        }
        if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
          puVar11 = puVar5;
        }
      }
    }
    else {
      puVar11 = (undefined8 *)puVar9[2];
    }
  }
  iVar8 = FUN_18000f980(puVar11 + 4,param_4);
  if (iVar8 < 0) {
    puVar9 = (undefined8 *)FUN_180036820(plVar6,&local_58,bVar12,puVar9);
    *param_2 = *puVar9;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    FUN_180036770();
    *param_2 = puVar11;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

