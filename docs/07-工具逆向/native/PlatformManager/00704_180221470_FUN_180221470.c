
/* WARNING: Instruction at (ram,0x0001802214d0) overlaps instruction at (ram,0x0001802214cf)
    */

void FUN_180221470(char *param_1,ulonglong param_2,ulonglong param_3,longlong param_4)

{
  ulonglong uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined8 uVar6;
  char *pcVar7;
  ulonglong uVar8;
  char *pcVar9;
  longlong unaff_RBP;
  
  uVar6 = func_0x0001802eec90();
  LOCK();
  uVar1 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar4._8_8_ = param_2;
  auVar4._0_8_ = uVar6;
  uVar8 = SUB168(auVar4 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar8;
  auVar5._8_8_ = uVar8;
  auVar5._0_8_ = SUB168(auVar4 / auVar2,0);
  pcVar7 = SUB168(auVar5 / auVar3,0);
  *pcVar7 = *pcVar7 + SUB161(auVar5 / auVar3,0);
  param_1[0x48c889c1] = param_1[0x48c889c1] + (char)param_1;
  pcVar9 = (char *)((ulonglong)param_1 & 0xffffffff);
  while( true ) {
    *(char **)(unaff_RBP + 200) = param_1;
    *(int *)(unaff_RBP + 0xc4) = (int)pcVar7;
    *(char **)(unaff_RBP + 0xb8) = pcVar9 + -0x1b;
    if (pcVar9 < (char *)0x1b || pcVar9 + -0x1b == (char *)0x0) break;
    pcVar7 = (char *)(ulonglong)*(uint *)(unaff_RBP + 0xe0);
    param_1 = pcVar7;
    pcVar9 = pcVar7;
  }
                    /* WARNING: Could not recover jumptable at 0x00018022150a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180222470 + *(int *)(&UNK_180222470 + *(longlong *)(unaff_RBP + 200) * 4)))
            (*(longlong *)(unaff_RBP + 200),
             &UNK_180222470 + *(int *)(&UNK_180222470 + *(longlong *)(unaff_RBP + 200) * 4),~uVar1);
  return;
}

