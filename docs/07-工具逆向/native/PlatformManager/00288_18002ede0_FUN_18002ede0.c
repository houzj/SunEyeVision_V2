
void FUN_18002ede0(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  undefined1 uVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong unaff_RBP;
  undefined8 uVar4;
  longlong in_R10;
  longlong in_R11;
  byte in_ZF;
  undefined1 uVar5;
  byte in_SF;
  char cVar6;
  byte in_OF;
  char cVar7;
  
  cVar7 = (in_OF & 1) != 0;
  cVar6 = (in_SF & 1) != 0;
  uVar5 = (in_ZF & 1) != 0;
  do {
    uVar1 = func_0x0001800553da();
    if (!(bool)uVar5) {
      out((short)param_2,uVar1);
      *(undefined8 *)(unaff_RBP + -0x38) = param_1;
      if (!(bool)uVar5 && cVar7 == cVar6) goto code_r0x00018002ee64;
      *(undefined4 *)(unaff_RBP + -0x5c) = 0;
      *(longlong *)(unaff_RBP + -0x68) = *(longlong *)(unaff_RBP + -0x38) + -0x76e1;
      *(undefined8 *)(unaff_RBP + -0x70) = 0xddb81e42fd423;
      *(undefined8 *)(unaff_RBP + -0x78) = 0xf6bcb31bede6e9b2;
      lVar2 = FUN_180746640();
      lVar2 = -lVar2;
      *(undefined1 **)(unaff_RBP + 0x10) = &stack0x000055a0 + lVar2;
      *(undefined8 *)(&stack0x00000000 + lVar2) = *(undefined8 *)(unaff_RBP + -0x68);
      lVar2 = *(longlong *)(&stack0x00000000 + lVar2);
      *(int *)(unaff_RBP + -0x10) =
           *(int *)(unaff_RBP + -0x5c) -
           ((*(int *)(unaff_RBP + -0x5c) - *(int *)(unaff_RBP + -0x24)) +
           *(int *)(unaff_RBP + -0x5c) + -2);
      *(longlong *)(unaff_RBP + 0x18) =
           (lVar2 - *(longlong *)(unaff_RBP + -0x70)) + 0xad8 + *(longlong *)(unaff_RBP + -0x70);
      break;
    }
    LOCK();
    uVar4 = *(undefined8 *)(param_4 + 0x19);
    *(undefined8 *)(param_4 + 0x19) = param_3;
    UNLOCK();
    cVar7 = SBORROW8(in_R10,*(longlong *)(in_R11 + 0x1b));
    in_R10 = in_R10 - *(longlong *)(in_R11 + 0x1b);
    cVar6 = in_R10 < 0;
    uVar5 = in_R10 == 0;
    func_0x00018002eec8();
    param_3 = uVar4;
  } while (!(bool)uVar5);
  goto code_r0x00018002ee11;
  while (*(longlong *)(unaff_RBP + -0x58) = unaff_RBP + 0x28, 0x7b3b < *(short *)(unaff_RBP + -0x12)
        ) {
code_r0x00018002ee64:
    *(int *)(unaff_RBP + -0x3c) = *(int *)(unaff_RBP + -0x24) + -3;
    *(longlong *)(unaff_RBP + -0x48) = unaff_RBP + 0x18;
    if (*(short *)(unaff_RBP + -0x12) < 0x5036) {
      *(undefined4 *)(unaff_RBP + -0x10) = *(undefined4 *)(unaff_RBP + -0x3c);
      *(undefined4 *)(**(longlong **)(unaff_RBP + -0x48) + -0xad8) = 3;
      goto code_r0x00018002ee11;
    }
  }
  lVar2 = **(longlong **)(unaff_RBP + -0x58);
  *(int *)(unaff_RBP + -0x10) = *(int *)(unaff_RBP + -0x24) + -2;
  *(longlong *)(unaff_RBP + 8) = lVar2 + -0x871;
code_r0x00018002ee11:
  do {
    uVar3 = (ulonglong)*(uint *)(unaff_RBP + -0x10);
    *(ulonglong *)(unaff_RBP + -0x20) = uVar3;
    *(uint *)(unaff_RBP + -0x24) = *(uint *)(unaff_RBP + -0x10);
    *(ulonglong *)(unaff_RBP + -0x30) = uVar3 - 5;
  } while (4 < uVar3 && uVar3 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002ee42. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002f0f8 + *(int *)(&UNK_18002f0f8 + *(longlong *)(unaff_RBP + -0x20) * 4)))
            (*(longlong *)(unaff_RBP + -0x20),
             &UNK_18002f0f8 + *(int *)(&UNK_18002f0f8 + *(longlong *)(unaff_RBP + -0x20) * 4));
  return;
}

