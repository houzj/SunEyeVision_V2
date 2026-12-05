
void FUN_1800ab380(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  ulonglong uVar3;
  ulonglong uVar4;
  ulonglong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R13;
  ulonglong unaff_retaddr;
  
  uVar3 = func_0x0001800c34d9();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = uVar3;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = unaff_RSI;
  uVar3 = unaff_RBP & 0x6f76;
  func_0x0001800ab1eb(param_1 + -2,SUB168(auVar1 * auVar2,8),param_3,unaff_R13);
  func_0x0001800ab2f0();
  *(undefined4 *)(unaff_retaddr & 0xffffffffffffff00) = *(undefined4 *)(uVar3 + 0x2e4);
  do {
    uVar4 = (ulonglong)*(uint *)(uVar3 + 0x350);
    *(ulonglong *)(uVar3 + 0x328) = uVar4;
    *(uint *)(uVar3 + 0x324) = *(uint *)(uVar3 + 0x350);
    *(ulonglong *)(uVar3 + 0x318) = uVar4 - 0x3e;
  } while (0x3d < uVar4 && uVar4 - 0x3e != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800ab490. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800adc04 + *(int *)(&UNK_1800adc04 + *(longlong *)(uVar3 + 0x328) * 4)))
            (*(longlong *)(uVar3 + 0x328),
             &UNK_1800adc04 + *(int *)(&UNK_1800adc04 + *(longlong *)(uVar3 + 0x328) * 4));
  return;
}

