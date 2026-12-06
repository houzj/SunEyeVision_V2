
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x000180396b31) */

void FUN_180396c50(char param_1,ulonglong param_2,ulonglong param_3,ulonglong param_4)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  longlong lVar3;
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  uint uVar8;
  undefined8 uVar9;
  char *pcVar10;
  ulonglong uVar11;
  undefined1 unaff_BL;
  undefined6 unaff_0000001a;
  longlong unaff_RBP;
  longlong unaff_RSI;
  longlong in_stack_00000018;
  
  uVar9 = func_0x0001803b888c();
  auVar4._8_8_ = 0;
  auVar4._0_8_ = param_2;
  auVar6._8_8_ = param_2;
  auVar6._0_8_ = uVar9;
  pcVar10 = SUB168(auVar6 / auVar4,0);
  if (param_3 == 0xffffffffffffffe8) {
    LOCK();
    *(undefined8 *)(param_4 + 0x19) = 0xffffffffffffffe8;
    UNLOCK();
    in(SUB162(auVar6 % auVar4,0));
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  *(char *)(unaff_RBP + 0x33) = *(char *)(unaff_RBP + 0x33) + param_1;
  *pcVar10 = *pcVar10 + SUB161(auVar6 / auVar4,0);
  pcVar10[-0x7f] = pcVar10[-0x7f] + param_1;
  uVar8 = in(0x16);
  pcVar10 = (char *)CONCAT44(0,uVar8);
  *pcVar10 = *pcVar10 + (char)uVar8;
  LOCK();
  uVar2 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  uVar11 = *(ulonglong *)(CONCAT62(unaff_0000001a,CONCAT11(0x1f,unaff_BL)) + 0x13);
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar11;
  auVar7._8_8_ = uVar11;
  auVar7._0_8_ = pcVar10;
  uVar9 = *(undefined8 *)(CONCAT62(unaff_0000001a,CONCAT11(0x1f,unaff_BL)) + 0x13);
  lVar3 = *(longlong *)(param_3 + 0x2f);
  LOCK();
  puVar1 = (ulonglong *)((param_4 | 0x7bda) + 0x19);
  uVar11 = *puVar1;
  *puVar1 = ~uVar2;
  UNLOCK();
  if (unaff_RSI != lVar3) {
    LOCK();
    uVar2 = *(ulonglong *)(in_stack_00000018 + 0x19);
    *(ulonglong *)(in_stack_00000018 + 0x19) = uVar11;
    UNLOCK();
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0x00000018;
    do {
      uVar11 = (ulonglong)*(uint *)(unaff_RBP + 0x400);
      *(ulonglong *)(unaff_RBP + 0x3c8) = uVar11;
      *(uint *)(unaff_RBP + 0x3c4) = *(uint *)(unaff_RBP + 0x400);
      *(ulonglong *)(unaff_RBP + 0x3b8) = uVar11 - 0x53;
    } while (0x52 < uVar11 && uVar11 - 0x53 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180396ddf. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_18039a150 + *(int *)(&UNK_18039a150 + *(longlong *)(unaff_RBP + 0x3c8) * 4)))
              (*(longlong *)(unaff_RBP + 0x3c8),
               &UNK_18039a150 + *(int *)(&UNK_18039a150 + *(longlong *)(unaff_RBP + 0x3c8) * 4),
               uVar2);
    return;
  }
  out((short)uVar9,SUB164(auVar7 / auVar5,0));
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

