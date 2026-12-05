
void FUN_18002e9e0(longlong param_1,ulonglong param_2,longlong param_3,longlong *param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined8 uVar3;
  ulonglong uVar4;
  longlong *plVar5;
  uint *unaff_RBP;
  longlong in_R10;
  longlong in_R11;
  longlong unaff_R13;
  
  uVar3 = func_0x000180054f30();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar3;
  plVar5 = SUB168(auVar2 % auVar1,0);
  if (unaff_R13 == -0x24fe) {
    *plVar5 = param_3;
    *(longlong *)(unaff_RBP + 0xe) = *param_4 - (param_1 + -0x589d);
    *(longlong *)(unaff_RBP + 0xc) = *plVar5 - (param_1 + -0x72db);
  }
  else {
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + SUB168(auVar2 / auVar1,0);
    if (in_R10 != *(longlong *)(in_R11 + 0x1b)) {
      return;
    }
    *(ushort *)((longlong)unaff_RBP + 0x51) =
         ((ushort)param_4 | SUB162(auVar2 % auVar1,0) & ((ushort)param_1 ^ 0xffff)) + 0x287b;
  }
  do {
    uVar4 = (ulonglong)*unaff_RBP;
    *(ulonglong *)(unaff_RBP + -4) = uVar4;
    unaff_RBP[-5] = *unaff_RBP;
    *(ulonglong *)(unaff_RBP + -8) = uVar4 - 5;
  } while (4 < uVar4 && uVar4 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002ea61. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002edc4 + *(int *)(&UNK_18002edc4 + *(longlong *)(unaff_RBP + -4) * 4)))
            (*(longlong *)(unaff_RBP + -4),
             &UNK_18002edc4 + *(int *)(&UNK_18002edc4 + *(longlong *)(unaff_RBP + -4) * 4));
  return;
}

