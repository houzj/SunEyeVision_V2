
/* WARNING: Instruction at (ram,0x000180266d60) overlaps instruction at (ram,0x000180266d5f)
    */

void FUN_180266d00(int *param_1,ulonglong param_2,ulonglong param_3,longlong param_4)

{
  ulonglong uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined8 uVar6;
  int *piVar7;
  ulonglong uVar8;
  int *piVar9;
  longlong unaff_RBP;
  
  uVar6 = func_0x00018031c2d3();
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
  piVar7 = SUB168(auVar5 / auVar3,0);
  *piVar7 = *piVar7 + SUB164(auVar5 / auVar3,0);
  *(char *)((longlong)param_1 + 0x48c889c1) =
       *(char *)((longlong)param_1 + 0x48c889c1) + (char)param_1;
  piVar9 = (int *)((ulonglong)param_1 & 0xffffffff);
  while( true ) {
    *(int **)(unaff_RBP + 0x150) = param_1;
    *(int *)(unaff_RBP + 0x14c) = (int)piVar7;
    *(longlong *)(unaff_RBP + 0x140) = (longlong)piVar9 + -0x27;
    if (piVar9 < (int *)0x27 || (longlong)piVar9 + -0x27 == 0) break;
    piVar7 = (int *)(ulonglong)*(uint *)(unaff_RBP + 0x170);
    param_1 = piVar7;
    piVar9 = piVar7;
  }
                    /* WARNING: Could not recover jumptable at 0x000180266d9a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18026838c + *(int *)(&UNK_18026838c + *(longlong *)(unaff_RBP + 0x150) * 4)))
            (*(longlong *)(unaff_RBP + 0x150),
             &UNK_18026838c + *(int *)(&UNK_18026838c + *(longlong *)(unaff_RBP + 0x150) * 4),~uVar1
            );
  return;
}

