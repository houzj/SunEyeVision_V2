
/* WARNING: Possible PIC construction at 0x00018002d183: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00018002d188) */
/* WARNING: Removing unreachable block (ram,0x00018002d18e) */

void FUN_18002d160(undefined8 param_1,longlong param_2,ulonglong param_3,longlong param_4)

{
  longlong *plVar1;
  short sVar2;
  longlong lVar3;
  ulonglong uVar4;
  undefined **ppuVar5;
  longlong unaff_RBP;
  byte in_ZF;
  bool bVar6;
  byte in_SF;
  char cVar7;
  byte in_OF;
  char cVar8;
  undefined *puStack_8;
  
  cVar8 = (in_OF & 1) != 0;
  cVar7 = (in_SF & 1) != 0;
  bVar6 = (in_ZF & 1) != 0;
  puStack_8 = &UNK_18002d16f;
  sVar2 = func_0x00018005139e();
  if (!bVar6) goto code_r0x00018002d1d9;
  LOCK();
  uVar4 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  puStack_8 = &UNK_18002d188;
  ppuVar5 = &puStack_8;
  do {
    *(int *)(unaff_RBP + -0x10) = (int)uVar4;
    *(longlong *)(unaff_RBP + -0x38) = param_2;
    if (*(short *)(unaff_RBP + 0x5e) < sVar2) {
      *(undefined4 *)(**(longlong **)(unaff_RBP + -0x38) + -0x685f) = 1;
code_r0x00018002d190:
      do {
        uVar4 = (ulonglong)*(uint *)(unaff_RBP + -0x10);
        *(ulonglong *)(unaff_RBP + -0x18) = uVar4;
        *(uint *)(unaff_RBP + -0x1c) = *(uint *)(unaff_RBP + -0x10);
        *(ulonglong *)(unaff_RBP + -0x28) = uVar4 - 5;
      } while (4 < uVar4 && uVar4 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002d1c1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(&UNK_18002d47c + *(int *)(&UNK_18002d47c + *(longlong *)(unaff_RBP + -0x18) * 4)))
                (*(longlong *)(unaff_RBP + -0x18),
                 &UNK_18002d47c + *(int *)(&UNK_18002d47c + *(longlong *)(unaff_RBP + -0x18) * 4));
      return;
    }
    *(undefined2 *)(unaff_RBP + -0x6a) = 0x494b;
    *(longlong *)(unaff_RBP + -0x58) = *(longlong *)(unaff_RBP + 0x20) + -0xba1;
    *(longlong *)(unaff_RBP + -0x78) = unaff_RBP;
    *(undefined **)((longlong)ppuVar5 + -8) = &UNK_18002d3a5;
    lVar3 = FUN_180746640();
    register0x00000020 = (BADSPACEBASE *)((longlong)ppuVar5 + -lVar3);
    *(longlong *)(unaff_RBP + -0x48) = (longlong)ppuVar5 + -lVar3;
    *(longlong *)(unaff_RBP + -0x50) = *(longlong *)(unaff_RBP + -0x78) + 8;
    if (*(short *)(unaff_RBP + 0x5e) < *(short *)(unaff_RBP + -0x6a)) {
      **(longlong **)(unaff_RBP + -0x50) = *(longlong *)(unaff_RBP + -0x48) + 0x37c2;
      plVar1 = *(longlong **)(unaff_RBP + -0x48);
      *plVar1 = *(longlong *)(unaff_RBP + -0x58);
      lVar3 = *plVar1;
      *(int *)(unaff_RBP + -0x10) = *(int *)(unaff_RBP + -0x1c) + -2;
      *(longlong *)(unaff_RBP + 0x28) = lVar3 + 0x685f;
      goto code_r0x00018002d190;
    }
    do {
      param_1 = *(undefined8 *)(unaff_RBP + 0x38);
      sVar2 = *(short *)(unaff_RBP + 0x5e);
      cVar8 = SBORROW2(0x3274,sVar2);
      cVar7 = (short)(0x3274 - sVar2) < 0;
      bVar6 = sVar2 == 0x3274;
code_r0x00018002d1d9:
      *(undefined8 *)(unaff_RBP + -0x30) = param_1;
      if (!bVar6 && cVar8 == cVar7) {
        lVar3 = *(longlong *)(unaff_RBP + -0x30);
        *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_18002d449;
        func_0x00018000cd84(lVar3 + -0x3b4a);
        return;
      }
      if (*(short *)(unaff_RBP + 0x5e) < 0x5cec) {
        *(int *)(unaff_RBP + -0x10) = *(int *)(unaff_RBP + -0x1c) + 1;
        *(longlong *)(unaff_RBP + 0x38) = *(longlong *)(unaff_RBP + 0x18) + 0xa54;
        goto code_r0x00018002d190;
      }
      *(int *)(unaff_RBP + -0x10) = *(int *)(unaff_RBP + -0x1c) + -2;
      *(undefined8 *)(unaff_RBP + -0x40) = *(undefined8 *)(unaff_RBP + 8);
    } while (*(short *)(unaff_RBP + 0x5e) < 0x16a0);
    lVar3 = *(longlong *)(*(longlong *)(unaff_RBP + -0x40) + -0x37c2);
    *(longlong *)(unaff_RBP + -0x60) = unaff_RBP + 0x18;
    *(longlong *)(unaff_RBP + -0x68) = lVar3 + 4;
    if (*(short *)(unaff_RBP + 0x5e) < 0x6fce) {
      **(longlong **)(unaff_RBP + -0x60) = *(longlong *)(unaff_RBP + -0x68) + 0x30f6;
      goto code_r0x00018002d190;
    }
    sVar2 = 0x6f23;
    param_2 = unaff_RBP + 0x28;
    uVar4 = (ulonglong)(*(int *)(unaff_RBP + -0x1c) - 1);
    ppuVar5 = (undefined **)register0x00000020;
  } while( true );
}

