
void FUN_1802d2170(longlong param_1,ulonglong param_2,longlong param_3)

{
  undefined8 uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined4 uVar4;
  int iVar5;
  longlong lVar6;
  char *pcVar7;
  ulonglong uVar8;
  longlong lVar9;
  uint *unaff_RBP;
  longlong unaff_RSI;
  short in_R10W;
  ulonglong unaff_R12;
  longlong unaff_R13;
  
  lVar6 = func_0x000180304962();
  if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) == 0) {
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar6;
    lVar9 = 0x19f2;
    auVar2._8_8_ = 0;
    auVar2._0_8_ = param_2;
    auVar3._8_8_ = param_2;
    auVar3._0_8_ = lVar6;
    pcVar7 = SUB168(auVar3 / auVar2,0);
    *pcVar7 = *pcVar7 + SUB161(auVar3 / auVar2,0);
code_r0x0001802d212a:
    *(longlong *)(unaff_RBP + 0x1a) = *(longlong *)(param_3 - lVar9) + 0x1b4e;
  }
  else {
    *(char *)(unaff_RSI + 0x45) = *(char *)(unaff_RSI + 0x45) << ((byte)param_1 & 0x1f);
    *(short *)((longlong)unaff_RBP + -2) = 0x2f67 - in_R10W;
    *(longlong *)(unaff_RBP + -10) = param_3 + 0x30;
    if (*(short *)((longlong)unaff_RBP + -2) < (short)lVar6) {
      lVar6 = **(longlong **)(unaff_RBP + -10);
      *unaff_RBP = unaff_RBP[-5] + 1;
      *(longlong *)(*(longlong *)(unaff_RBP + 0x14) + -0x174a) = lVar6 + -0x6b22;
    }
    else {
      do {
        *(uint **)(unaff_RBP + -0x16) = unaff_RBP + 0x18;
        if (0x401f < *(short *)((longlong)unaff_RBP + -2)) {
          lVar6 = **(longlong **)(unaff_RBP + -0x16);
          *unaff_RBP = -(-6 - unaff_RBP[-5]);
          *(longlong *)(*(longlong *)(unaff_RBP + 4) + -0x5d8d) = lVar6 + -0x6614;
          goto code_r0x0001802d1c53;
        }
        if (*(short *)((longlong)unaff_RBP + -2) < 0x2c77) {
          *unaff_RBP = unaff_RBP[-5] + 2;
          uVar4 = uRam0000000180878b20;
          uVar1 = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x14) + -0x174a);
          *(longlong *)(unaff_RBP + -0x12) = *(longlong *)(unaff_RBP + 0x1a) + -0x1b4e;
          *(longlong *)(unaff_RBP + -0x14) = *(longlong *)(unaff_RBP + 0x12) + -0xe71;
          iVar5 = FUN_1801bd7d0(uVar4,&UNK_1807c4ea8,uVar1,unaff_RBP[6] - 0x1823,
                                *(undefined8 *)(unaff_RBP + -0x14),
                                *(undefined8 *)(unaff_RBP + -0x12));
          unaff_RBP[0xf] = iVar5 + 0x275a;
          goto code_r0x0001802d1c53;
        }
        *unaff_RBP = unaff_RBP[-5] + 3;
        *(uint **)(unaff_RBP + -0xc) = unaff_RBP + 4;
        if (*(short *)((longlong)unaff_RBP + -2) < 0x71dc) {
          lVar9 = -0x77f2d8b8068c43f7;
          param_3 = **(longlong **)(unaff_RBP + -0xc) + -0x77f2d8b8068ca184;
          goto code_r0x0001802d212a;
        }
        *(uint **)(unaff_RBP + -0x1a) = unaff_RBP + 10;
      } while (0xadf < *(short *)((longlong)unaff_RBP + -2));
      *(longlong *)(unaff_RBP + 0x12) =
           -(-0xe71 - *(longlong *)(**(longlong **)(unaff_RBP + -0x1a) + -0x231f));
      *unaff_RBP = unaff_RBP[-5] - 7;
    }
  }
code_r0x0001802d1c53:
  do {
    uVar8 = (ulonglong)*unaff_RBP;
    *(ulonglong *)(unaff_RBP + -4) = uVar8;
    unaff_RBP[-5] = *unaff_RBP;
    *(ulonglong *)(unaff_RBP + -8) = uVar8 - 8;
  } while (7 < uVar8 && uVar8 - 8 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802d1c84. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802d2148 + *(int *)(&UNK_1802d2148 + *(longlong *)(unaff_RBP + -4) * 4)))
            (*(longlong *)(unaff_RBP + -4),
             &UNK_1802d2148 + *(int *)(&UNK_1802d2148 + *(longlong *)(unaff_RBP + -4) * 4));
  return;
}

