
ulonglong FUN_1807392c0(longlong param_1,undefined *param_2,longlong param_3,undefined8 param_4,
                       undefined4 param_5,undefined1 *param_6,uint param_7,undefined1 *param_8,
                       uint param_9,int param_10,undefined4 param_11,int param_12,
                       undefined4 param_13,undefined4 param_14,ulonglong param_15,
                       undefined4 param_16,undefined4 param_17,uint param_18,undefined4 param_19)

{
  undefined1 uVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  undefined4 uVar7;
  longlong lVar8;
  ulonglong uVar9;
  longlong lVar10;
  undefined *puVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  undefined *puVar15;
  undefined8 in_stack_ffffffffffffffa8;
  undefined4 uVar16;
  undefined1 auStack_38 [16];
  
  uVar16 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
  if (param_1 == 0) {
    return 0xffffff9a;
  }
  if ((param_9 & 0xfffffff7) == 0) {
    if ((*(int *)(param_1 + 0x70) != 1) || (uVar5 = func_0x000180738c00(), (int)uVar5 == 0)) {
      puVar15 = &UNK_1807ddeb4;
      if (param_2 != (undefined *)0x0) {
        puVar15 = param_2;
      }
      uVar12 = 0;
      uVar5 = uVar12;
      if (param_8 != (undefined1 *)0x0) {
        uVar5 = 0xffffffffffffffff;
        do {
          uVar5 = uVar5 + 1;
        } while (param_8[uVar5] != '\0');
      }
      uVar9 = 0xffffffffffffffff;
      do {
        uVar9 = uVar9 + 1;
      } while (puVar15[uVar9] != '\0');
      if (param_3 == 0) {
        *(undefined4 *)(param_1 + 0x10100) = 0;
      }
      else {
        iVar2 = *(int *)(param_3 + 0x18);
        if (iVar2 == 0) {
          iVar2 = func_0x000180738640(param_3);
        }
        *(int *)(param_1 + 0x10100) = iVar2;
      }
      *(uint *)(param_1 + 0xf4) = param_18;
      if (param_10 - 8U < 2) {
        *(uint *)(param_1 + 0xf4) = param_18 | 2;
      }
      if (param_10 == 2) {
        *(uint *)(param_1 + 0xf4) = *(uint *)(param_1 + 0xf4) | 4;
      }
      else if (param_10 == 1) {
        *(uint *)(param_1 + 0xf4) = *(uint *)(param_1 + 0xf4) | 6;
      }
      if (param_15 != uVar12) {
        *(uint *)(param_1 + 0xf4) = *(uint *)(param_1 + 0xf4) | 1;
      }
      *(ulonglong *)(param_1 + 0x10104) = uVar12;
      *(uint *)(param_1 + 0xf8) = param_9;
      *(ulonglong *)(param_1 + 0xd0) = uVar12;
      *(undefined4 *)(param_1 + 0xfc) = param_11;
      uVar6 = FUN_18073b920(param_1,*(undefined8 *)(param_1 + 0x58));
      uVar14 = (ulonglong)param_7;
      *(undefined8 *)(param_1 + 0xd8) = uVar6;
      *(undefined4 *)(param_1 + 0xf0) = 0x20;
      iVar2 = (int)uVar5 + 0x2e + (int)uVar9 + param_7;
      *(int *)(param_1 + 0xec) = iVar2;
      uVar6 = malloc(iVar2 + 0x20);
      lVar10 = 4;
      *(undefined8 *)(param_1 + 0xe0) = uVar6;
      *(uint *)(param_1 + 0xe8) = param_7;
      FUN_180738a40(uVar6,0x2014b50,4);
      iVar2 = 2;
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + lVar10,param_17,2);
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 6,iVar2 + 0x12);
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 8,*(undefined4 *)(param_1 + 0xf4));
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 10,*(undefined4 *)(param_1 + 0xf8));
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0xc,*(undefined4 *)(param_1 + 0x10100),4);
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x10,0);
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x14,0);
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x18,0);
      uVar12 = uVar9 & 0xffffffff;
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x1c,uVar9 & 0xffffffff,2);
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x1e,uVar14);
      uVar13 = uVar5 & 0xffffffff;
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x20,uVar5 & 0xffffffff);
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x22,0);
      lVar10 = *(longlong *)(param_1 + 0xe0) + 0x24;
      if (param_3 == 0) {
        FUN_180738a40(lVar10,0);
        uVar7 = 0;
      }
      else {
        FUN_180738a40(lVar10,*(undefined4 *)(param_3 + 0x1c));
        uVar7 = *(undefined4 *)(param_3 + 0x20);
      }
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x26,uVar7,4);
      lVar10 = 0xffffffff;
      if (*(ulonglong *)(param_1 + 0xd8) < 0xffffffff) {
        lVar10 = (ulonglong)*(uint *)(param_1 + 0xd8) - *(longlong *)(param_1 + 0x10150);
      }
      FUN_180738a40(*(longlong *)(param_1 + 0xe0) + 0x2a,lVar10);
      if ((int)uVar9 != 0) {
        lVar10 = 0;
        puVar11 = puVar15;
        uVar9 = uVar12;
        do {
          lVar10 = lVar10 + 1;
          *(undefined *)(*(longlong *)(param_1 + 0xe0) + 0x2d + lVar10) = *puVar11;
          puVar11 = puVar11 + 1;
          uVar9 = uVar9 - 1;
        } while (uVar9 != 0);
      }
      lVar10 = 0;
      lVar8 = lVar10;
      uVar9 = uVar14;
      if (param_7 != 0) {
        do {
          uVar1 = *param_6;
          param_6 = param_6 + 1;
          *(undefined1 *)(*(longlong *)(param_1 + 0xe0) + uVar12 + 0x2d + lVar8 + 1) = uVar1;
          uVar9 = uVar9 - 1;
          lVar8 = lVar8 + 1;
        } while (uVar9 != 0);
      }
      if ((int)uVar5 != 0) {
        do {
          uVar1 = *param_8;
          lVar10 = lVar10 + 1;
          param_8 = param_8 + 1;
          *(undefined1 *)(uVar14 + uVar12 + *(longlong *)(param_1 + 0xe0) + 0x2d + lVar10) = uVar1;
          uVar13 = uVar13 - 1;
        } while (uVar13 != 0);
      }
      if (*(longlong *)(param_1 + 0xe0) == 0) {
        uVar5 = 0xffffff98;
      }
      else {
        *(undefined4 *)(param_1 + 0x1010c) = param_19;
        *(undefined8 *)(param_1 + 0x10118) = 0;
        *(undefined8 *)(param_1 + 0x10120) = 0;
        *(undefined8 *)(param_1 + 0x10110) = 0;
        uVar3 = FUN_180737c60(param_1,puVar15,param_5,param_4);
        *(undefined8 *)(param_1 + 0x80) = 0;
        *(undefined8 *)(param_1 + 0x90) = 0x10000;
        *(longlong *)(param_1 + 0x88) = param_1 + 0x100;
        *(undefined4 *)(param_1 + 0xc0) = 0;
        uVar5 = (ulonglong)uVar3;
        if (((uVar3 == 0) && (*(int *)(param_1 + 0xf8) == 8)) && (*(int *)(param_1 + 0xfc) == 0)) {
          *(undefined8 *)(param_1 + 0xa8) = 0;
          *(undefined8 *)(param_1 + 0xb0) = 0;
          *(undefined8 *)(param_1 + 0xb8) = 0;
          if (0 < param_12) {
            param_12 = -param_12;
          }
          uVar3 = FUN_18073d230(param_1 + 0x78,param_10,8,param_12,CONCAT44(uVar16,param_13),
                                param_14,&UNK_180772ca4,0x58);
          uVar5 = (ulonglong)uVar3;
          if (uVar3 == 0) {
            *(undefined4 *)(param_1 + 0xd0) = 8;
          }
        }
        *(undefined4 *)(param_1 + 0x10140) = 0;
        if ((int)uVar5 == 0) {
          if (param_15 != 0) {
            *(undefined4 *)(param_1 + 0x10108) = 1;
            uVar6 = func_0x000180739cf0();
            *(undefined8 *)(param_1 + 0x10138) = uVar6;
            iVar2 = FUN_180738170(param_15,auStack_38,0xc,param_1 + 0x10128,uVar6,param_16);
            *(int *)(param_1 + 0x10140) = iVar2;
            iVar4 = (**(code **)(param_1 + 0x10))
                              (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),
                               auStack_38,iVar2);
            if (iVar4 != iVar2) {
              return 0xffffffff;
            }
          }
          *(undefined4 *)(param_1 + 0x70) = 1;
        }
      }
    }
    return uVar5;
  }
  return 0xffffff9a;
}

