
/* WARNING: Removing unreachable block (ram,0x0001801a794d) */

void FUN_1801a7a80(ulonglong param_1,undefined8 param_2,longlong param_3,longlong param_4)

{
  short sVar1;
  uint uVar2;
  int *piVar3;
  undefined4 uVar4;
  longlong lVar5;
  char *pcVar6;
  ulonglong uVar7;
  longlong unaff_RBX;
  ulonglong unaff_RBP;
  ulonglong uVar8;
  longlong unaff_RSI;
  bool bVar9;
  
  lVar5 = func_0x0001801e63e1();
  uVar8 = unaff_RBP & 0x7e96;
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar5;
  *(BADSPACEBASE **)(uVar8 + 0x15) = register0x00000020;
  bVar9 = unaff_RSI == *(longlong *)(param_3 + 0x2f);
  if (!bVar9) {
                    /* WARNING: Call to offcut address within same function */
    pcVar6 = (char *)func_0x0001801a7c66();
    if (!bVar9) {
      LOCK();
      lVar5 = *(longlong *)(param_4 + 0x19);
      *(longlong *)(param_4 + 0x19) = param_3;
      UNLOCK();
      LOCK();
      *(longlong *)(param_4 + 0x19) = lVar5;
      UNLOCK();
      piVar3 = *(int **)(unaff_RBX + 0x13);
      *(undefined1 **)(uVar8 + 0x15) = &stack0xfffffffffffffff0;
      *piVar3 = *piVar3 << 8;
      *pcVar6 = *pcVar6 + (char)pcVar6;
    }
    lVar5 = func_0x0001801a7ba6();
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar5;
    while( true ) {
      *(ulonglong *)(uVar8 + 0x438) = param_1;
      *(int *)(uVar8 + 0x434) = (int)param_1;
      *(ulonglong *)(uVar8 + 0x428) = param_1 - 0x67;
      if (param_1 < 0x67 || param_1 - 0x67 == 0) break;
      param_1 = (ulonglong)*(uint *)(uVar8 + 0x480);
    }
                    /* WARNING: Could not recover jumptable at 0x0001801a7c6f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_1801ab70c + *(int *)(&UNK_1801ab70c + *(longlong *)(uVar8 + 0x438) * 4)))
              (*(longlong *)(uVar8 + 0x438),
               &UNK_1801ab70c + *(int *)(&UNK_1801ab70c + *(longlong *)(uVar8 + 0x438) * 4));
    return;
  }
  *(short *)(uVar8 - 0x1a) = *(short *)(uVar8 - 0x1a) + 0x48f2;
  sVar1 = *(short *)(uVar8 - 0x1a);
  *(ulonglong *)(uVar8 - 0x78) = param_1 + 0x28;
  if (sVar1 < (short)lVar5) {
    lVar5 = **(longlong **)(uVar8 - 0x78);
    *(int *)(uVar8 - 0x10) = -(-3 - *(int *)(uVar8 - 0x2c));
    sVar1 = *(short *)(uVar8 - 0x1a);
    *(longlong *)(uVar8 - 0x40) = lVar5 + -0x2cbc;
    if (sVar1 < 0x1144) {
      if (*(short *)(uVar8 - 0x1a) < 0x4036) {
        uVar4 = FUN_180163150(*(undefined8 *)(uVar8 - 0x40));
        *(undefined4 *)(uVar8 - 0x44) = uVar4;
      }
      else {
        *(undefined2 *)(uVar8 + 0x56) = 0x6419;
        *(undefined4 *)(uVar8 - 0x10) = 2;
      }
      goto code_r0x0001801a7621;
    }
  }
  *(undefined4 *)(uVar8 - 0x10) = 4;
  *(undefined2 *)(uVar8 - 0x12) = 0x76cb;
code_r0x0001801a7621:
  do {
    uVar2 = *(uint *)(uVar8 - 0x10);
    uVar7 = (ulonglong)uVar2;
    *(ulonglong *)(uVar8 - 0x28) = uVar7;
    *(uint *)(uVar8 - 0x2c) = uVar2;
    *(ulonglong *)(uVar8 - 0x38) = uVar7 - 0xb;
  } while (10 < uVar7 && uVar7 - 0xb != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801a7652. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1801a7a50 + *(int *)(&UNK_1801a7a50 + *(longlong *)(uVar8 - 0x28) * 4)))
            (*(longlong *)(uVar8 - 0x28),
             &UNK_1801a7a50 + *(int *)(&UNK_1801a7a50 + *(longlong *)(uVar8 - 0x28) * 4));
  return;
}

