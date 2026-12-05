
/* WARNING: Instruction at (ram,0x0001802c64d1) overlaps instruction at (ram,0x0001802c64cf)
    */
/* WARNING: Removing unreachable block (ram,0x0001802c64d8) */
/* WARNING: Removing unreachable block (ram,0x0001802c64d1) */
/* WARNING: Removing unreachable block (ram,0x0001802c6534) */

void FUN_1802c64c0(undefined8 param_1,longlong param_2,ulonglong param_3)

{
  uint uVar1;
  int iVar2;
  undefined1 *puVar3;
  short sVar4;
  undefined4 uVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  ulonglong uVar10;
  longlong unaff_RBP;
  longlong *plVar11;
  
  sVar4 = func_0x000180385ca4();
code_r0x0001802c669b:
  *(int *)(param_2 + 0x110) = (int)param_3;
  if (sVar4 <= *(short *)(unaff_RBP + 0x160)) {
    *(short *)(unaff_RBP + 0x164) = -(-0x58f8 - *(short *)(unaff_RBP + 0x164));
    *(longlong *)(unaff_RBP + 0xf8) = unaff_RBP + 0x180;
    if (*(short *)(unaff_RBP + 0x164) < 0x530b) {
      *(short *)(unaff_RBP + 0x164) = -(-0x5730 - *(short *)(unaff_RBP + 0x164));
      *(int *)(unaff_RBP + 0xf4) = *(int *)(*(longlong *)(unaff_RBP + 0xf8) + 0x68) + -0x7f75;
      if (0x7fdb < *(short *)(unaff_RBP + 0x164)) goto code_r0x0001802c6dac;
      *(undefined8 *)(unaff_RBP + 0x80) = *(undefined8 *)(unaff_RBP + 0x280);
      if (*(short *)(unaff_RBP + 0x164) < 0x18b1) goto code_r0x0001802c7d9b;
      *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + -9;
      *(undefined4 *)(*(longlong *)(unaff_RBP + 0x80) + -0x2f66) = *(undefined4 *)(unaff_RBP + 0xf4)
      ;
    }
    else if (*(short *)(unaff_RBP + 0x16e) < 0x296c) {
      *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + -0x13;
      uVar7 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x248) + -0x533c);
      *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1802c78a7;
      FUN_1802224e0(uVar7);
    }
    else {
      *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + -0xd;
      *(short *)(unaff_RBP + 0x16c) = -(-0x6fda - *(short *)(unaff_RBP + 0x16c));
      *(longlong *)(unaff_RBP + 0x38) = unaff_RBP + 0x248;
      puVar3 = (undefined1 *)register0x00000020;
      if (0x5385 < *(short *)(unaff_RBP + 0x16c)) {
code_r0x0001802c6abf:
        register0x00000020 = (BADSPACEBASE *)puVar3;
        *(short *)(unaff_RBP + 0x16c) = *(short *)(unaff_RBP + 0x16c) + 0x74cf;
        *(longlong *)(unaff_RBP + 0xd8) = unaff_RBP + 0x278;
        if (0x772e < *(short *)(unaff_RBP + 0x16c)) {
          do {
            *(longlong *)(unaff_RBP + -0x28) = *(longlong *)(unaff_RBP + 0x280) + -0x2f66;
            if (*(short *)(unaff_RBP + 0x162) < 0x6c88) {
              uVar5 = **(undefined4 **)(unaff_RBP + -0x28);
              *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1802c759a;
              uVar7 = FUN_180221470(uVar5);
              *(undefined8 *)(unaff_RBP + 0xa0) = uVar7;
              *(int *)(unaff_RBP + 0x4c) = *(int *)(unaff_RBP + 0x14c) + 0xd;
              if (0x9c8 < *(short *)(unaff_RBP + 0x162)) goto code_r0x0001802c7a4c;
              *(undefined4 *)(unaff_RBP + 0x170) = *(undefined4 *)(unaff_RBP + 0x4c);
              *(short *)(unaff_RBP + 0x162) = *(short *)(unaff_RBP + 0x162) + 0x192b;
              *(longlong *)(unaff_RBP + 0x98) = unaff_RBP + 0x1a0;
              if (*(short *)(unaff_RBP + 0x162) < 0x1ff8) {
                *(short *)(unaff_RBP + 0x17e) = *(short *)(unaff_RBP + 0x17e) + 0x7a4b;
                *(longlong *)(unaff_RBP + 0x78) = *(longlong *)(unaff_RBP + 0x1c0) + -0x595c;
                if (*(short *)(unaff_RBP + 0x17e) < 0x1ddd) {
                  iVar2 = **(int **)(unaff_RBP + 0x78);
                  *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + 0x17;
                  *(int *)(unaff_RBP + 0x2c8) = iVar2 + 0x66e;
                }
                else {
code_r0x0001802c792f:
                  *(longlong *)(unaff_RBP + 0x40) = unaff_RBP + 0x180;
                  if (0x79a8 < *(short *)(unaff_RBP + 0x160)) goto code_r0x0001802c750e;
                  lVar6 = *(longlong *)
                           (*(longlong *)(*(longlong *)(unaff_RBP + 0x40) + 200) + -0x533c);
                  *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + -0x11;
                  *(longlong *)(unaff_RBP + 0x250) = lVar6 + 0x7ce2;
                }
              }
              else {
                **(longlong **)(unaff_RBP + 0x98) = *(longlong *)(unaff_RBP + 0xa0) + 0x3090;
              }
              goto code_r0x0001802c6548;
            }
            *(int *)(unaff_RBP + 0x108) = *(int *)(unaff_RBP + 0x14c) + 10;
            *(longlong *)(unaff_RBP + 0x100) = unaff_RBP + 0x1a0;
            if (0x6bf1 < *(short *)(unaff_RBP + 0x162)) {
              *(int *)(unaff_RBP + -0x5c) = *(int *)(unaff_RBP + 0x14c) + 0xc;
              *(undefined8 *)(unaff_RBP + -0x68) = *(undefined8 *)(unaff_RBP + 0x2a0);
              if (*(short *)(unaff_RBP + 0x15e) < 0x10de) {
code_r0x0001802c7a4c:
                *(int *)(unaff_RBP + 0xcc) = *(int *)(unaff_RBP + 0x14c) + 10;
                if (*(short *)(unaff_RBP + 0x16a) < 0xf3d) goto code_r0x0001802c792f;
                *(undefined4 *)(unaff_RBP + 0x170) = *(undefined4 *)(unaff_RBP + 0xcc);
                uVar1 = *(uint *)(*(longlong *)(unaff_RBP + 0x280) + -0x2f66);
                *(undefined1 *)(unaff_RBP + 0x1c8) = 0;
                *(bool *)(unaff_RBP + 0x1c8) = 0x100 < uVar1;
              }
              else {
                *(undefined4 *)(unaff_RBP + 0x170) = *(undefined4 *)(unaff_RBP + -0x5c);
                *(longlong *)(unaff_RBP + 0x228) =
                     *(longlong *)(*(longlong *)(unaff_RBP + -0x68) + -0x3670) + 0x5a29;
              }
              goto code_r0x0001802c6548;
            }
            uVar1 = *(uint *)(unaff_RBP + 0x108);
            *(uint *)(unaff_RBP + 0x170) = uVar1;
            lVar6 = **(longlong **)(unaff_RBP + 0x100);
            *(undefined8 *)(unaff_RBP + 0xb0) = *(undefined8 *)(unaff_RBP + 0x248);
            *(longlong *)(unaff_RBP + 0xa8) = lVar6 + -0x3090;
            if (*(short *)(unaff_RBP + 0x162) < 0xb22) goto code_r0x0001802c6713;
            plVar11 = (longlong *)(*(longlong *)(unaff_RBP + 0xb0) + -0x533c);
            *plVar11 = *(longlong *)(unaff_RBP + 0xa8);
            lVar6 = *plVar11;
            *(longlong *)(unaff_RBP + -0x38) = unaff_RBP + 0x1d8;
            *(longlong *)(unaff_RBP + -0x40) = lVar6 + 0x5ed4;
            if (*(short *)(unaff_RBP + 0x162) < 0x4fd3) {
              **(undefined8 **)(unaff_RBP + -0x38) = *(undefined8 *)(unaff_RBP + -0x40);
              goto code_r0x0001802c6548;
            }
          } while( true );
        }
        lVar6 = **(longlong **)(unaff_RBP + 0xd8);
        lVar8 = *(longlong *)(unaff_RBP + 0x180);
        *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + -2;
        *(longlong *)(unaff_RBP + 0xd0) = *(longlong *)(unaff_RBP + 600) + -0x4aab;
        *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1802c68f0;
        uVar5 = FUN_1803f0490(lVar6 + -0x5f8d,lVar8 + -0x3f70);
        **(undefined4 **)(unaff_RBP + 0xd0) = uVar5;
        goto code_r0x0001802c6548;
      }
      *(longlong *)(unaff_RBP + 0x278) =
           -(-0x5f8d - (*(longlong *)(**(longlong **)(unaff_RBP + 0x38) + -0x533c) + 8));
    }
  }
  goto code_r0x0001802c6548;
