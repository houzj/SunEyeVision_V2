
undefined8 * FUN_1800b1540(undefined8 param_1,undefined8 *param_2,longlong *param_3)

{
  char cVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 local_res8;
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
      if ((longlong *)DAT_1802b3f30[1] == param_3) {
        DAT_1802b3f30[1] = local_res18;
      }
      else {
        puVar3 = (undefined8 *)param_3[1];
        if ((longlong *)*puVar3 == param_3) {
          *puVar3 = local_res18;
        }
        else {
          puVar3[2] = local_res18;
        }
      }
      local_res18[1] = param_3[1];
      lVar5 = local_res18[3];
      *(char *)(local_res18 + 3) = (char)param_3[3];
      *(char *)(param_3 + 3) = (char)lVar5;
      goto LAB_1800b1716;
    }
  }
  else {
    plVar8 = (longlong *)param_3[2];
  }
  plVar7 = (longlong *)param_3[1];
  if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
    plVar8[1] = (longlong)plVar7;
  }
  if ((longlong *)DAT_1802b3f30[1] == param_3) {
    DAT_1802b3f30[1] = plVar8;
  }
  else if ((longlong *)*plVar7 == param_3) {
    *plVar7 = (longlong)plVar8;
  }
  else {
    plVar7[2] = (longlong)plVar8;
  }
  if ((longlong *)*DAT_1802b3f30 == param_3) {
    plVar6 = plVar7;
    if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
      cVar1 = *(char *)(*plVar8 + 0x19);
      plVar2 = (longlong *)*plVar8;
      plVar6 = plVar8;
      while (plVar4 = plVar2, cVar1 == '\0') {
        plVar2 = (longlong *)*plVar4;
        cVar1 = *(char *)((longlong)plVar2 + 0x19);
        plVar6 = plVar4;
      }
    }
    *DAT_1802b3f30 = plVar6;
  }
  if ((longlong *)DAT_1802b3f30[2] == param_3) {
    if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
      cVar1 = *(char *)(plVar8[2] + 0x19);
      plVar6 = (longlong *)plVar8[2];
      plVar2 = plVar8;
      while (plVar4 = plVar6, cVar1 == '\0') {
        plVar6 = (longlong *)plVar4[2];
        cVar1 = *(char *)((longlong)plVar6 + 0x19);
        plVar2 = plVar4;
      }
      DAT_1802b3f30[2] = plVar2;
    }
    else {
      DAT_1802b3f30[2] = plVar7;
    }
  }
LAB_1800b1716:
  local_res8 = param_1;
  if ((char)param_3[3] == '\x01') {
    if (plVar8 != (longlong *)DAT_1802b3f30[1]) {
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
            if (plVar6 == (longlong *)DAT_1802b3f30[1]) {
              DAT_1802b3f30[1] = plVar7;
            }
            else {
              puVar3 = (undefined8 *)plVar6[1];
              if (plVar6 == (longlong *)*puVar3) {
                *puVar3 = plVar7;
              }
              else {
                puVar3[2] = plVar7;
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
                FUN_180020170(&DAT_1802b3f30,plVar7);
                plVar7 = (longlong *)plVar6[2];
              }
              *(char *)(plVar7 + 3) = (char)plVar6[3];
              *(undefined1 *)(plVar6 + 3) = 1;
              *(undefined1 *)(plVar7[2] + 0x18) = 1;
              FUN_180020110(&DAT_1802b3f30,plVar6);
              break;
            }
LAB_1800b1852:
            *(undefined1 *)(plVar7 + 3) = 0;
          }
        }
        else {
          if ((char)plVar7[3] == '\0') {
            *(undefined1 *)(plVar7 + 3) = 1;
            *(undefined1 *)(plVar6 + 3) = 0;
            FUN_180020170(&DAT_1802b3f30,plVar6);
            plVar7 = (longlong *)*plVar6;
          }
          if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
            if ((*(char *)(plVar7[2] + 0x18) == '\x01') && (*(char *)(*plVar7 + 0x18) == '\x01'))
            goto LAB_1800b1852;
            if (*(char *)(*plVar7 + 0x18) == '\x01') {
              *(undefined1 *)(plVar7[2] + 0x18) = 1;
              *(undefined1 *)(plVar7 + 3) = 0;
              FUN_180020110(&DAT_1802b3f30,plVar7);
              plVar7 = (longlong *)*plVar6;
            }
            *(char *)(plVar7 + 3) = (char)plVar6[3];
            *(undefined1 *)(plVar6 + 3) = 1;
            *(undefined1 *)(*plVar7 + 0x18) = 1;
            FUN_180020170(&DAT_1802b3f30,plVar6);
            break;
          }
        }
        plVar7 = (longlong *)plVar6[1];
        plVar8 = plVar6;
      } while (plVar6 != (longlong *)DAT_1802b3f30[1]);
    }
    *(undefined1 *)(plVar8 + 3) = 1;
  }
  FUN_1800b34c0(param_3 + 5,&local_res8,*(undefined8 *)param_3[5],(undefined8 *)param_3[5]);
  operator_delete((void *)param_3[5]);
  operator_delete(param_3);
  if (DAT_1802b3f38 != 0) {
    DAT_1802b3f38 = DAT_1802b3f38 + -1;
  }
  *param_2 = local_res18;
  return param_2;
}

