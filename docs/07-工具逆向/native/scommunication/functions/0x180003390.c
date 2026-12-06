// rea decompile_all
// name: FUN_180003390
// address: 0x180003390
// body: available
// range: 0x180003390-0x180003736 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_180003390(undefined8 param_1,undefined8 *param_2,longlong *param_3)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *local_res18;
  
  local_res18 = param_3;
  if (*(char *)((longlong)param_3 + 0x19) == '\0') {
    local_res18 = (longlong *)param_3[2];
    if (*(char *)((longlong)local_res18 + 0x19) == '\0') {
      cVar1 = *(char *)(*local_res18 + 0x19);
      plVar6 = (longlong *)*local_res18;
      while (cVar1 == '\0') {
        cVar1 = *(char *)(*plVar6 + 0x19);
        local_res18 = plVar6;
        plVar6 = (longlong *)*plVar6;
      }
    }
    else {
      cVar1 = *(char *)(param_3[1] + 0x19);
      plVar7 = (longlong *)param_3[1];
      plVar6 = param_3;
      while ((local_res18 = plVar7, cVar1 == '\0' && (plVar6 == (longlong *)local_res18[2]))) {
        cVar1 = *(char *)(local_res18[1] + 0x19);
        plVar7 = (longlong *)local_res18[1];
        plVar6 = local_res18;
      }
    }
  }
  plVar6 = (longlong *)*param_3;
  if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
    plVar7 = plVar6;
    if ((*(char *)(param_3[2] + 0x19) == '\0') &&
       (plVar7 = (longlong *)local_res18[2], local_res18 != param_3)) {
      plVar6[1] = (longlong)local_res18;
      *local_res18 = *param_3;
      plVar6 = local_res18;
      if (local_res18 != (longlong *)param_3[2]) {
        plVar6 = (longlong *)local_res18[1];
        if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
          plVar7[1] = (longlong)plVar6;
        }
        *plVar6 = (longlong)plVar7;
        local_res18[2] = param_3[2];
        *(longlong **)(param_3[2] + 8) = local_res18;
      }
      if ((longlong *)DAT_18001d860[1] == param_3) {
        DAT_18001d860[1] = (longlong)local_res18;
      }
      else {
        plVar5 = (longlong *)param_3[1];
        if ((longlong *)*plVar5 == param_3) {
          *plVar5 = (longlong)local_res18;
        }
        else {
          plVar5[2] = (longlong)local_res18;
        }
      }
      local_res18[1] = param_3[1];
      lVar4 = local_res18[3];
      *(char *)(local_res18 + 3) = (char)param_3[3];
      *(char *)(param_3 + 3) = (char)lVar4;
      goto LAB_180003566;
    }
  }
  else {
    plVar7 = (longlong *)param_3[2];
  }
  plVar6 = (longlong *)param_3[1];
  if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
    plVar7[1] = (longlong)plVar6;
  }
  if ((longlong *)DAT_18001d860[1] == param_3) {
    DAT_18001d860[1] = (longlong)plVar7;
  }
  else if ((longlong *)*plVar6 == param_3) {
    *plVar6 = (longlong)plVar7;
  }
  else {
    plVar6[2] = (longlong)plVar7;
  }
  if ((longlong *)*DAT_18001d860 == param_3) {
    plVar5 = plVar6;
    if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
      cVar1 = *(char *)(*plVar7 + 0x19);
      plVar2 = (longlong *)*plVar7;
      plVar5 = plVar7;
      while (plVar3 = plVar2, cVar1 == '\0') {
        plVar2 = (longlong *)*plVar3;
        cVar1 = *(char *)((longlong)plVar2 + 0x19);
        plVar5 = plVar3;
      }
    }
    *DAT_18001d860 = (longlong)plVar5;
  }
  if ((longlong *)DAT_18001d860[2] == param_3) {
    if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
      cVar1 = *(char *)(plVar7[2] + 0x19);
      plVar5 = (longlong *)plVar7[2];
      plVar2 = plVar7;
      while (plVar3 = plVar5, cVar1 == '\0') {
        plVar5 = (longlong *)plVar3[2];
        cVar1 = *(char *)((longlong)plVar5 + 0x19);
        plVar2 = plVar3;
      }
      DAT_18001d860[2] = (longlong)plVar2;
    }
    else {
      DAT_18001d860[2] = (longlong)plVar6;
    }
  }
