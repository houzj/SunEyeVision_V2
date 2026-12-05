
void FUN_18012e020(longlong param_1,undefined8 param_2,int param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  ulonglong uVar3;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  longlong unaff_R13;
  
  uVar3 = func_0x000180134d6a();
  if (unaff_R13 == -0x1f3e) {
    *(int *)(unaff_RBP + 0x50) = *(int *)(unaff_RBP + 0x34) - (param_3 + -5);
    *(int *)(unaff_RBP + 0x78) = (int)uVar3 - (param_3 + -0x2545);
  }
  else {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = uVar3;
    auVar2._8_8_ = 0;
    auVar2._0_8_ = unaff_RSI;
    auVar1 = auVar1 * auVar2;
    *(int *)(unaff_RBP + 0x50) = (int)CONCAT71(auVar1._1_7_,auVar1[0] + cRam00000001e2d25719);
    *(longlong *)(unaff_RBP + 0x90) = auVar1._8_8_ - (param_1 + -0x78f4);
  }
  do {
    uVar3 = (ulonglong)*(uint *)(unaff_RBP + 0x50);
    *(ulonglong *)(unaff_RBP + 0x38) = uVar3;
    *(uint *)(unaff_RBP + 0x34) = *(uint *)(unaff_RBP + 0x50);
    *(ulonglong *)(unaff_RBP + 0x28) = uVar3 - 0xe;
  } while (0xd < uVar3 && uVar3 - 0xe != 0);
                    /* WARNING: Could not recover jumptable at 0x00018012d897. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18012dfdc + *(int *)(&UNK_18012dfdc + *(longlong *)(unaff_RBP + 0x38) * 4)))
            (*(longlong *)(unaff_RBP + 0x38),
             &UNK_18012dfdc + *(int *)(&UNK_18012dfdc + *(longlong *)(unaff_RBP + 0x38) * 4));
  return;
}

