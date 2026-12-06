
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x0001801dcdea) overlaps instruction at (ram,0x0001801dcde9)
    */

void FUN_1801dcd00(ulonglong param_1,ulonglong param_2,ulonglong param_3)

{
  longlong *plVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  code *pcVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong unaff_RBP;
  
  uVar5 = func_0x00018021e81d();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar5;
  uVar6 = SUB168(auVar3 / auVar2,0);
  plVar1 = (longlong *)(param_1 + 0x11);
  *plVar1 = *plVar1 + uVar6;
  if (*plVar1 != 0) {
    uRam33fffff3ffffffc3 = SUB161(auVar3 / auVar2,0);
    pcVar4 = (code *)swi(0xff);
    (*pcVar4)();
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  *(char *)(param_1 + 0x48c889c1) = *(char *)(param_1 + 0x48c889c1) + (char)param_1;
  uVar7 = param_1 & 0xffffffff;
  while( true ) {
    *(ulonglong *)(unaff_RBP + 0x150) = param_1;
    *(int *)(unaff_RBP + 0x14c) = (int)uVar6;
    *(ulonglong *)(unaff_RBP + 0x140) = uVar7 - 0x1c;
    if (uVar7 < 0x1c || uVar7 - 0x1c == 0) break;
    uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x160);
    param_1 = uVar6;
    uVar7 = uVar6;
  }
                    /* WARNING: Could not recover jumptable at 0x0001801dce24. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801de08c + *(int *)(&UNK_1801de08c + *(longlong *)(unaff_RBP + 0x150) * 4)))
            (*(longlong *)(unaff_RBP + 0x150),
             &UNK_1801de08c + *(int *)(&UNK_1801de08c + *(longlong *)(unaff_RBP + 0x150) * 4),
             ~param_3);
  return;
}

