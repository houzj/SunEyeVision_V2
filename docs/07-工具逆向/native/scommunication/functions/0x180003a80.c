// rea decompile_all
// name: FUN_180003a80
// address: 0x180003a80
// body: available
// range: 0x180003a80-0x180003ee3 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_180003a80(longlong *param_1,undefined8 *param_2,longlong *param_3)

{
  char cVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong *local_res18;
  
  local_res18 = param_3;
  if (*(char *)((longlong)param_3 + 0x19) == '\0') {
    local_res18 = (longlong *)param_3[2];
    if (*(char *)((longlong)local_res18 + 0x19) == '\0') {
      cVar1 = *(char *)(*local_res18 + 0x19);
      plVar7 = (longlong *)*local_res18;
      while (cVar1 == '\0') {
        cVar1 = *(char *)(*plVar7 + 0x19);
        local_res18 = plVar7;
        plVar7 = (longlong *)*plVar7;
      }
    }
    else {
      cVar1 = *(char *)(param_3[1] + 0x19);
      plVar8 = (longlong *)param_3[1];
      plVar7 = param_3;
      while ((local_res18 = plVar8, cVar1 == '\0' && (plVar7 == (longlong *)local_res18[2]))) {
        cVar1 = *(char *)(local_res18[1] + 0x19);
        plVar8 = (longlong *)local_res18[1];
        plVar7 = local_res18;
      }
    }
  }
  plVar7 = (longlong *)*param_3;
  if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
    plVar8 = plVar7;
    if ((*(char *)(param_3[2] + 0x19) == '\0') &&
       (plVar8 = (longlong *)local_res18[2], local_res18 != param_3)) {
      plVar7[1] = (longlong)local_res18;
      *local_res18 = *param_3;
      plVar7 = local_res18;
      if (local_res18 != (longlong *)param_3[2]) {
        plVar7 = (longlong *)local_res18[1];
        if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
          plVar8[1] = (longlong)plVar7;
        }
        *plVar7 = (longlong)plVar8;
        local_res18[2] = param_3[2];
        *(longlong **)(param_3[2] + 8) = local_res18;
      }
      if (*(longlong **)(*param_1 + 8) == param_3) {
        *(longlong **)(*param_1 + 8) = local_res18;
      }
      else {
        plVar6 = (longlong *)param_3[1];
        if ((longlong *)*plVar6 == param_3) {
          *plVar6 = (longlong)local_res18;
        }
        else {
          plVar6[2] = (longlong)local_res18;
        }
      }
      local_res18[1] = param_3[1];
      lVar3 = local_res18[3];
      *(char *)(local_res18 + 3) = (char)param_3[3];
      *(char *)(param_3 + 3) = (char)lVar3;
      goto LAB_180003c44;
    }
  }
  else {
    plVar8 = (longlong *)param_3[2];
  }
  plVar7 = (longlong *)param_3[1];
  if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
    plVar8[1] = (longlong)plVar7;
  }
  if (*(longlong **)(*param_1 + 8) == param_3) {
    *(longlong **)(*param_1 + 8) = plVar8;
  }
  else if ((longlong *)*plVar7 == param_3) {
    *plVar7 = (longlong)plVar8;
  }
  else {
    plVar7[2] = (longlong)plVar8;
  }
  if (*(longlong **)*param_1 == param_3) {
    plVar6 = plVar7;
    if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
      cVar1 = *(char *)(*plVar8 + 0x19);
      plVar2 = (longlong *)*plVar8;
      plVar6 = plVar8;
      while (plVar5 = plVar2, cVar1 == '\0') {
        plVar2 = (longlong *)*plVar5;
        cVar1 = *(char *)((longlong)plVar2 + 0x19);
        plVar6 = plVar5;
      }
    }
    *(longlong **)*param_1 = plVar6;
  }
  lVar3 = *param_1;
  if (*(longlong **)(lVar3 + 0x10) == param_3) {
    if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
      cVar1 = *(char *)(plVar8[2] + 0x19);
      plVar6 = (longlong *)plVar8[2];
      plVar2 = plVar8;
      while (plVar5 = plVar6, cVar1 == '\0') {
        plVar6 = (longlong *)plVar5[2];
        cVar1 = *(char *)((longlong)plVar6 + 0x19);
        plVar2 = plVar5;
      }
      *(longlong **)(lVar3 + 0x10) = plVar2;
    }
    else {
      *(longlong **)(lVar3 + 0x10) = plVar7;
    }
  }
