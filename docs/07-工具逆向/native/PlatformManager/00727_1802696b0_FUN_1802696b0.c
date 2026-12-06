
/* WARNING: Control flow encountered bad instruction data */

void FUN_1802696b0(char *param_1,undefined8 param_2,ulonglong param_3)

{
  byte *pbVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong unaff_RBP;
  ulonglong unaff_RSI;
  char *unaff_RDI;
  
  uVar4 = func_0x000180330ad8();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar4;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = unaff_RSI;
  auVar2 = auVar2 * auVar3;
  uVar4 = unaff_RBP & 0x496;
  if (uVar4 != 0) {
    *auVar2._0_8_ = *auVar2._0_8_ + auVar2[0];
    *param_1 = *param_1 + auVar2[9];
    pbVar1 = (byte *)(param_1 + 0x58ba48c1);
    *pbVar1 = *pbVar1 >> 2 | *pbVar1 << 6;
    *unaff_RDI = auVar2[0];
    *(longlong *)(uVar4 + 2000) =
         (*(longlong *)(*(longlong *)~param_3 + -0x65a3) + 8) - (longlong)(param_1 + -0x774b);
    *(int *)(uVar4 + 0x4a0) = *(int *)(uVar4 + 0x464) + -0x10;
    do {
      uVar5 = (ulonglong)*(uint *)(uVar4 + 0x4a0);
      *(ulonglong *)(uVar4 + 0x468) = uVar5;
      *(uint *)(uVar4 + 0x464) = *(uint *)(uVar4 + 0x4a0);
      *(ulonglong *)(uVar4 + 0x458) = uVar5 - 0x5d;
    } while (0x5c < uVar5 && uVar5 - 0x5d != 0);
                    /* WARNING: Could not emulate address calculation at 0x00018026986e */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_18026d478 + *(int *)(&UNK_18026d478 + *(longlong *)(uVar4 + 0x468) * 4)))
              (*(longlong *)(uVar4 + 0x468),
               &UNK_18026d478 + *(int *)(&UNK_18026d478 + *(longlong *)(uVar4 + 0x468) * 4));
    return;
  }
  func_0x00018026974b();
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

