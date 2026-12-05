
void FUN_1802c7e80(undefined8 param_1,ulonglong param_2,longlong param_3,ulonglong param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  longlong lVar8;
  ulonglong uVar9;
  longlong unaff_RBX;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  longlong unaff_RDI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  bool bVar10;
  
  func_0x0001803880a3();
  bVar10 = (*(ulonglong *)(unaff_R13 + 0x69fb) & unaff_R12) == 0;
  lVar8 = func_0x0001802c7d04();
  if (!bVar10) {
    if (unaff_RDI != 0) {
      *(char *)(lVar8 * 2) = *(char *)(lVar8 * 2) - (char)lVar8;
      *(char *)(lVar8 + 0x29) = *(char *)(lVar8 + 0x29) + -5;
      return;
    }
    auVar1._8_8_ = 0;
    auVar1._0_8_ = param_2;
    auVar4._8_8_ = param_2;
    auVar4._0_8_ = lVar8;
    auVar6._8_8_ = 0;
    auVar6._0_8_ = SUB168(auVar4 / auVar1,0);
    auVar7._8_8_ = 0;
    auVar7._0_8_ = unaff_RSI;
    auVar2._8_8_ = 0;
    auVar2._0_8_ = SUB168(auVar6 * auVar7,8);
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff0;
    uVar9 = *(ulonglong *)(unaff_RBX + 0x13);
    if (unaff_RSI == *(ulonglong *)(0x17 - (param_3 + 0x18))) {
                    /* WARNING: Could not recover jumptable at 0x0001802c8089. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (**(code **)(unaff_RSI - 0x48))();
      return;
    }
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0xffffffffffffffe8;
    auVar3._8_8_ = 0;
    auVar3._0_8_ = uVar9;
    auVar5._8_8_ = uVar9;
    auVar5._0_8_ = SUB168((auVar6 * auVar7) / auVar2,0) * unaff_RSI;
    LOCK();
    *(longlong *)((param_4 | 0x13da) + 0x19) = param_3;
    UNLOCK();
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0xffffffffffffffe0;
    lRam000000000000387e = lRam000000000000387e + SUB168(auVar5 / auVar3,0);
    return;
  }
  do {
    *(short *)(unaff_RBP + 0x27a) = *(short *)(unaff_RBP + 0x27a) + 0xc12;
    *(longlong *)(unaff_RBP + 0x240) = unaff_RBP + 0x290;
    if (*(short *)(unaff_RBP + 0x27a) < (short)lVar8) {
      *(undefined4 *)(unaff_RBP + 0x280) = 9;
      *(undefined2 *)(unaff_RBP + 0x26e) = 0x62ec;
code_r0x0001802c7f48:
      do {
        uVar9 = (ulonglong)*(uint *)(unaff_RBP + 0x280);
        *(ulonglong *)(unaff_RBP + 600) = uVar9;
        *(uint *)(unaff_RBP + 0x254) = *(uint *)(unaff_RBP + 0x280);
        *(ulonglong *)(unaff_RBP + 0x248) = uVar9 - 0x3a;
      } while (0x39 < uVar9 && uVar9 - 0x3a != 0);
                    /* WARNING: Could not recover jumptable at 0x0001802c7f88. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(&UNK_1802ca2b0 + *(int *)(&UNK_1802ca2b0 + *(longlong *)(unaff_RBP + 600) * 4)))
                (*(longlong *)(unaff_RBP + 600),
                 &UNK_1802ca2b0 + *(int *)(&UNK_1802ca2b0 + *(longlong *)(unaff_RBP + 600) * 4));
      return;
    }
    *(short *)(unaff_RBP + 0x27a) = *(short *)(unaff_RBP + 0x27a) + 0x8f;
    *(longlong *)(unaff_RBP + 0xb8) = *(longlong *)(unaff_RBP + 0x240) + 0x10;
    if (0x639 < *(short *)(unaff_RBP + 0x27a)) {
      if ((**(byte **)(unaff_RBP + 0xb8) & 1) == 0) {
        *(undefined2 *)(unaff_RBP + 0x272) = 0x19d6;
        *(undefined4 *)(unaff_RBP + 0x280) = 0x23;
      }
      else {
        *(undefined4 *)(unaff_RBP + 0x280) = 0x11;
        *(undefined2 *)(unaff_RBP + 0x266) = 0x7ece;
      }
      goto code_r0x0001802c7f48;
    }
    lVar8 = 0x53a7;
  } while( true );
}

