// rea decompile_all
// name: FUN_1800272f0
// address: 0x1800272f0
// body: available
// range: 0x1800272f0-0x18002772f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_1800272f0(longlong *param_1,undefined8 *param_2,longlong *param_3)

{
  int *piVar1;
  char cVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *plVar9;
  longlong *local_res18;
  
  local_res18 = param_3;
  if (*(char *)((longlong)param_3 + 0x19) == '\0') {
    local_res18 = (longlong *)param_3[2];
    if (*(char *)((longlong)local_res18 + 0x19) == '\0') {
      cVar2 = *(char *)(*local_res18 + 0x19);
      plVar8 = (longlong *)*local_res18;
      while (cVar2 == '\0') {
        cVar2 = *(char *)(*plVar8 + 0x19);
        local_res18 = plVar8;
        plVar8 = (longlong *)*plVar8;
      }
    }
    else {
      cVar2 = *(char *)(param_3[1] + 0x19);
      plVar9 = (longlong *)param_3[1];
      plVar8 = param_3;
      while ((local_res18 = plVar9, cVar2 == '\0' && (plVar8 == (longlong *)local_res18[2]))) {
        cVar2 = *(char *)(local_res18[1] + 0x19);
        plVar9 = (longlong *)local_res18[1];
        plVar8 = local_res18;
      }
    }
  }
  plVar8 = (longlong *)*param_3;
  if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
    plVar9 = plVar8;
    if ((*(char *)(param_3[2] + 0x19) != '\0') ||
       (plVar9 = (longlong *)local_res18[2], local_res18 == param_3)) goto LAB_1800273a1;
    plVar8[1] = (longlong)local_res18;
    *local_res18 = *param_3;
    plVar8 = local_res18;
    if (local_res18 != (longlong *)param_3[2]) {
      plVar8 = (longlong *)local_res18[1];
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        plVar9[1] = (longlong)plVar8;
      }
      *plVar8 = (longlong)plVar9;
      local_res18[2] = param_3[2];
      *(longlong **)(param_3[2] + 8) = local_res18;
    }
    if (*(longlong **)(*param_1 + 8) == param_3) {
      *(longlong **)(*param_1 + 8) = local_res18;
    }
    else {
      puVar5 = (undefined8 *)param_3[1];
      if ((longlong *)*puVar5 == param_3) {
        *puVar5 = local_res18;
      }
      else {
        puVar5[2] = local_res18;
      }
    }
    local_res18[1] = param_3[1];
    lVar4 = local_res18[3];
    *(char *)(local_res18 + 3) = (char)param_3[3];
    *(char *)(param_3 + 3) = (char)lVar4;
  }
  else {
    plVar9 = (longlong *)param_3[2];
LAB_1800273a1:
    plVar8 = (longlong *)param_3[1];
    if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
      plVar9[1] = (longlong)plVar8;
    }
    if (*(longlong **)(*param_1 + 8) == param_3) {
      *(longlong **)(*param_1 + 8) = plVar9;
    }
    else if ((longlong *)*plVar8 == param_3) {
      *plVar8 = (longlong)plVar9;
    }
    else {
      plVar8[2] = (longlong)plVar9;
    }
    if (*(longlong **)*param_1 == param_3) {
      plVar7 = plVar8;
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        cVar2 = *(char *)(*plVar9 + 0x19);
        plVar3 = (longlong *)*plVar9;
        plVar7 = plVar9;
        while (plVar6 = plVar3, cVar2 == '\0') {
          plVar3 = (longlong *)*plVar6;
          cVar2 = *(char *)((longlong)plVar3 + 0x19);
          plVar7 = plVar6;
        }
      }
      *(longlong **)*param_1 = plVar7;
    }
    if (*(longlong **)(*param_1 + 0x10) == param_3) {
      plVar7 = plVar8;
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        cVar2 = *(char *)(plVar9[2] + 0x19);
        plVar3 = (longlong *)plVar9[2];
        plVar7 = plVar9;
        while (plVar6 = plVar3, cVar2 == '\0') {
          plVar3 = (longlong *)plVar6[2];
          cVar2 = *(char *)((longlong)plVar3 + 0x19);
          plVar7 = plVar6;
        }
      }
      *(longlong **)(*param_1 + 0x10) = plVar7;
    }
  }
  if ((char)param_3[3] != '\x01') {
LAB_1800276b5:
    puVar5 = (undefined8 *)param_3[5];
    if (puVar5 != (undefined8 *)0x0) {
      LOCK();
      piVar1 = (int *)(puVar5 + 1);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if ((*piVar1 == 0) && (*(char *)((longlong)puVar5 + 0xc) == '\0')) {
        *(undefined1 *)((longlong)puVar5 + 0xc) = 1;
        (**(code **)*puVar5)(puVar5,1);
      }
    }
    if ((LPCRITICAL_SECTION)(param_3 + 6) != (LPCRITICAL_SECTION)0x0) {
      DeleteCriticalSection((LPCRITICAL_SECTION)(param_3 + 6));
    }
    operator_delete(param_3);
    if (param_1[1] == 0) {
      *param_2 = local_res18;
    }
    else {
      param_1[1] = param_1[1] + -1;
      *param_2 = local_res18;
    }
    return param_2;
  }