LAB_180003c44:
  if ((char)param_3[3] == '\x01') {
    if (plVar8 != *(longlong **)(*param_1 + 8)) {
      do {
        plVar6 = plVar7;
        if ((char)plVar8[3] != '\x01') break;
        plVar7 = (longlong *)*plVar6;
        if (plVar8 == plVar7) {
          plVar7 = (longlong *)plVar6[2];
          if ((char)plVar7[3] == '\0') {
            *(undefined1 *)(plVar7 + 3) = 1;
            plVar7 = (longlong *)plVar6[2];
            *(undefined1 *)(plVar6 + 3) = 0;
            plVar6[2] = *plVar7;
            if (*(char *)(*plVar7 + 0x19) == '\0') {
              *(longlong **)(*plVar7 + 8) = plVar6;
            }
            plVar7[1] = plVar6[1];
            if (plVar6 == *(longlong **)(*param_1 + 8)) {
              *(longlong **)(*param_1 + 8) = plVar7;
            }
            else {
              puVar4 = (undefined8 *)plVar6[1];
              if (plVar6 == (longlong *)*puVar4) {
                *puVar4 = plVar7;
              }
              else {
                puVar4[2] = plVar7;
              }
            }
            *plVar7 = (longlong)plVar6;
            plVar6[1] = (longlong)plVar7;
            plVar7 = (longlong *)plVar6[2];
          }
          if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
            if ((*(char *)(*plVar7 + 0x18) != '\x01') || (*(char *)(plVar7[2] + 0x18) != '\x01')) {
              if (*(char *)(plVar7[2] + 0x18) == '\x01') {
                *(undefined1 *)(*plVar7 + 0x18) = 1;
                *(undefined1 *)(plVar7 + 3) = 0;
                FUN_180004030(param_1,plVar7);
                plVar7 = (longlong *)plVar6[2];
              }
              *(char *)(plVar7 + 3) = (char)plVar6[3];
              *(undefined1 *)(plVar6 + 3) = 1;
              *(undefined1 *)(plVar7[2] + 0x18) = 1;
              plVar7 = (longlong *)plVar6[2];
              plVar6[2] = *plVar7;
              if (*(char *)(*plVar7 + 0x19) == '\0') {
                *(longlong **)(*plVar7 + 8) = plVar6;
              }
              plVar7[1] = plVar6[1];
              if (plVar6 == *(longlong **)(*param_1 + 8)) {
                *(longlong **)(*param_1 + 8) = plVar7;
                *plVar7 = (longlong)plVar6;
              }
              else {
                puVar4 = (undefined8 *)plVar6[1];
                if (plVar6 == (longlong *)*puVar4) {
                  *puVar4 = plVar7;
                  *plVar7 = (longlong)plVar6;
                }
                else {
                  puVar4[2] = plVar7;
                  *plVar7 = (longlong)plVar6;
                }
              }
LAB_180003e8e:
              plVar6[1] = (longlong)plVar7;
              break;
            }
LAB_180003dd9:
            *(undefined1 *)(plVar7 + 3) = 0;
          }
        }
        else {
          if ((char)plVar7[3] == '\0') {
            *(undefined1 *)(plVar7 + 3) = 1;
            lVar3 = *plVar6;
            *(undefined1 *)(plVar6 + 3) = 0;
            *plVar6 = *(longlong *)(lVar3 + 0x10);
            if (*(char *)(*(longlong *)(lVar3 + 0x10) + 0x19) == '\0') {
              *(longlong **)(*(longlong *)(lVar3 + 0x10) + 8) = plVar6;
            }
            *(longlong *)(lVar3 + 8) = plVar6[1];
            if (plVar6 == *(longlong **)(*param_1 + 8)) {
              *(longlong *)(*param_1 + 8) = lVar3;
            }
            else {
              plVar7 = (longlong *)plVar6[1];
              if (plVar6 == (longlong *)plVar7[2]) {
                plVar7[2] = lVar3;
              }
              else {
                *plVar7 = lVar3;
              }
            }
            *(longlong **)(lVar3 + 0x10) = plVar6;
            plVar6[1] = lVar3;
            plVar7 = (longlong *)*plVar6;
          }
          if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
            if ((*(char *)(plVar7[2] + 0x18) != '\x01') || (*(char *)(*plVar7 + 0x18) != '\x01')) {
              if (*(char *)(*plVar7 + 0x18) == '\x01') {
                *(undefined1 *)(plVar7[2] + 0x18) = 1;
                *(undefined1 *)(plVar7 + 3) = 0;
                FUN_180003fd0(param_1,(longlong)plVar7);
                plVar7 = (longlong *)*plVar6;
              }
              *(char *)(plVar7 + 3) = (char)plVar6[3];
              *(undefined1 *)(plVar6 + 3) = 1;
              *(undefined1 *)(*plVar7 + 0x18) = 1;
              plVar7 = (longlong *)*plVar6;
              *plVar6 = plVar7[2];
              if (*(char *)(plVar7[2] + 0x19) == '\0') {
                *(longlong **)(plVar7[2] + 8) = plVar6;
              }
              plVar7[1] = plVar6[1];
              if (plVar6 == *(longlong **)(*param_1 + 8)) {
                *(longlong **)(*param_1 + 8) = plVar7;
              }
              else {
                puVar4 = (undefined8 *)plVar6[1];
                if (plVar6 == (longlong *)puVar4[2]) {
                  puVar4[2] = plVar7;
                }
                else {
                  *puVar4 = plVar7;
                }
              }
              plVar7[2] = (longlong)plVar6;
              goto LAB_180003e8e;
            }
            goto LAB_180003dd9;
          }
        }
        plVar7 = (longlong *)plVar6[1];
        plVar8 = plVar6;
      } while (plVar6 != *(longlong **)(*param_1 + 8));
    }
    *(undefined1 *)(plVar8 + 3) = 1;
  }
  operator_delete(param_3);
  if (param_1[1] == 0) {
    *param_2 = local_res18;
    return param_2;
  }
  param_1[1] = param_1[1] + -1;
  *param_2 = local_res18;
  return param_2;
}

