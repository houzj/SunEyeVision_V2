// rea decompile_all
// name: FUN_180010180
// address: 0x180010180
// body: available
// range: 0x180010180-0x180010386 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_180010180(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 *param_4,
             void *param_5)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  uint uVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  ulonglong _Size;
  bool bVar11;
  longlong *local_48;
  void *local_40;
  undefined8 *local_38;
  undefined8 local_30;
  
  local_30 = 0xfffffffffffffffe;
  local_40 = param_5;
  puVar8 = (undefined8 *)*param_1;
  bVar11 = true;
  local_48 = param_1;
  local_38 = puVar8;
  if (*(char *)((longlong)puVar8[1] + 0x19) == '\0') {
    uVar2 = param_4[2];
    puVar10 = (undefined8 *)puVar8[1];
    do {
      puVar8 = puVar10;
      puVar10 = puVar8 + 4;
      uVar3 = puVar8[6];
      if (0xf < (ulonglong)puVar8[7]) {
        puVar10 = (undefined8 *)*puVar10;
      }
      puVar9 = param_4;
      if (0xf < (ulonglong)param_4[3]) {
        puVar9 = (undefined8 *)*param_4;
      }
      _Size = uVar3;
      if (uVar2 < uVar3) {
        _Size = uVar2;
      }
      if (_Size == 0) {
        uVar6 = 0;
      }
      else {
        uVar6 = memcmp(puVar9,puVar10,_Size);
      }
      if (uVar6 == 0) {
        if (uVar2 < uVar3) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar2 != uVar3);
        }
      }
      bVar11 = (int)uVar6 < 0;
      if (bVar11) {
        puVar10 = (undefined8 *)*puVar8;
      }
      else {
        puVar10 = (undefined8 *)puVar8[2];
      }
    } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
  }
  plVar5 = local_48;
  puVar10 = puVar8;
  if (bVar11 != false) {
    if (puVar8 == (undefined8 *)*local_38) {
      puVar8 = (undefined8 *)FUN_180010420(local_48,&local_48,1,puVar8);
      *param_2 = *puVar8;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
      puVar10 = (undefined8 *)*puVar8;
      if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar10[2] + 0x19);
        puVar9 = (undefined8 *)puVar10[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar9[2] + 0x19);
          puVar10 = puVar9;
          puVar9 = (undefined8 *)puVar9[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar8[1] + 0x19);
        puVar9 = (undefined8 *)puVar8[1];
        puVar10 = puVar8;
        while ((puVar4 = puVar9, cVar1 == '\0' && (puVar10 == (undefined8 *)*puVar4))) {
          cVar1 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar9 = (undefined8 *)puVar4[1];
          puVar10 = puVar4;
        }
        if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
          puVar10 = puVar4;
        }
      }
    }
    else {
      puVar10 = (undefined8 *)puVar8[2];
    }
  }
  iVar7 = FUN_18000f980(puVar10 + 4,param_4);
  if (iVar7 < 0) {
    puVar8 = (undefined8 *)FUN_180010420(plVar5,&local_48,bVar11,puVar8);
    *param_2 = *puVar8;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    if (0xf < *(ulonglong *)((longlong)param_5 + 0x38)) {
      operator_delete(*(void **)((longlong)param_5 + 0x20));
    }
    *(undefined8 *)((longlong)param_5 + 0x38) = 0xf;
    *(undefined8 *)((longlong)param_5 + 0x30) = 0;
    *(undefined1 *)((longlong)param_5 + 0x20) = 0;
    operator_delete(param_5);
    *param_2 = puVar10;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