code_r0x0001802c6713:
  *(undefined4 *)(unaff_RBP + 0x10c) = *(undefined4 *)(unaff_RBP + 0x1b4);
  if (*(short *)(unaff_RBP + 0x164) < 0x28bb) goto code_r0x0001802c7bed;
  *(undefined2 *)(unaff_RBP + -6) = 0x1fd8;
  *(undefined2 *)(unaff_RBP + -8) = 0;
  *(undefined **)((longlong)register0x00000020 + -8) = &UNK_1802c73c7;
  lVar6 = FUN_180746640(0x10,uVar1 & 0xffff0000,0x10);
  lVar6 = -lVar6;
  *(short *)(unaff_RBP + 0x164) =
       *(short *)(unaff_RBP + 0x164) - (*(short *)(unaff_RBP + -8) + -0x4deb);
  *(longlong *)(unaff_RBP + -0x10) = (longlong)register0x00000020 + lVar6;
  puVar3 = (undefined1 *)((longlong)register0x00000020 + lVar6);
  if (*(short *)(unaff_RBP + 0x164) < *(short *)(unaff_RBP + -6)) {
    *(longlong *)(unaff_RBP + 0x2a0) = *(longlong *)(unaff_RBP + -0x10) + 0x3670;
    *(undefined8 *)(unaff_RBP + -0x78) = 0;
    *(undefined8 *)(unaff_RBP + -0x80) = 0x10;
    *(undefined **)((longlong)register0x00000020 + lVar6 + -8) = &UNK_1802c7aaa;
    lVar8 = FUN_180746640();
    lVar8 = -lVar8;
    *(undefined1 **)(unaff_RBP + 0x2d8) =
         (undefined1 *)((longlong)register0x00000020 + lVar8 + lVar6 + 0x173b);
    *(undefined **)((longlong)register0x00000020 + lVar8 + lVar6 + -8) = &UNK_1802c7acf;
    lVar9 = FUN_180746640();
    *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + 10;
    *(undefined1 **)(unaff_RBP + 0x280) =
         (undefined1 *)
         ((longlong)register0x00000020 +
         (((lVar8 + lVar6) - lVar9) - (*(longlong *)(unaff_RBP + -0x78) + -0x2f66)));
    goto code_r0x0001802c6548;
  }
  goto code_r0x0001802c6abf;