LAB_180003566:
  if ((char)param_3[3] == '\x01') {
    if (plVar7 != (longlong *)DAT_18001d860[1]) {
      do {
        plVar5 = plVar6;
        if ((char)plVar7[3] != '\x01') break;
        plVar6 = (longlong *)*plVar5;
        if (plVar7 == plVar6) {
          plVar6 = (longlong *)plVar5[2];
          if ((char)plVar6[3] == '\0') {
            *(undefined1 *)(plVar6 + 3) = 1;
            plVar6 = (longlong *)plVar5[2];
            *(undefined1 *)(plVar5 + 3) = 0;
            plVar5[2] = *plVar6;
            if (*(char *)(*plVar6 + 0x19) == '\0') {
              *(longlong **)(*plVar6 + 8) = plVar5;
            }
            plVar6[1] = plVar5[1];
            if (plVar5 == (longlong *)DAT_18001d860[1]) {
              DAT_18001d860[1] = (longlong)plVar6;
            }
            else {
              plVar2 = (longlong *)plVar5[1];
              if (plVar5 == (longlong *)*plVar2) {
                *plVar2 = (longlong)plVar6;
              }
              else {
                plVar2[2] = (longlong)plVar6;
              }
            }
            *plVar6 = (longlong)plVar5;
            plVar5[1] = (longlong)plVar6;
            plVar6 = (longlong *)plVar5[2];
          }
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            if ((*(char *)(*plVar6 + 0x18) != '\x01') || (*(char *)(plVar6[2] + 0x18) != '\x01')) {
              if (*(char *)(plVar6[2] + 0x18) == '\x01') {
                *(undefined1 *)(*plVar6 + 0x18) = 1;
                *(undefined1 *)(plVar6 + 3) = 0;
                FUN_180003810(plVar6,plVar6);
                plVar6 = (longlong *)plVar5[2];
              }
              *(char *)(plVar6 + 3) = (char)plVar5[3];
              *(undefined1 *)(plVar5 + 3) = 1;
              *(undefined1 *)(plVar6[2] + 0x18) = 1;
              FUN_1800037b0(plVar6,(longlong)plVar5);
              break;
            }
LAB_180003689:
            *(undefined1 *)(plVar6 + 3) = 0;
          }
        }
        else {
          if ((char)plVar6[3] == '\0') {
            *(undefined1 *)(plVar6 + 3) = 1;
            *(undefined1 *)(plVar5 + 3) = 0;
            FUN_180003810(plVar6,plVar5);
            plVar6 = (longlong *)*plVar5;
          }
          if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
            if ((*(char *)(plVar6[2] + 0x18) == '\x01') && (*(char *)(*plVar6 + 0x18) == '\x01'))
            goto LAB_180003689;
            if (*(char *)(*plVar6 + 0x18) == '\x01') {
              *(undefined1 *)(plVar6[2] + 0x18) = 1;
              *(undefined1 *)(plVar6 + 3) = 0;
              FUN_1800037b0(plVar6,(longlong)plVar6);
              plVar6 = (longlong *)*plVar5;
            }
            *(char *)(plVar6 + 3) = (char)plVar5[3];
            *(undefined1 *)(plVar5 + 3) = 1;
            *(undefined1 *)(*plVar6 + 0x18) = 1;
            FUN_180003810(plVar6,plVar5);
            break;
          }
        }
        plVar6 = (longlong *)plVar5[1];
        plVar7 = plVar5;
      } while (plVar5 != (longlong *)DAT_18001d860[1]);
    }
    *(undefined1 *)(plVar7 + 3) = 1;
  }
  operator_delete(param_3);
  if (DAT_18001d868 == 0) {
    *param_2 = local_res18;
    return param_2;
  }
  DAT_18001d868 = DAT_18001d868 + -1;
  *param_2 = local_res18;
  return param_2;
}

