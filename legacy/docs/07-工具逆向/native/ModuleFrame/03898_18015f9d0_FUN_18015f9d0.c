
int FUN_18015f9d0(longlong param_1,undefined8 *param_2,ulonglong *param_3,longlong param_4,
                 uint param_5,longlong param_6,uint param_7,longlong param_8,uint param_9)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  ulonglong uVar4;
  int iVar5;
  uint uVar6;
  uint uVar7;
  int iVar8;
  ulonglong uVar9;
  uint uVar10;
  ulonglong local_res8;
  undefined8 *local_res10;
  ulonglong *local_res18;
  longlong local_res20;
  int local_c8;
  int local_c4 [3];
  undefined8 local_b8;
  undefined8 uStack_b0;
  undefined4 local_a8;
  undefined4 uStack_a4;
  ulonglong uStack_a0;
  ulonglong local_98;
  uint uStack_90;
  uint uStack_8c;
  uint local_88;
  int iStack_84;
  undefined8 uStack_80;
  undefined8 local_78;
  undefined8 uStack_70;
  undefined8 local_68;
  ulonglong local_58;
  undefined1 local_50 [16];
  
  uVar6 = 0;
  if (param_1 == 0) {
    return -0x66;
  }
  local_res10 = param_2;
  local_res18 = param_3;
  local_res20 = param_4;
  iVar1 = FUN_180163bf0(param_1,*(undefined8 *)(param_1 + 0x60),
                        *(longlong *)(param_1 + 0x88) + *(longlong *)(param_1 + 0x78),0);
  if (iVar1 == 0) {
    iVar2 = FUN_1801601a0(param_1,*(undefined8 *)(param_1 + 0x60),&local_res8);
    iVar1 = -1;
    if (iVar2 == 0) {
      iVar1 = 0;
      if ((int)local_res8 != 0x2014b50) {
        iVar1 = -0x67;
      }
    }
  }
  else {
    iVar1 = -1;
  }
  iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),&local_b8);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)&local_b8 + 4);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_b0);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)&uStack_b0 + 4);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801601a0(param_1,*(undefined8 *)(param_1 + 0x60),&local_a8);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  FUN_18015f970(local_a8,&local_78);
  iVar2 = FUN_1801601a0(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_a4);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801601a0(param_1,*(undefined8 *)(param_1 + 0x60),&local_res8);
  uStack_a0 = local_res8 & 0xffffffff;
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801601a0(param_1,*(undefined8 *)(param_1 + 0x60),&local_res8);
  local_98 = local_res8 & 0xffffffff;
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_90);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_8c);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),&local_88);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),&iStack_84);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_80);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801601a0(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)&uStack_80 + 4);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_1801601a0(param_1,*(undefined8 *)(param_1 + 0x60),&local_res8);
  uVar10 = uStack_90;
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  uVar4 = local_res8 & 0xffffffff;
  local_58 = uVar4;
  if (iVar1 == 0) {
    if (param_4 != 0) {
      uVar7 = param_5;
      if (uStack_90 < param_5) {
        *(undefined1 *)((ulonglong)uStack_90 + param_4) = 0;
        uVar7 = uStack_90;
      }
      if (((uStack_90 != 0) && (param_5 != 0)) &&
         (uVar3 = (**(code **)(param_1 + 8))
                            (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x60),
                             local_res20,uVar7), uVar3 != uVar7)) {
        iVar1 = -1;
      }
      uVar10 = uVar10 - uVar7;
      if (iVar1 != 0) goto LAB_18015fcc0;
    }
    uVar7 = uStack_8c;
    if (param_6 != 0) {
      uVar9 = (ulonglong)uStack_8c;
      local_res8 = uVar9;
      if (param_7 <= uStack_8c) {
        local_res8 = (ulonglong)param_7;
      }
      if (uVar10 != 0) {
        iVar2 = FUN_180163bf0(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)(int)uVar10,1);
        if (iVar2 == 0) {
          uVar10 = 0;
        }
        else {
          iVar1 = -1;
        }
      }
      if ((uVar7 == 0) || (param_7 == 0)) {
        iVar2 = uVar10 + (uVar7 - (int)local_res8);
      }
      else {
        uVar3 = (**(code **)(param_1 + 8))
                          (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x60),param_6,
                           local_res8 & 0xffffffff);
        if (uVar3 != local_res8) {
          iVar1 = -1;
        }
        iVar2 = uVar10 + (uVar7 - (int)local_res8);
      }
      goto LAB_18015fcc7;
    }
  }
