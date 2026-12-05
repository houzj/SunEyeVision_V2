
int FUN_180735d60(longlong param_1,undefined8 *param_2,ulonglong *param_3,longlong param_4,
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
  ulonglong uStackX_8;
  undefined8 *puStackX_10;
  ulonglong *puStackX_18;
  longlong lStackX_20;
  int iStack_c8;
  int aiStack_c4 [3];
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  ulonglong uStack_a0;
  ulonglong uStack_98;
  uint uStack_90;
  uint uStack_8c;
  uint uStack_88;
  int iStack_84;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  ulonglong uStack_58;
  undefined1 auStack_50 [16];
  
  uVar6 = 0;
  if (param_1 == 0) {
    return -0x66;
  }
  puStackX_10 = param_2;
  puStackX_18 = param_3;
  lStackX_20 = param_4;
  iVar1 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x60),
                              *(longlong *)(param_1 + 0x88) + *(longlong *)(param_1 + 0x78),0);
  if (iVar1 == 0) {
    iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),&uStackX_8);
    iVar1 = -1;
    if (iVar2 == 0) {
      iVar1 = 0;
      if ((int)uStackX_8 != 0x2014b50) {
        iVar1 = -0x67;
      }
    }
  }
  else {
    iVar1 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_b8);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)&uStack_b8 + 4);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_b0);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)&uStack_b0 + 4);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_a8);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  func_0x000180735d00(uStack_a8,&uStack_78);
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_a4);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),&uStackX_8);
  uStack_a0 = uStackX_8 & 0xffffffff;
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),&uStackX_8);
  uStack_98 = uStackX_8 & 0xffffffff;
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_90);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_8c);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_88);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),&iStack_84);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_80);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)&uStack_80 + 4);
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),&uStackX_8);
  uVar10 = uStack_90;
  if (iVar2 != 0) {
    iVar1 = -1;
  }
  uVar4 = uStackX_8 & 0xffffffff;
  uStack_58 = uVar4;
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
                             lStackX_20,uVar7), uVar3 != uVar7)) {
        iVar1 = -1;
      }
      uVar10 = uVar10 - uVar7;
      if (iVar1 != 0) goto code_r0x000180736050;
    }
    uVar7 = uStack_8c;
    if (param_6 != 0) {
      uVar9 = (ulonglong)uStack_8c;
      uStackX_8 = uVar9;
      if (param_7 <= uStack_8c) {
        uStackX_8 = (ulonglong)param_7;
      }
      if (uVar10 != 0) {
        iVar2 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)(int)uVar10,1)
        ;
        if (iVar2 == 0) {
          uVar10 = 0;
        }
        else {
          iVar1 = -1;
        }
      }
      if ((uVar7 == 0) || (param_7 == 0)) {
        iVar2 = uVar10 + (uVar7 - (int)uStackX_8);
      }
      else {
        uVar3 = (**(code **)(param_1 + 8))
                          (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x60),param_6,
                           uStackX_8 & 0xffffffff);
        if (uVar3 != uStackX_8) {
          iVar1 = -1;
        }
        iVar2 = uVar10 + (uVar7 - (int)uStackX_8);
      }
      goto code_r0x000180736057;
    }
  }
code_r0x000180736050:
  uVar9 = (ulonglong)uStack_8c;
  iVar2 = uVar10 + uStack_8c;
code_r0x000180736057:
  if (iVar1 == 0) {
    iVar8 = (int)uVar9;
    if (iVar8 != 0) {
      iVar2 = iVar2 - iVar8;
      uStackX_8 = CONCAT44(uStackX_8._4_4_,iVar2);
      iVar5 = 0;
      if (iVar2 != 0) {
        iVar1 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)iVar2,1);
        if (iVar1 == 0) {
          iVar2 = 0;
          uStackX_8 = uStackX_8 & 0xffffffff00000000;
        }
        else {
          iVar5 = -1;
        }
      }
      if (iVar8 != 0) {
        do {
          iVar1 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),&iStack_c8);
          if (iVar1 != 0) {
            iVar5 = -1;
          }
          iVar2 = FUN_180736890(param_1,*(undefined8 *)(param_1 + 0x60),aiStack_c4);
          iVar1 = aiStack_c4[0];
          if (iVar2 != 0) {
            iVar5 = -1;
          }
          if (iStack_c8 == 1) {
            if (uStack_98 == 0xffffffff) {
              iVar2 = FUN_180736710(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_98);
              uVar9 = (ulonglong)uStack_8c;
              if (iVar2 != 0) {
                iVar5 = -1;
              }
            }
            if (uStack_a0 == 0xffffffff) {
              iVar2 = FUN_180736710(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_a0);
              uVar9 = (ulonglong)uStack_8c;
              if (iVar2 != 0) {
                iVar5 = -1;
              }
            }
            if ((uVar4 == 0xffffffff) &&
               (iVar2 = FUN_180736710(param_1,*(undefined8 *)(param_1 + 0x60),&uStack_58),
               uVar4 = uStack_58, iVar2 != 0)) {
              iVar5 = -1;
            }
            if ((iStack_84 == -1) &&
               (iVar2 = FUN_180736640(param_1,*(undefined8 *)(param_1 + 0x60),auStack_50),
               iVar2 != 0)) {
              iVar5 = -1;
            }
          }
          else {
            iVar2 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x60),aiStack_c4[0],1);
            if (iVar2 != 0) {
              iVar5 = -1;
            }
          }
          uVar6 = uVar6 + 4 + iVar1;
        } while (uVar6 < (uint)uVar9);
        param_2 = puStackX_10;
        iVar2 = (int)uStackX_8;
      }
      iVar1 = 0;
      if (iVar5 != 0) {
        return iVar5;
      }
    }
    uVar6 = uStack_88;
    if (param_8 != 0) {
      uVar10 = param_9;
      if (uStack_88 < param_9) {
        *(undefined1 *)((ulonglong)uStack_88 + param_8) = 0;
        uVar10 = uStack_88;
      }
      uStackX_8 = CONCAT44(uStackX_8._4_4_,uVar10);
      iVar8 = iVar1;
      if ((iVar2 != 0) &&
         (iVar1 = func_0x00018073b8f0(param_1,*(undefined8 *)(param_1 + 0x60),(longlong)iVar2,1),
         iVar1 != 0)) {
        iVar8 = -1;
      }
      if ((uVar6 != 0) && (param_9 != 0)) {
        iVar1 = (**(code **)(param_1 + 8))
                          (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x60),param_8,
                           uStackX_8 & 0xffffffff);
        if (iVar1 != (int)uStackX_8) {
          return -1;
        }
      }
      iVar1 = 0;
      if (iVar8 != 0) {
        return iVar8;
      }
    }
    if (param_2 != (undefined8 *)0x0) {
      *param_2 = uStack_b8;
      param_2[1] = uStack_b0;
      param_2[2] = CONCAT44(uStack_a4,uStack_a8);
      param_2[3] = uStack_a0;
      param_2[4] = uStack_98;
      param_2[5] = CONCAT44(uStack_8c,uStack_90);
      param_2[6] = CONCAT44(iStack_84,uStack_88);
      param_2[7] = uStack_80;
      param_2[8] = uStack_78;
      param_2[9] = uStack_70;
      param_2[10] = uStack_68;
    }
    if (puStackX_18 != (ulonglong *)0x0) {
      *puStackX_18 = uVar4;
    }
  }
  return iVar1;
}

