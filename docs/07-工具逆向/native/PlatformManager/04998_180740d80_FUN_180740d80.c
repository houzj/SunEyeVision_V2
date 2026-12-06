
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180740d80(undefined8 param_1,longlong param_2,ulonglong param_3,longlong param_4,
                  int param_5,longlong param_6)

{
  undefined8 *puVar1;
  undefined4 *puVar2;
  int iVar3;
  int iVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  undefined1 auStack_1f8 [32];
  int iStack_1d8;
  ulonglong uStack_1d0;
  longlong lStack_1c8;
  undefined4 uStack_1b8;
  undefined1 uStack_1b4;
  undefined2 uStack_1b3;
  undefined1 uStack_1b1;
  ulonglong uStack_1b0;
  undefined8 uStack_1a8;
  undefined8 uStack_1a0;
  undefined8 uStack_198;
  undefined8 uStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined4 uStack_168;
  undefined4 uStack_158;
  undefined1 auStack_154 [268];
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1f8;
  lStack_1c8 = param_4;
  if (((param_2 != 0) && (param_4 != 0)) && (param_6 != 0)) {
    iStack_1d8 = (uint)param_3 + 0x54;
    if ((param_5 == iStack_1d8) &&
       (((uint)param_3 < 0x55 ||
        (*(longlong *)(((param_3 & 0xffffffff) - 0x54) + param_2) != _UNK_1807765c0)))) {
      uStack_1a0 = 0;
      uStack_198 = 0;
      uStack_190 = 0;
      uStack_188 = 0;
      uStack_180 = 0;
      uStack_178 = 0;
      uStack_170 = 0;
      uStack_168 = 0;
      uVar11 = param_3 & 0xffffffff;
      uVar7 = 0;
      uStack_1b4 = 0x56;
      uStack_1b3 = 0x5644;
      uStack_1b8 = 0x4d4b4948;
      uStack_1b1 = 0x4d;
      uStack_1a8 = 0x1000;
      uStack_1b0 = uVar11;
      if (&stack0x00000000 != (undefined1 *)0x1a4) {
        iVar3 = _time64(0);
        iVar4 = rand();
        srand(iVar3 + iVar4);
        uVar5 = uVar7;
        do {
          iVar3 = rand();
          uVar6 = uVar5 + 1;
          *(char *)((longlong)&uStack_1a8 + uVar5 + 4) =
               (char)iVar3 +
               (((char)(iVar3 / 0x5e) + (char)(iVar3 >> 0x1f)) -
               (char)((longlong)iVar3 * 0xae4c415d >> 0x3f)) * -0x5e + ' ';
          uVar5 = uVar6;
        } while ((longlong)uVar6 < 0x20);
      }
      uStack_158 = 0;
      func_0x000180746610(auStack_154,0,0x104);
      FUN_1807415a0(&uStack_158,param_6,0x10);
      FUN_180741640(&uStack_158,(longlong)&uStack_1a8 + 4,(longlong)&uStack_188 + 4,0x20);
      uStack_1d0 = param_3 & 0xfffff000;
      if (uStack_1d0 != 0) {
        lVar10 = param_4 - param_2;
        lVar8 = (uStack_1d0 - 1 >> 0xc) + 1;
        uVar7 = lVar8 * 0x1000;
        lVar9 = param_2;
        do {
          FUN_1807415a0(&uStack_158,param_6,0x10);
          FUN_180741640(&uStack_158,lVar9,lVar10 + lVar9,0x1000);
          lVar9 = lVar9 + 0x1000;
          lVar8 = lVar8 + -1;
          param_4 = lStack_1c8;
        } while (lVar8 != 0);
      }
      if (uVar7 == uStack_1d0) {
        uVar11 = uVar11 - uVar7;
        if (uVar11 != 0) {
          FUN_1807415a0(&uStack_158,param_6,0x10);
          FUN_180741640(&uStack_158,uVar7 + param_2,param_4 + uVar7,uVar11 & 0xffffffff);
          uVar7 = uVar7 + uVar11;
        }
        *(undefined8 *)(param_4 + uVar7) =
             CONCAT17(uStack_1b1,CONCAT25(uStack_1b3,CONCAT14(uStack_1b4,uStack_1b8)));
        ((undefined8 *)(param_4 + uVar7))[1] = uStack_1b0;
        puVar1 = (undefined8 *)(param_4 + 0x10 + uVar7);
        *puVar1 = uStack_1a8;
        puVar1[1] = uStack_1a0;
        puVar1 = (undefined8 *)(param_4 + 0x20 + uVar7);
        *puVar1 = uStack_198;
        puVar1[1] = uStack_190;
        puVar1 = (undefined8 *)(param_4 + 0x30 + uVar7);
        *puVar1 = uStack_188;
        puVar1[1] = uStack_180;
        puVar2 = (undefined4 *)(param_4 + 0x40 + uVar7);
        *puVar2 = (undefined4)uStack_178;
        puVar2[1] = uStack_178._4_4_;
        puVar2[2] = (undefined4)uStack_170;
        puVar2[3] = uStack_170._4_4_;
        *(undefined4 *)(param_4 + 0x50 + uVar7) = uStack_168;
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1f8);
  return;
}

