
void FUN_180042300(longlong param_1,ulonglong param_2,undefined8 param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined8 uVar3;
  char *pcVar4;
  ulonglong uVar5;
  longlong unaff_RBP;
  longlong unaff_RDI;
  
  uVar3 = func_0x00018007193f();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar3;
  pcVar4 = SUB168(auVar2 / auVar1,0);
  uVar5 = (ulonglong)(unaff_RDI != 0) << 0x20 | param_1 - 2U & 0xffffffff;
  *pcVar4 = *pcVar4 + SUB161(auVar2 / auVar1,0);
  *(ulonglong *)(unaff_RBP + 0xc0) =
       (ulonglong)((uint)(uVar5 >> 0x13) | (uint)(uVar5 << 0xe)) - (longlong)pcVar4;
  do {
    uVar5 = (ulonglong)*(uint *)(unaff_RBP + 0x60);
    *(ulonglong *)(unaff_RBP + 0x50) = uVar5;
    *(uint *)(unaff_RBP + 0x4c) = *(uint *)(unaff_RBP + 0x60);
    *(ulonglong *)(unaff_RBP + 0x40) = uVar5 - 10;
  } while (9 < uVar5 && uVar5 - 10 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180041c48. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800422c8 + *(int *)(&UNK_1800422c8 + *(longlong *)(unaff_RBP + 0x50) * 4)))
            (*(longlong *)(unaff_RBP + 0x50),
             &UNK_1800422c8 + *(int *)(&UNK_1800422c8 + *(longlong *)(unaff_RBP + 0x50) * 4),param_3
             ,pcVar4);
  return;
}

