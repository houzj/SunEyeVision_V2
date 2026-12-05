
/* WARNING: Control flow encountered bad instruction data */

void FUN_180292b80(longlong param_1,ulonglong param_2,ulonglong param_3,longlong param_4)

{
  ulonglong uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined8 uVar4;
  ulonglong uVar5;
  ulonglong unaff_RBP;
  uint *puVar6;
  undefined1 auStackX_8 [32];
  
  uVar4 = func_0x00018035674b();
  *(undefined1 **)(unaff_RBP + 0x15) = auStackX_8;
  *(undefined1 **)(unaff_RBP + 0x15) = auStackX_8;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar4;
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + SUB168(auVar3 / auVar2,0);
  LOCK();
  uVar1 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = ~param_3;
  UNLOCK();
  puVar6 = (uint *)(unaff_RBP & 0xdb6);
  if (puVar6 == (uint *)0x0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  do {
    uVar5 = (ulonglong)*puVar6;
    *(ulonglong *)(puVar6 + -4) = uVar5;
    puVar6[-5] = *puVar6;
    *(ulonglong *)(puVar6 + -8) = uVar5 - 10;
  } while (9 < uVar5 && uVar5 - 10 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180292c06. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180293024 + *(int *)(&UNK_180293024 + *(longlong *)(puVar6 + -4) * 4)))
            (*(longlong *)(puVar6 + -4),
             &UNK_180293024 + *(int *)(&UNK_180293024 + *(longlong *)(puVar6 + -4) * 4),uVar1);
  return;
}