LAB_18015fcc0:
  uVar9 = (ulonglong)uStack_8c;
  iVar2 = uVar10 + uStack_8c;
LAB_18015fcc7:
  if (iVar1 == 0) {
    iVar8 = (int)uVar9;
    if (iVar8 != 0) {
      iVar2 = iVar2 - iVar8;
      local_res8 = CONCAT44(local_res8._4_4_,iVar2);
      iVar5 = 0;
      if (iVar2 != 0) {
        iVar1 = FUN_180163bf0(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)iVar2,1);
        if (iVar1 == 0) {
          iVar2 = 0;
          local_res8 = local_res8 & 0xffffffff00000000;
        }
        else {
          iVar5 = -1;
        }
      }
      if (iVar8 != 0) {
        do {
          iVar1 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),&local_c8);
          if (iVar1 != 0) {
            iVar5 = -1;
          }
          iVar2 = FUN_1801603f0(param_1,*(undefined8 *)(param_1 + 0x60),local_c4);
          iVar1 = local_c4[0];
          if (iVar2 != 0) {
            iVar5 = -1;
          }
          if (local_c8 == 1) {
            if (local_98 == 0xffffffff) {
              iVar2 = FUN_180160270(param_1,*(undefined8 *)(param_1 + 0x60),&local_98);
              uVar9 = (ulonglong)uStack_8c;
              if (iVar2 != 0) {
                iVar5 = -1;
              }
            }
            if (uStack_a0 == 0xffffffff) {
              iVar2 = FUN_180160270(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_a0);
              uVar9 = (ulonglong)uStack_8c;
              if (iVar2 != 0) {
                iVar5 = -1;
              }
            }
            if ((uVar4 == 0xffffffff) &&
               (iVar2 = FUN_180160270(param_1,*(undefined8 *)(param_1 + 0x60),&local_58),
               uVar4 = local_58, iVar2 != 0)) {
              iVar5 = -1;
            }
            if ((iStack_84 == -1) &&
               (iVar2 = FUN_1801601a0(param_1,*(undefined8 *)(param_1 + 0x60),local_50), iVar2 != 0)
               ) {
              iVar5 = -1;
            }
          }
          else {
            iVar2 = FUN_180163bf0(param_1,*(undefined8 *)(param_1 + 0x60),local_c4[0],1);
            if (iVar2 != 0) {
              iVar5 = -1;
            }
          }
          uVar6 = uVar6 + 4 + iVar1;
        } while (uVar6 < (uint)uVar9);
        param_2 = local_res10;
        iVar2 = (int)local_res8;
      }
      iVar1 = 0;
      if (iVar5 != 0) {
        return iVar5;
      }
    }
    uVar6 = local_88;
    if (param_8 != 0) {
      uVar10 = param_9;
      if (local_88 < param_9) {
        *(undefined1 *)((ulonglong)local_88 + param_8) = 0;
        uVar10 = local_88;
      }
      local_res8 = CONCAT44(local_res8._4_4_,uVar10);
      iVar8 = iVar1;
      if ((iVar2 != 0) &&
         (iVar1 = FUN_180163bf0(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)iVar2,1),
         iVar1 != 0)) {
        iVar8 = -1;
      }
      if ((uVar6 != 0) && (param_9 != 0)) {
        iVar1 = (**(code **)(param_1 + 8))
                          (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x60),param_8,
                           local_res8 & 0xffffffff);
        if (iVar1 != (int)local_res8) {
          return -1;
        }
      }
      iVar1 = 0;
      if (iVar8 != 0) {
        return iVar8;
      }
    }
    if (param_2 != (undefined8 *)0x0) {
      *param_2 = local_b8;
      param_2[1] = uStack_b0;
      param_2[2] = CONCAT44(uStack_a4,local_a8);
      param_2[3] = uStack_a0;
      param_2[4] = local_98;
      param_2[5] = CONCAT44(uStack_8c,uStack_90);
      param_2[6] = CONCAT44(iStack_84,local_88);
      param_2[7] = uStack_80;
      param_2[8] = local_78;
      param_2[9] = uStack_70;
      param_2[10] = local_68;
    }
    if (local_res18 != (ulonglong *)0x0) {
      *local_res18 = uVar4;
    }
  }
  return iVar1;
}

