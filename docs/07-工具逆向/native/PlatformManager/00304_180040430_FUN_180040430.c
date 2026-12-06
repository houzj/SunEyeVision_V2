
void FUN_180040430(undefined8 param_1,undefined8 param_2,longlong param_3,longlong param_4)

{
  short sVar1;
  longlong lVar2;
  longlong lVar3;
  ulonglong uVar4;
  short sVar5;
  undefined1 *puVar6;
  longlong *unaff_RBP;
  longlong in_R10;
  longlong in_R11;
  byte in_ZF;
  undefined1 uVar7;
  
  uVar7 = (in_ZF & 1) != 0;
  do {
    func_0x00018006c679();
    sVar5 = (short)param_2;
    if (!(bool)uVar7) {
      sVar1 = func_0x0001cd8f4914();
      out(sVar5,(char)sVar1);
      *(short *)((longlong)unaff_RBP + -0x12) = (short)param_4 - (sVar5 + -0x3d70);
      unaff_RBP[-7] = param_3;
      puVar6 = (undefined1 *)register0x00000020;
      if (sVar1 <= *(short *)((longlong)unaff_RBP + -0x12)) goto code_r0x000180040652;
      unaff_RBP[7] = -(-0x5b5d - (*(longlong *)(*(longlong *)unaff_RBP[-7] + -0x6693) + 4));
      *(int *)(unaff_RBP + -2) = *(int *)((longlong)unaff_RBP + -0x24) + 3;
      break;
    }
    LOCK();
    lVar2 = *(longlong *)(param_4 + 0x19);
    *(longlong *)(param_4 + 0x19) = param_3;
    UNLOCK();
    in_R10 = in_R10 - *(longlong *)(in_R11 + 0x1b);
    uVar7 = in_R10 == 0;
    func_0x000180040518();
    param_3 = lVar2;
  } while (!(bool)uVar7);
  goto code_r0x000180040461;
  while (unaff_RBP[-0xb] = (longlong)unaff_RBP, puVar6 = puVar6 + lVar2,
        0xbef < *(short *)((longlong)unaff_RBP + -0x12)) {
code_r0x000180040652:
    *(short *)((longlong)unaff_RBP + -0x12) = *(short *)((longlong)unaff_RBP + -0x12) + 0x5253;
    *(undefined2 *)((longlong)unaff_RBP + -0x62) = 0x3a82;
    unaff_RBP[-0xe] = unaff_RBP[4] + -0x63c0;
    *(undefined **)(puVar6 + -8) = &UNK_180040687;
    lVar2 = FUN_180746640();
    lVar2 = -lVar2;
    unaff_RBP[-0xf] = (longlong)puVar6 + lVar2;
    if (*(short *)((longlong)unaff_RBP + -0x62) <= *(short *)((longlong)unaff_RBP + -0x12)) {
      *unaff_RBP = unaff_RBP[-0xf] + 0x6693;
      unaff_RBP[-0x10] = 0x11d7f23a9fea97df;
      *(undefined **)(puVar6 + lVar2 + -8) = &UNK_18004074b;
      lVar3 = FUN_180746640(0x10);
      unaff_RBP[8] = (longlong)(puVar6 + (lVar2 - lVar3) + 0x183b);
      *(int *)(unaff_RBP + -2) = *(int *)((longlong)unaff_RBP + -0x24) + -1;
      *(longlong *)unaff_RBP[-0xf] = unaff_RBP[-0xe];
      goto code_r0x000180040461;
    }
    *(short *)((longlong)unaff_RBP + -0x12) = *(short *)((longlong)unaff_RBP + -0x12) + 0xb47;
    unaff_RBP[-0xc] = (longlong)unaff_RBP;
    if (*(short *)((longlong)unaff_RBP + -0x12) < 0x5945) {
      *(int *)(unaff_RBP + -2) = *(int *)((longlong)unaff_RBP + -0x24) + -1;
      lVar3 = *(longlong *)(unaff_RBP[-0xc] + 8);
      *(undefined **)(puVar6 + lVar2 + -0x28) = &UNK_18004061e;
      FUN_180007480(lVar3 + -0x14ca);
      goto code_r0x000180040461;
    }
  }
  *(int *)(unaff_RBP + -2) = *(int *)((longlong)unaff_RBP + -0x24) + -1;
  unaff_RBP[6] = *(longlong *)(unaff_RBP[-0xb] + 0x38) + -0x1980;
code_r0x000180040461:
  do {
    uVar4 = (ulonglong)*(uint *)(unaff_RBP + -2);
    unaff_RBP[-4] = uVar4;
    *(uint *)((longlong)unaff_RBP + -0x24) = *(uint *)(unaff_RBP + -2);
    unaff_RBP[-6] = uVar4 - 6;
  } while (5 < uVar4 && uVar4 - 6 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180040492. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800407bc + *(int *)(&UNK_1800407bc + unaff_RBP[-4] * 4)))
            (unaff_RBP[-4],&UNK_1800407bc + *(int *)(&UNK_1800407bc + unaff_RBP[-4] * 4));
  return;
}

