
/* WARNING: Control flow encountered bad instruction data */

void FUN_1803d26d0(longlong param_1,ulonglong param_2,undefined8 param_3)

{
  longlong *plVar1;
  undefined1 *puVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 in_stack_00000008;
  undefined1 auStackX_10 [24];
  
  lVar9 = func_0x0001803e3ea7();
  plVar1 = (longlong *)(param_1 + 0x11);
  *plVar1 = *plVar1 + lVar9;
  if (*plVar1 != 0) {
    *(char *)(param_1 + 0x29) = *(char *)(param_1 + 0x29) + ((char)lVar9 >> 5);
    puVar2 = (undefined1 *)(param_1 * 5 + -0x7b);
    *puVar2 = *puVar2;
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  auVar3._8_8_ = 0;
  auVar3._0_8_ = param_2;
  auVar5._8_8_ = param_2;
  auVar5._0_8_ = lVar9;
  uVar11 = SUB168(auVar5 % auVar3,0);
  *(undefined1 **)(unaff_RBP + 0x15) = auStackX_10;
  *(undefined1 **)(unaff_RBP + 0x15) = auStackX_10;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar11;
  auVar6._8_8_ = uVar11;
  auVar6._0_8_ = SUB168(auVar5 / auVar3,0);
  lVar10 = 0x7b52;
  auVar7._8_8_ = 0;
  auVar7._0_8_ = SUB168(auVar6 / auVar4,0);
  auVar8._8_8_ = 0;
  auVar8._0_8_ = unaff_RSI;
  lVar9 = func_0x0001803d26a9(0x7b52,SUB168(auVar7 * auVar8,8),param_3,in_stack_00000008);
  *(longlong *)(lVar10 + 0x11) = *(longlong *)(lVar10 + 0x11) + lVar9;
  do {
    uVar11 = (ulonglong)*(uint *)(unaff_RBP + 0x160);
    *(ulonglong *)(unaff_RBP + 0x148) = uVar11;
    *(uint *)(unaff_RBP + 0x144) = *(uint *)(unaff_RBP + 0x160);
    *(ulonglong *)(unaff_RBP + 0x138) = uVar11 - 0x2a;
  } while (0x29 < uVar11 && uVar11 - 0x2a != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803d27c4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803d4054 + *(int *)(&UNK_1803d4054 + *(longlong *)(unaff_RBP + 0x148) * 4)))
            (*(longlong *)(unaff_RBP + 0x148),
             &UNK_1803d4054 + *(int *)(&UNK_1803d4054 + *(longlong *)(unaff_RBP + 0x148) * 4));
  return;
}

