
/* WARNING: Instruction at (ram,0x0001802e9dab) overlaps instruction at (ram,0x0001802e9da7)
    */

void FUN_1802e9d40(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined8 uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong unaff_RBX;
  longlong unaff_RBP;
  longlong unaff_R14;
  
  func_0x000180325ab7();
  uVar4 = func_0x0001802e9bf2();
  uVar6 = param_1 - 2;
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  uVar7 = *(ulonglong *)(unaff_RBX + 0x13);
  LOCK();
  uVar1 = *(undefined8 *)(unaff_R14 + 0x19);
  *(undefined8 *)(unaff_R14 + 0x19) = param_3;
  UNLOCK();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar7;
  auVar3._8_8_ = uVar7;
  auVar3._0_8_ = uVar4;
  auVar3 = auVar3 / auVar2;
  uVar5 = CONCAT71(auVar3._1_7_,auVar3[0] + *auVar3._0_8_);
  *(char *)(param_1 + 0x48c889bf) = *(char *)(param_1 + 0x48c889bf) + (char)uVar6;
  uVar7 = uVar6 & 0xffffffff;
  while( true ) {
    *(ulonglong *)(unaff_RBP + 0x270) = uVar6;
    *(int *)(unaff_RBP + 0x26c) = (int)uVar5;
    *(ulonglong *)(unaff_RBP + 0x260) = uVar7 - 0x15;
    if (uVar7 < 0x15 || uVar7 - 0x15 == 0) break;
    uVar5 = (ulonglong)*(uint *)(unaff_RBP + 0x280);
    uVar6 = uVar5;
    uVar7 = uVar5;
  }
                    /* WARNING: Could not recover jumptable at 0x0001802e9deb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802eba0c + *(int *)(&UNK_1802eba0c + *(longlong *)(unaff_RBP + 0x270) * 4)))
            (*(longlong *)(unaff_RBP + 0x270),
             &UNK_1802eba0c + *(int *)(&UNK_1802eba0c + *(longlong *)(unaff_RBP + 0x270) * 4),uVar1)
  ;
  return;
}

