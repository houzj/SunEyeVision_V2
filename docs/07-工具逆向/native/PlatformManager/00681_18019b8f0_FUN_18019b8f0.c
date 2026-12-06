
void FUN_18019b8f0(longlong param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  ulonglong uVar1;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  ulonglong unaff_RBP;
  ulonglong uVar2;
  ulonglong uVar3;
  
  func_0x0001801a4163();
  param_1 = param_1 + -1;
  func_0x00018019ba09(param_1);
  LOCK();
  uVar2 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = ~param_3;
  UNLOCK();
  LOCK();
  uVar3 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = uVar2;
  UNLOCK();
  uVar3 = ~uVar3;
  param_4 = param_4 | 0xfba;
  uVar2 = unaff_RBP & 0x496;
                    /* WARNING: Call to offcut address within same function */
  func_0x00018019b985(param_1 + -2,*(undefined8 *)(CONCAT71(unaff_00000019,unaff_BL) + 0x13),uVar3,
                      param_4);
  param_4 = param_4 | 0x27a;
  func_0x00018019b802();
  do {
    uVar1 = (ulonglong)*(uint *)(uVar2 + 0x1d0);
    *(ulonglong *)(uVar2 + 0x1b8) = uVar1;
    *(uint *)(uVar2 + 0x1b4) = *(uint *)(uVar2 + 0x1d0);
    *(ulonglong *)(uVar2 + 0x1a8) = uVar1 - 0x2a;
  } while (0x29 < uVar1 && uVar1 - 0x2a != 0);
                    /* WARNING: Could not emulate address calculation at 0x00018019b9e6 */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18019d518 + *(int *)(&UNK_18019d518 + *(longlong *)(uVar2 + 0x1b8) * 4)))
            (*(longlong *)(uVar2 + 0x1b8),
             &UNK_18019d518 + *(int *)(&UNK_18019d518 + *(longlong *)(uVar2 + 0x1b8) * 4),~uVar3,
             param_4 | 0x775a);
  return;
}

