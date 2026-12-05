
ulonglong FUN_18015f030(longlong param_1,undefined *param_2,longlong param_3,undefined8 param_4,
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
  void *pvVar7;
  undefined4 uVar8;
  longlong lVar9;
  ulonglong uVar10;
  longlong lVar11;
  undefined *puVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  undefined *puVar16;
  undefined8 in_stack_ffffffffffffffa8;
  undefined4 uVar17;
  undefined1 local_38 [16];
  
  uVar17 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
  if (param_1 == 0) {
    return 0xffffff9a;
  }
  if ((param_9 & 0xfffffff7) == 0) {
    if ((*(int *)(param_1 + 0x70) != 1) || (uVar5 = FUN_18015e970(), (int)uVar5 == 0)) {
      puVar16 = &DAT_180204bc0;
      if (param_2 != (undefined *)0x0) {
        puVar16 = param_2;
      }
      uVar13 = 0;
      uVar5 = uVar13;
      if (param_8 != (undefined1 *)0x0) {
        uVar5 = 0xffffffffffffffff;
        do {
          uVar5 = uVar5 + 1;
        } while (param_8[uVar5] != '\0');
      }
      uVar10 = 0xffffffffffffffff;
      do {
        uVar10 = uVar10 + 1;
      } while (puVar16[uVar10] != '\0');
      if (param_3 == 0) {
        *(undefined4 *)(param_1 + 0x10100) = 0;
      }
      else {
        iVar2 = *(int *)(param_3 + 0x18);
        if (iVar2 == 0) {
          iVar2 = FUN_18015e420(param_3);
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
      if (param_15 != uVar13) {
        *(uint *)(param_1 + 0xf4) = *(uint *)(param_1 + 0xf4) | 1;
      }
      *(ulonglong *)(param_1 + 0x10104) = uVar13;
      *(uint *)(param_1 + 0xf8) = param_9;
      *(ulonglong *)(param_1 + 0xd0) = uVar13;
      *(undefined4 *)(param_1 + 0xfc) = param_11;
      uVar6 = FUN_180163c20(param_1,*(undefined8 *)(param_1 + 0x58));
      uVar15 = (ulonglong)param_7;
      *(undefined8 *)(param_1 + 0xd8) = uVar6;
      *(undefined4 *)(param_1 + 0xf0) = 0x20;
      iVar2 = (int)uVar5 + 0x2e + (int)uVar10 + param_7;
      *(int *)(param_1 + 0xec) = iVar2;
      pvVar7 = malloc((ulonglong)(iVar2 + 0x20));
      lVar11 = 4;
      *(void **)(param_1 + 0xe0) = pvVar7;
      *(uint *)(param_1 + 0xe8) = param_7;
      FUN_18015e7b0(pvVar7,0x2014b50,4);
      iVar2 = 2;
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + lVar11,param_17,2);
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 6,iVar2 + 0x12);
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 8,*(undefined4 *)(param_1 + 0xf4));
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 10,*(undefined4 *)(param_1 + 0xf8));
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0xc,*(undefined4 *)(param_1 + 0x10100),4);
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0x10,0);
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0x14,0);
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0x18,0);
      uVar13 = uVar10 & 0xffffffff;
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0x1c,uVar10 & 0xffffffff,2);
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0x1e,uVar15);
      uVar14 = uVar5 & 0xffffffff;
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0x20,uVar5 & 0xffffffff);
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0x22,0);
      lVar11 = *(longlong *)(param_1 + 0xe0) + 0x24;
      if (param_3 == 0) {
        FUN_18015e7b0(lVar11,0);
        uVar8 = 0;
      }
      else {
        FUN_18015e7b0(lVar11,*(undefined4 *)(param_3 + 0x1c));
        uVar8 = *(undefined4 *)(param_3 + 0x20);
      }
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0x26,uVar8,4);
      lVar11 = 0xffffffff;
      if (*(ulonglong *)(param_1 + 0xd8) < 0xffffffff) {
        lVar11 = (ulonglong)*(uint *)(param_1 + 0xd8) - *(longlong *)(param_1 + 0x10150);
      }
      FUN_18015e7b0(*(longlong *)(param_1 + 0xe0) + 0x2a,lVar11);
      if ((int)uVar10 != 0) {
        lVar11 = 0;
        puVar12 = puVar16;
        uVar10 = uVar13;
        do {
          lVar11 = lVar11 + 1;
          *(undefined *)(*(longlong *)(param_1 + 0xe0) + 0x2d + lVar11) = *puVar12;
          puVar12 = puVar12 + 1;
          uVar10 = uVar10 - 1;
        } while (uVar10 != 0);
      }
      lVar11 = 0;
      lVar9 = lVar11;
      uVar10 = uVar15;
      if (param_7 != 0) {
        do {
          uVar1 = *param_6;
          param_6 = param_6 + 1;
          *(undefined1 *)(*(longlong *)(param_1 + 0xe0) + uVar13 + 0x2d + lVar9 + 1) = uVar1;
          uVar10 = uVar10 - 1;
          lVar9 = lVar9 + 1;
        } while (uVar10 != 0);
      }
      if ((int)uVar5 != 0) {
        do {
          uVar1 = *param_8;
          lVar11 = lVar11 + 1;
          param_8 = param_8 + 1;
          *(undefined1 *)(uVar15 + uVar13 + *(longlong *)(param_1 + 0xe0) + 0x2d + lVar11) = uVar1;
          uVar14 = uVar14 - 1;
        } while (uVar14 != 0);
      }
      if (*(longlong *)(param_1 + 0xe0) == 0) {
        uVar5 = 0xffffff98;
      }
      else {
        *(undefined4 *)(param_1 + 0x1010c) = param_19;
        *(undefined8 *)(param_1 + 0x10118) = 0;
        *(undefined8 *)(param_1 + 0x10120) = 0;
        *(undefined8 *)(param_1 + 0x10110) = 0;
        uVar3 = FUN_18015d850(param_1,puVar16,param_5,param_4);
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
          uVar3 = FUN_180162cd0(param_1 + 0x78,param_10,8,param_12,CONCAT44(uVar17,param_13),
                                param_14,"1.2.11",0x58);
          uVar5 = (ulonglong)uVar3;
          if (uVar3 == 0) {
            *(undefined4 *)(param_1 + 0xd0) = 8;
          }
        }
        *(undefined4 *)(param_1 + 0x10140) = 0;
        if ((int)uVar5 == 0) {
          if (param_15 != 0) {
            *(undefined4 *)(param_1 + 0x10108) = 1;
            uVar6 = FUN_1801615a0();
            *(undefined8 *)(param_1 + 0x10138) = uVar6;
            iVar2 = FUN_18015dd60(param_15,local_38,0xc,param_1 + 0x10128,uVar6,param_16);
            *(int *)(param_1 + 0x10140) = iVar2;
            iVar4 = (**(code **)(param_1 + 0x10))
                              (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),
                               local_38,iVar2);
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

