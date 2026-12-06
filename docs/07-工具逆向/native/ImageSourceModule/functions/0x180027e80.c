// rea decompile_all
// name: FUN_180027e80
// address: 0x180027e80
// body: available
// range: 0x180027e80-0x1800280a5 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 *
FUN_180027e80(longlong *param_1,undefined8 *param_2,undefined8 param_3,ushort *param_4,
             longlong *param_5)

{
  char cVar1;
  longlong *plVar2;
  ulonglong uVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  ushort *puVar7;
  ushort *puVar8;
  longlong *plVar9;
  longlong *plVar10;
  ulonglong uVar11;
  uint uVar12;
  bool bVar13;
  longlong *local_res8;
  undefined8 in_stack_ffffffffffffffb8;
  undefined8 local_30;
  
  plVar2 = (longlong *)*param_1;
  bVar13 = true;
  plVar10 = plVar2;
  if (*(char *)(plVar2[1] + 0x19) == '\0') {
    uVar6 = *(ulonglong *)(param_4 + 8);
    plVar9 = (longlong *)plVar2[1];
    do {
      plVar10 = plVar9;
      puVar7 = (ushort *)(plVar10 + 4);
      uVar3 = plVar10[6];
      if (7 < (ulonglong)plVar10[7]) {
        puVar7 = *(ushort **)puVar7;
      }
      puVar8 = param_4;
      if (7 < *(ulonglong *)(param_4 + 0xc)) {
        puVar8 = *(ushort **)param_4;
      }
      uVar11 = uVar3;
      if (uVar6 < uVar3) {
        uVar11 = uVar6;
      }
      for (; uVar12 = 0, uVar11 != 0; uVar11 = uVar11 - 1) {
        if (*puVar8 != *puVar7) {
          uVar12 = 1;
          if (*puVar8 < *puVar7) {
            uVar12 = 0xffffffff;
          }
          break;
        }
        puVar8 = puVar8 + 1;
        puVar7 = puVar7 + 1;
      }
      if (uVar12 == 0) {
        if (uVar6 < uVar3) {
          uVar12 = 0xffffffff;
        }
        else {
          uVar12 = (uint)(uVar6 != uVar3);
        }
      }
      bVar13 = (int)uVar12 < 0;
      if (bVar13) {
        plVar9 = (longlong *)*plVar10;
      }
      else {
        plVar9 = (longlong *)plVar10[2];
      }
    } while (*(char *)((longlong)plVar9 + 0x19) == '\0');
  }
  plVar9 = plVar10;
  local_res8 = param_1;
  if (bVar13 != false) {
    if (plVar10 == (longlong *)*plVar2) {
      puVar5 = FUN_180027bb0(param_1,&local_res8,'\x01',plVar10,in_stack_ffffffffffffffb8,param_5);
      *param_2 = *puVar5;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
      plVar9 = (longlong *)*plVar10;
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        cVar1 = *(char *)(plVar9[2] + 0x19);
        plVar2 = (longlong *)plVar9[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)(plVar2[2] + 0x19);
          plVar9 = plVar2;
          plVar2 = (longlong *)plVar2[2];
        }
      }
      else {
        cVar1 = *(char *)(plVar10[1] + 0x19);
        plVar2 = (longlong *)plVar10[1];
        plVar9 = plVar10;
        while ((plVar4 = plVar2, cVar1 == '\0' && (plVar9 == (longlong *)*plVar4))) {
          cVar1 = *(char *)(plVar4[1] + 0x19);
          plVar2 = (longlong *)plVar4[1];
          plVar9 = plVar4;
        }
        if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
          plVar9 = plVar4;
        }
      }
    }
    else {
      plVar9 = (longlong *)plVar10[2];
    }
  }
  uVar6 = FUN_180026ea0((ushort *)(plVar9 + 4),param_4);
  if ((int)uVar6 < 0) {
    puVar5 = FUN_180027bb0(local_res8,&local_30,bVar13,plVar10,in_stack_ffffffffffffffb8,param_5);
    *param_2 = *puVar5;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  else {
    if (7 < (ulonglong)param_5[7]) {
      operator_delete((void *)param_5[4]);
    }
    param_5[7] = 7;
    param_5[6] = 0;
    *(undefined2 *)(param_5 + 4) = 0;
    operator_delete(param_5);
    *param_2 = plVar9;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  return param_2;
}

