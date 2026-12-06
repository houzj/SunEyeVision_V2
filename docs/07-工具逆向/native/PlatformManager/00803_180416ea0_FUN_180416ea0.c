
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x000180416f6d) overlaps instruction at (ram,0x000180416f6a)
    */

void FUN_180416ea0(undefined8 param_1,ulonglong param_2,undefined8 param_3,ulonglong param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 *puVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  ulonglong unaff_RBP;
  ulonglong unaff_RSI;
  longlong in_R10;
  ulonglong unaff_R12;
  longlong unaff_R13;
  ulonglong unaff_R14;
  ulonglong uVar9;
  longlong unaff_R15;
  
  puVar6 = (undefined1 *)register0x00000020;
  while( true ) {
    puVar8 = puVar6;
    *(undefined **)(puVar8 + -8) = &UNK_180416eaf;
    uVar7 = func_0x00018048e78f(param_1,param_2,param_3);
    *(ulonglong *)(puVar8 + -8) = unaff_R12;
    *(longlong *)(puVar8 + -0x10) = unaff_R15;
    *(ulonglong *)(puVar8 + -0x18) = unaff_R12;
    if (in_R10 != *(longlong *)(*(longlong *)(puVar8 + -0x18) + 0x1b)) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    in_R10 = -*(longlong *)(*(longlong *)(puVar8 + -0x18) + 0x1b);
    auVar1._8_8_ = 0;
    auVar1._0_8_ = param_2;
    auVar3._8_8_ = param_2;
    auVar3._0_8_ = uVar7;
    uVar9 = *(ulonglong *)(unaff_R13 + 0x1d);
    *(ulonglong *)(puVar8 + -0x18) = unaff_R14;
    if ((uVar9 & unaff_R12) != 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    *(undefined1 **)(unaff_RBP + 0x15) = puVar8 + -0x18;
    unaff_RBP = unaff_RBP & 0x16f6;
    *(undefined1 **)(unaff_RBP + 0x15) = puVar8 + -0x18;
    auVar4._8_8_ = 0;
    auVar4._0_8_ = SUB168(auVar3 / auVar1,0);
    auVar5._8_8_ = 0;
    auVar5._0_8_ = unaff_RSI;
    auVar4 = auVar4 * auVar5;
    *(longlong *)(puVar8 + -0x20) = unaff_R15;
    if (unaff_R13 != -0x717e) {
      *(ulonglong *)(puVar8 + -0x28) = unaff_RBP;
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    *(longlong *)(puVar8 + -0x28) = auVar4._0_8_;
    uVar9 = unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f);
    if (uVar9 == 0) break;
    unaff_R13 = 0x23fe;
    param_1 = 0x7f11;
    unaff_R14 = uVar9 ^ *(ulonglong *)(unaff_R15 + 0x1f) ^ *(ulonglong *)(unaff_R15 + 0x1f) ^
                *(ulonglong *)(unaff_R15 + 0x1f) ^ *(ulonglong *)(unaff_R15 + 0x1f);
    auVar2._8_8_ = 0;
    auVar2._0_8_ = auVar4._8_8_;
    param_2 = SUB168(auVar4 % auVar2,0);
    puVar6 = puVar8 + -0x28;
    if (unaff_R14 == 0) {
      *(ulonglong *)(puVar8 + -0x30) = unaff_R12;
      if ((param_4 | 0x191a) == 0) {
        *(ulonglong *)(puVar8 + -0x38) = unaff_R12;
        *(undefined8 *)(puVar8 + -0x40) = 0x23fe;
        *(ulonglong *)(puVar8 + -0x48) = SUB168(auVar4 / auVar2,0) * unaff_RSI;
                    /* WARNING: Bad instruction - Truncating control flow here */
        halt_baddata();
      }
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
  }
  return;
}