LAB_1800274bc:
  plVar7 = plVar8;
  if ((plVar9 == *(longlong **)(*param_1 + 8)) || ((char)plVar9[3] != '\x01')) goto LAB_1800276b1;
  plVar8 = (longlong *)*plVar7;
  if (plVar9 == plVar8) {
    plVar8 = (longlong *)plVar7[2];
    if ((char)plVar8[3] == '\0') {
      *(undefined1 *)(plVar8 + 3) = 1;
      *(undefined1 *)(plVar7 + 3) = 0;
      plVar8 = (longlong *)plVar7[2];
      plVar7[2] = *plVar8;
      if (*(char *)(*plVar8 + 0x19) == '\0') {
        *(longlong **)(*plVar8 + 8) = plVar7;
      }
      plVar8[1] = plVar7[1];
      if (plVar7 == *(longlong **)(*param_1 + 8)) {
        *(longlong **)(*param_1 + 8) = plVar8;
      }
      else {
        puVar5 = (undefined8 *)plVar7[1];
        if (plVar7 == (longlong *)*puVar5) {
          *puVar5 = plVar8;
        }
        else {
          puVar5[2] = plVar8;
        }
      }
      *plVar8 = (longlong)plVar7;
      plVar7[1] = (longlong)plVar8;
      plVar8 = (longlong *)plVar7[2];
    }
    if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
      if ((*(char *)(*plVar8 + 0x18) != '\x01') || (*(char *)(plVar8[2] + 0x18) != '\x01')) {
        if (*(char *)(plVar8[2] + 0x18) == '\x01') {
          *(undefined1 *)(*plVar8 + 0x18) = 1;
          *(undefined1 *)(plVar8 + 3) = 0;
          FUN_18000ff50(param_1,plVar8);
          plVar8 = (longlong *)plVar7[2];
        }
        *(char *)(plVar8 + 3) = (char)plVar7[3];
        *(undefined1 *)(plVar7 + 3) = 1;
        *(undefined1 *)(plVar8[2] + 0x18) = 1;
        plVar8 = (longlong *)plVar7[2];
        plVar7[2] = *plVar8;
        if (*(char *)(*plVar8 + 0x19) == '\0') {
          *(longlong **)(*plVar8 + 8) = plVar7;
        }
        plVar8[1] = plVar7[1];
        if (plVar7 == *(longlong **)(*param_1 + 8)) {
          *(longlong **)(*param_1 + 8) = plVar8;
        }
        else {
          puVar5 = (undefined8 *)plVar7[1];
          if (plVar7 == (longlong *)*puVar5) {
            *puVar5 = plVar8;
          }
          else {
            puVar5[2] = plVar8;
          }
        }
        *plVar8 = (longlong)plVar7;
        plVar7[1] = (longlong)plVar8;
LAB_1800276b1:
        *(undefined1 *)(plVar9 + 3) = 1;
        goto LAB_1800276b5;
      }
LAB_1800275e0:
      *(undefined1 *)(plVar8 + 3) = 0;
    }
  }
  else {
    if ((char)plVar8[3] == '\0') {
      *(undefined1 *)(plVar8 + 3) = 1;
      *(undefined1 *)(plVar7 + 3) = 0;
      lVar4 = *plVar7;
      *plVar7 = *(longlong *)(lVar4 + 0x10);
      if (*(char *)(*(longlong *)(lVar4 + 0x10) + 0x19) == '\0') {
        *(longlong **)(*(longlong *)(lVar4 + 0x10) + 8) = plVar7;
      }
      *(longlong *)(lVar4 + 8) = plVar7[1];
      if (plVar7 == *(longlong **)(*param_1 + 8)) {
        *(longlong *)(*param_1 + 8) = lVar4;
      }
      else {
        plVar8 = (longlong *)plVar7[1];
        if (plVar7 == (longlong *)plVar8[2]) {
          plVar8[2] = lVar4;
        }
        else {
          *plVar8 = lVar4;
        }
      }
      *(longlong **)(lVar4 + 0x10) = plVar7;
      plVar7[1] = lVar4;
      plVar8 = (longlong *)*plVar7;
    }
    if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
      if ((*(char *)(plVar8[2] + 0x18) == '\x01') && (*(char *)(*plVar8 + 0x18) == '\x01'))
      goto LAB_1800275e0;
      if (*(char *)(*plVar8 + 0x18) == '\x01') {
        *(undefined1 *)(plVar8[2] + 0x18) = 1;
        *(undefined1 *)(plVar8 + 3) = 0;
        FUN_18000fef0(param_1,plVar8);
        plVar8 = (longlong *)*plVar7;
      }
      *(char *)(plVar8 + 3) = (char)plVar7[3];
      *(undefined1 *)(plVar7 + 3) = 1;
      *(undefined1 *)(*plVar8 + 0x18) = 1;
      FUN_18000ff50(param_1,plVar7);
      goto LAB_1800276b1;
    }
  }
  plVar8 = (longlong *)plVar7[1];
  plVar9 = plVar7;
  goto LAB_1800274bc;
}

