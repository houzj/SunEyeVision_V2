
void FUN_18026e7d0(int param_1,ulonglong param_2)

{
  undefined4 uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined1 auVar10 [16];
  int iVar11;
  undefined8 uVar12;
  ulonglong uVar13;
  longlong *unaff_RBP;
  ulonglong unaff_RSI;
  undefined *puVar14;
  
  puVar14 = &UNK_18026e7da;
  uVar12 = func_0x00018033283c();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar6._8_8_ = param_2;
  auVar6._0_8_ = uVar12;
  auVar9._8_8_ = 0;
  auVar9._0_8_ = SUB168(auVar6 / auVar2,0);
  auVar10._8_8_ = 0;
  auVar10._0_8_ = unaff_RSI;
  auVar9 = auVar9 * auVar10;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = auVar9._8_8_;
  uVar13 = SUB168(auVar9 % auVar3,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar13;
  auVar7._8_8_ = uVar13;
  auVar7._0_8_ = SUB168(auVar9 / auVar3,0);
  uVar13 = SUB168(auVar7 % auVar4,0);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar13;
  auVar8._8_8_ = uVar13;
  auVar8._0_8_ = SUB168(auVar7 / auVar4,0);
  *(short *)((longlong)unaff_RBP + 0xea) = SUB162(auVar8 % auVar5,0) + 0x923;
  *(int *)(unaff_RBP + -0x10) = *(int *)((longlong)unaff_RBP + 0x194) + param_1 + -0x2d24;
  if (*(short *)((longlong)unaff_RBP + 0xea) <
      (short)CONCAT71(SUB167(auVar8 / auVar5,1),SUB161(auVar8 / auVar5,0) + -0x3d)) {
    *(int *)(unaff_RBP + 0x20) = *(int *)((longlong)unaff_RBP + 0xdc) + -0xb;
    *(int *)(unaff_RBP[0x22] + -0x182f) = (int)unaff_RBP[-0x10];
  }
  else {
    *(int *)(unaff_RBP + 0x20) = *(int *)((longlong)unaff_RBP + 0xdc) + 0x13;
    unaff_RBP[0xe] = unaff_RBP[0x34] + -0x2cbe;
    unaff_RBP[0xd] = unaff_RBP[0x24] + -0x26c2;
    if (*(short *)((longlong)unaff_RBP + 0xf4) < 0x5c89) {
      unaff_RBP[0xc] = unaff_RBP[0x28] + -0x1cf0;
      *(int *)((longlong)unaff_RBP + 0x5c) = (int)unaff_RBP[0x30] + -0x3ef5;
      if (*(short *)((longlong)unaff_RBP + 0xf4) < 0x38cd) {
        uVar12 = *(undefined8 *)unaff_RBP[0xe];
        uVar1 = *(undefined4 *)unaff_RBP[0xd];
        *(undefined4 *)(unaff_RBP + 0xb) = 0;
        iVar11 = FUN_1802696b0(uVar1,7,3,1,uVar12,unaff_RBP[0xc],
                               *(undefined4 *)((longlong)unaff_RBP + 0x5c),unaff_RBP[0x31] + -0x3674
                               ,(ulonglong)puVar14 & 0xffffffff00000000);
        *(int *)((longlong)unaff_RBP + 0x14c) = iVar11 + 0x2c66;
        goto code_r0x00018026d691;
      }
    }
    else {
      *(int *)((longlong)unaff_RBP + -0x44) = *(int *)((longlong)unaff_RBP + 0xdc) + -7;
      unaff_RBP[-10] = (longlong)(unaff_RBP + 0x22);
      if (*(short *)((longlong)unaff_RBP + 0xea) < 0x7b8f) {
        *(undefined4 *)(unaff_RBP + 0x20) = *(undefined4 *)((longlong)unaff_RBP + -0x44);
        *(longlong *)(unaff_RBP[0x34] + -0x2cbe) = *(longlong *)(unaff_RBP[-10] + 0xa0) + -0x399f;
        goto code_r0x00018026d691;
      }
    }
    do {
      do {
        unaff_RBP[1] = (longlong)(unaff_RBP + 0x26);
      } while (0x529 < *(short *)((longlong)unaff_RBP + 0xf4));
      *(int *)(unaff_RBP + 0x20) = *(int *)((longlong)unaff_RBP + 0xdc) + -0x15;
      *unaff_RBP = *(longlong *)unaff_RBP[1] + -0x484b;
    } while (0x4df4 < *(short *)((longlong)unaff_RBP + 0xf4));
    unaff_RBP[0x28] = *(longlong *)*unaff_RBP + 0x1cf0;
  }
code_r0x00018026d691:
  do {
    uVar13 = (ulonglong)*(uint *)(unaff_RBP + 0x20);
    unaff_RBP[0x1c] = uVar13;
    *(uint *)((longlong)unaff_RBP + 0xdc) = *(uint *)(unaff_RBP + 0x20);
    unaff_RBP[0x1a] = uVar13 - 0x1f;
  } while (0x1e < uVar13 && uVar13 - 0x1f != 0);
                    /* WARNING: Could not recover jumptable at 0x00018026d6d1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18026e748 + *(int *)(&UNK_18026e748 + unaff_RBP[0x1c] * 4)))
            (unaff_RBP[0x1c],&UNK_18026e748 + *(int *)(&UNK_18026e748 + unaff_RBP[0x1c] * 4));
  return;
}

