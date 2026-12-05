
void FUN_180186030(longlong param_1,ulonglong param_2,undefined8 param_3,longlong param_4)

{
  longlong lVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined8 uVar6;
  ulonglong uVar7;
  longlong unaff_RBX;
  ulonglong unaff_RBP;
  uint *puVar8;
  
  uVar6 = func_0x000180192550();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar4._8_8_ = param_2;
  auVar4._0_8_ = uVar6;
  puVar8 = (uint *)(unaff_RBP & 0x2c16);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar5._8_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar5._0_8_ = SUB168(auVar4 / auVar2,0);
  auVar2 = auVar5 / auVar3;
  *auVar2._0_8_ = *auVar2._0_8_ + auVar2[0];
  lVar1 = *(longlong *)(param_4 - SUB168(auVar5 % auVar3,0));
  *puVar8 = puVar8[-5] - (auVar2._0_4_ + -4);
  *(longlong *)(puVar8 + 0x16) = lVar1 - (param_1 + -0x567b);
  do {
    uVar7 = (ulonglong)*puVar8;
    *(ulonglong *)(puVar8 + -4) = uVar7;
    puVar8[-5] = *puVar8;
    *(ulonglong *)(puVar8 + -8) = uVar7 - 5;
  } while (4 < uVar7 && uVar7 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801860a2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801863d0 + *(int *)(&UNK_1801863d0 + *(longlong *)(puVar8 + -4) * 4)))
            (*(longlong *)(puVar8 + -4),
             &UNK_1801863d0 + *(int *)(&UNK_1801863d0 + *(longlong *)(puVar8 + -4) * 4));
  return;
}

