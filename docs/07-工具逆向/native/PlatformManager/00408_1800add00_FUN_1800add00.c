
/* WARNING: Instruction at (ram,0x0001800add47) overlaps instruction at (ram,0x0001800add43)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x0001800add76) */

void FUN_1800add00(longlong param_1,ulonglong param_2,longlong param_3)

{
  code *pcVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  uint uVar4;
  int *piVar6;
  ulonglong uVar7;
  longlong lVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  ulonglong unaff_RBP;
  ulonglong uVar11;
  longlong unaff_RSI;
  char *unaff_RDI;
  longlong unaff_R14;
  longlong unaff_R15;
  char *pcVar5;
  
  piVar6 = (int *)func_0x0001800c3e4a();
  if (unaff_R14 != *(longlong *)(unaff_R15 + 0x1f)) {
    auVar2._8_8_ = 0;
    auVar2._0_8_ = param_2;
    auVar3._8_8_ = param_2;
    auVar3._0_8_ = piVar6;
    uVar7 = SUB168(auVar3 / auVar2,0);
    uVar11 = unaff_RBP & 0x23d6;
    if (uVar11 == 0) {
      iRam0000000000000050 = iRam000000000000003c + -7;
      lRam00000000000000f8 = (*(longlong *)(param_3 + -0x3473) + 0x10) - (param_1 + -0xeae);
    }
    else {
      lVar8 = *(longlong *)(unaff_RDI + 0x17);
      *(undefined1 **)(uVar11 + 0x15) = &stack0xfffffffffffffff0;
      if (unaff_RSI == lVar8) goto code_r0x0001800add43;
      *(int *)(uVar11 + 0x50) = -(-0xc - *(int *)(uVar11 + 0x3c));
      func_0x00018074608e(*(undefined8 *)
                           (*(longlong *)(*(longlong *)(uVar11 + 8) + 0x40) +
                           ((ulonglong)SUB164(auVar3 / auVar2,0) - 0x41ee)));
    }
    do {
      uVar7 = (ulonglong)*(uint *)(uVar11 + 0x50);
code_r0x0001800add43:
      uVar9 = uVar7 & 0xffffffff;
      *(ulonglong *)(uVar11 + 0x40) = uVar9;
      *(int *)(uVar11 + 0x3c) = (int)uVar7;
      *(ulonglong *)(uVar11 + 0x30) = uVar9 - 0x11;
    } while (0x10 < uVar9 && uVar9 - 0x11 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800add78. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_1800ae5c0 + *(int *)(&UNK_1800ae5c0 + *(longlong *)(uVar11 + 0x40) * 4)))
              (*(longlong *)(uVar11 + 0x40),
               &UNK_1800ae5c0 + *(int *)(&UNK_1800ae5c0 + *(longlong *)(uVar11 + 0x40) * 4));
    return;
  }
  while( true ) {
    uVar4 = (int)piVar6 + *piVar6;
    pcVar5 = (char *)(ulonglong)uVar4;
    *unaff_RDI = *unaff_RDI + (char)param_1;
    *pcVar5 = *pcVar5 + (char)uVar4;
    lVar8 = CONCAT71((int7)((ulonglong)param_1 >> 8),(char)param_1 + (char)((ulonglong)param_1 >> 8)
                    );
    pcVar1 = *(code **)(pcVar5 + -0x2590);
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_1800adc08;
    piVar6 = (int *)(*pcVar1)();
    if (lVar8 != 0) break;
    *(undefined4 *)(unaff_RBP + 0x33e) = 0x85c7389a;
    puVar10 = (undefined8 *)((longlong)register0x00000020 + -8);
    register0x00000020 = (BADSPACEBASE *)((longlong)register0x00000020 + -8);
    *puVar10 = piVar6;
    param_1 = 0;
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