code_r0x0001802c7bed:
  *(int *)(unaff_RBP + -0x2c) = *(int *)(unaff_RBP + 0x14c) + -9;
  *(int *)(unaff_RBP + -0x30) = *(int *)(unaff_RBP + 0x10c) + -0x51a7;
  if (*(short *)(unaff_RBP + 0x164) < 0x362) {
    *(undefined4 *)(unaff_RBP + 0x170) = *(undefined4 *)(unaff_RBP + -0x2c);
    *(undefined4 *)(*(longlong *)(unaff_RBP + 0x2d8) + -0x173b) = *(undefined4 *)(unaff_RBP + -0x30)
    ;
    goto code_r0x0001802c6548;
  }
  if (0x2c20 < *(short *)(unaff_RBP + 0x16a)) {
    if ((*(byte *)(unaff_RBP + 0x1c8) & 1) == 0) {
      *(undefined2 *)(unaff_RBP + 0x166) = 0x2201;
      *(undefined4 *)(unaff_RBP + 0x170) = 0x29;
    }
    else {
      *(undefined2 *)(unaff_RBP + 0x15c) = 0x5766;
      *(undefined4 *)(unaff_RBP + 0x170) = 0x22;
    }
code_r0x0001802c6548:
    do {
      uVar10 = (ulonglong)*(uint *)(unaff_RBP + 0x170);
      *(ulonglong *)(unaff_RBP + 0x150) = uVar10;
      *(uint *)(unaff_RBP + 0x14c) = *(uint *)(unaff_RBP + 0x170);
      *(ulonglong *)(unaff_RBP + 0x140) = uVar10 - 0x2c;
    } while (0x2b < uVar10 && uVar10 - 0x2c != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802c6588. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_1802c7dc8 + *(int *)(&UNK_1802c7dc8 + *(longlong *)(unaff_RBP + 0x150) * 4)))
              (*(longlong *)(unaff_RBP + 0x150),
               &UNK_1802c7dc8 + *(int *)(&UNK_1802c7dc8 + *(longlong *)(unaff_RBP + 0x150) * 4));
    return;
  }
  if (*(short *)(unaff_RBP + 0x164) < 0x7ae) {
    *(longlong *)(*(longlong *)(unaff_RBP + 0x2a0) + -0x3670) =
         *(longlong *)(unaff_RBP + 0x2b0) + -0x1fc;
    *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + -1;
    goto code_r0x0001802c6548;
  }
