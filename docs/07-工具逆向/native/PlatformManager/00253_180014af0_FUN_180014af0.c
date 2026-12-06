
void FUN_180014af0(longlong param_1)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined1 auVar9 [16];
  undefined8 uVar10;
  ulonglong uVar11;
  longlong *unaff_RBP;
  ulonglong unaff_RSI;
  longlong *plVar12;
  longlong unaff_R15;
  bool bVar13;
  
  if ((param_1 != 0) && (*(longlong *)(param_1 + 0x80) != 0)) {
    func_0x00018074608e();
  }
  uVar11 = 0;
  uVar10 = func_0x000180020fc8(param_1,0,0x88);
  auVar1._8_8_ = 0;
  auVar1._0_8_ = uVar11;
  auVar3._8_8_ = uVar11;
  auVar3._0_8_ = uVar10;
  param_1 = param_1 + -1;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = SUB168(auVar3 / auVar1,0);
  auVar7._8_8_ = 0;
  auVar7._0_8_ = unaff_RSI;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = SUB168(auVar4 * auVar7,0);
  auVar8._8_8_ = 0;
  auVar8._0_8_ = unaff_RSI;
  func_0x000180017a4b(param_1,SUB168(auVar5 * auVar8,8));
  func_0x000180017a16();
  param_1 = param_1 + -1;
  uVar11 = func_0x000180017867();
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar11;
  auVar9._8_8_ = 0;
  auVar9._0_8_ = unaff_RSI;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar6 * auVar9,8);
  if ((POPCOUNT(param_1 - 2U & 0xff) & 1U) != 0) {
    return;
  }
  plVar12 = (longlong *)(*(longlong *)unaff_RBP[8] + -0x29b0);
  unaff_RBP[4] = (longlong)plVar12;
  if ((short)unaff_RBP[0xf] < SUB162((auVar6 * auVar9) / auVar2,0)) {
    *(int *)(unaff_RBP + 0x10) = *(int *)((longlong)unaff_RBP + 100) + -5;
    *(longlong *)(unaff_RBP[0x18] + -0x613f) = unaff_RBP[4];
  }
  else {
    plVar12 = unaff_RBP + 0x19;
    unaff_R15 = 0xc9e4;
    *(short *)((longlong)unaff_RBP + 0x7c) = -(-0x361c - *(short *)((longlong)unaff_RBP + 0x7c));
    unaff_RBP[10] = (longlong)plVar12;
    if (*(short *)((longlong)unaff_RBP + 0x7c) < 0x5afe) {
      *(int *)(unaff_RBP + 0x10) = *(int *)((longlong)unaff_RBP + 100) + 6;
      plVar12 = (longlong *)unaff_RBP[10];
      unaff_R15 = *plVar12 + -0x5aa0;
      unaff_RBP[1] = unaff_RBP[0x18];
      *unaff_RBP = unaff_R15;
      if (0xde8 < *(short *)((longlong)unaff_RBP + 0x7c)) {
        bVar13 = *(ulonglong *)*unaff_RBP < *(ulonglong *)(unaff_RBP[1] + -0x613f);
        *(undefined1 *)(unaff_RBP + 0x21) = 0;
        plVar12 = (longlong *)CONCAT71((int7)((ulonglong)plVar12 >> 8),bVar13);
        *(bool *)(unaff_RBP + 0x21) = bVar13;
        goto code_r0x000180017937;
      }
    }
    *(undefined2 *)((longlong)unaff_RBP + 0x7c) = 0x144d;
    *(undefined4 *)(unaff_RBP + 0x10) = 10;
  }
code_r0x000180017937:
  do {
    uVar11 = (ulonglong)*(uint *)(unaff_RBP + 0x10);
    unaff_RBP[0xd] = uVar11;
    *(uint *)((longlong)unaff_RBP + 100) = *(uint *)(unaff_RBP + 0x10);
    unaff_RBP[0xb] = uVar11 - 0x10;
  } while (0xf < uVar11 && uVar11 - 0x10 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018001796b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180018278 + *(int *)(&UNK_180018278 + unaff_RBP[0xd] * 4)))
            (unaff_RBP[0xd],&UNK_180018278 + *(int *)(&UNK_180018278 + unaff_RBP[0xd] * 4),plVar12,
             unaff_R15);
  return;
}