code_r0x0001802c6dac:
  *(short *)(unaff_RBP + 0x160) = -(-0x78a5 - *(short *)(unaff_RBP + 0x160));
  *(int *)(unaff_RBP + 100) = *(int *)(unaff_RBP + 0x14c) + 0x22;
  *(longlong *)(unaff_RBP + 0x58) = unaff_RBP + 0x180;
  if (*(short *)(unaff_RBP + 0x160) < 0x7d1d) {
    *(undefined4 *)(unaff_RBP + 0x170) = *(undefined4 *)(unaff_RBP + 100);
    *(longlong *)(unaff_RBP + 0x298) =
         *(longlong *)(*(longlong *)(*(longlong *)(unaff_RBP + 0x58) + 200) + -0x533c) + 0x5812;
    goto code_r0x0001802c6548;
  }
  *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + -0x15;
  *(short *)(unaff_RBP + 0x15c) = -(-0x75e - *(short *)(unaff_RBP + 0x15c));
  *(undefined8 *)(unaff_RBP + -0x48) = *(undefined8 *)(unaff_RBP + 600);
  if (*(short *)(unaff_RBP + 0x15c) < 0x62d1) {
    *(undefined4 *)(*(longlong *)(unaff_RBP + -0x48) + -0x4aab) = 2;
    goto code_r0x0001802c6548;
  }
code_r0x0001802c7d9b:
  *(longlong *)(unaff_RBP + 0x110) = unaff_RBP + 0x2d8;
  if (0x3d1 < *(short *)(unaff_RBP + 0x160)) {
    lVar6 = **(longlong **)(unaff_RBP + 0x110);
    *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + 4;
    *(int *)(unaff_RBP + 0x1ec) = *(int *)(lVar6 + -0x173b) + 0x2935;
    goto code_r0x0001802c6548;
  }
  while( true ) {
    *(longlong *)(unaff_RBP + 0xe8) = unaff_RBP + 0x298;
    if (0xf91 < *(short *)(unaff_RBP + 0x160)) {
      *(undefined4 *)(unaff_RBP + 0x170) = 0x18;
      *(undefined2 *)(unaff_RBP + 0x16e) = 0x582;
      goto code_r0x0001802c6548;
    }
    *(undefined8 *)(unaff_RBP + 0x118) = **(undefined8 **)(unaff_RBP + 0xe8);
    if (*(short *)(unaff_RBP + 0x160) < 0x308e) break;
    if ((*(short *)(unaff_RBP + 0x16c) < 0x7b51) &&
       (*(longlong *)(unaff_RBP + -0x20) = unaff_RBP + 0x2a0, 0x3a16 < *(short *)(unaff_RBP + 0x16c)
       )) {
      lVar6 = **(longlong **)(unaff_RBP + -0x20);
      *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + 0xb;
      *(longlong *)(unaff_RBP + 0x180) = *(longlong *)(lVar6 + -0x3670) + 0x3f70;
      goto code_r0x0001802c6548;
    }
code_r0x0001802c750e:
    *(short *)(unaff_RBP + 0x164) = *(short *)(unaff_RBP + 0x164) + 0x170a;
    *(undefined8 *)(unaff_RBP + -0x18) = *(undefined8 *)(unaff_RBP + 0x2a0);
    if (*(short *)(unaff_RBP + 0x164) < 0x40c8) {
      lVar6 = *(longlong *)(*(longlong *)(unaff_RBP + -0x18) + -0x3670);
      *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + -0x20;
      *(undefined1 *)(unaff_RBP + 0x1a8) = 0;
      *(bool *)(unaff_RBP + 0x1a8) = lVar6 == *(longlong *)(unaff_RBP + 0x2c0) + -0x1a95;
      goto code_r0x0001802c6548;
    }
  }
  sVar4 = 0x641c;
  param_2 = *(longlong *)(unaff_RBP + 0x118) + -0x580a;
  param_3 = (ulonglong)(*(int *)(unaff_RBP + 0x1ec) - 0x2935);
  *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + -0xc;
  goto code_r0x0001802c669b;
}

