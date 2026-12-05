
/* WARNING: Instruction at (ram,0x00018003a3c8) overlaps instruction at (ram,0x00018003a3c6)
    */
/* WARNING: Control flow encountered bad instruction data */

void FUN_18003a2d0(undefined8 param_1,ulonglong param_2,ulonglong param_3)

{
  longlong *plVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined8 uVar4;
  longlong lVar5;
  char *pcVar6;
  longlong lVar7;
  ulonglong uVar8;
  ulonglong unaff_RBP;
  longlong *plVar9;
  ulonglong unaff_R12;
  longlong unaff_R13;
  bool bVar10;
  
  uVar4 = func_0x0001800669f6();
  plVar9 = (longlong *)(unaff_RBP & 0x2056);
  lVar7 = 0x6e12;
  param_3 = ~param_3;
  if ((*(ulonglong *)(unaff_R13 + 0x163b) & unaff_R12) == 0) {
    pcVar6 = (char *)CONCAT71((int7)((ulonglong)uVar4 >> 8),cRam019895894c000001);
    bVar10 = SCARRY1(*pcVar6,cRam019895894c000001);
    *pcVar6 = *pcVar6 + cRam019895894c000001;
    if (*pcVar6 == '\0' || bVar10 != *pcVar6 < '\0') {
      *plVar9 = plVar9[0x4b] + -0x48df;
      if (*(short *)((longlong)plVar9 + 0x1ee) < 0x636a) {
        param_3 = *plVar9 * 0x80;
        *(int *)(plVar9 + 0x3e) = *(int *)((longlong)plVar9 + 0x1d4) + -0x16;
        plVar9[0x23] = param_3 + 0x180852560;
        if (*(short *)((longlong)plVar9 + 0x1ee) < 0x3e35) {
          plVar9[0x52] = plVar9[0x23] + 0x18a9;
        }
        else {
          *(short *)((longlong)plVar9 + 0x1ee) = *(short *)((longlong)plVar9 + 0x1ee) + 0x6561;
          if (0x4d06 < *(short *)((longlong)plVar9 + 0x1ee)) goto code_r0x00018003bb59;
          param_3 = plVar9[0x6a] - 0x481e;
          *(int *)(plVar9 + 0x3e) = *(int *)((longlong)plVar9 + 0x1d4) + 0xf;
          plVar9[0x40] = *(longlong *)(plVar9[0x6a] + -0x47c6) + 0x29a1;
        }
      }
      else {
code_r0x00018003bb59:
        *(undefined4 *)(plVar9 + 0x3e) = 0x11;
        *(undefined2 *)((longlong)plVar9 + 0x1e4) = 0x2122;
      }
    }
    else {
      *(longlong *)plVar9[0x34] = plVar9[0x33];
      *(int *)(plVar9 + 0x3e) = *(int *)((longlong)plVar9 + 0x1d4) + -0x18;
    }
  }
  else {
    uVar4 = func_0x00018003a3f3();
    auVar2._8_8_ = 0;
    auVar2._0_8_ = param_2;
    auVar3._8_8_ = param_2;
    auVar3._0_8_ = uVar4;
    lVar5 = SUB168(auVar3 / auVar2,0);
    plVar1 = (longlong *)(lVar7 + 0x10);
    *plVar1 = *plVar1 + lVar5;
    if (*plVar1 == 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    plVar1 = (longlong *)(lVar7 + 0x10);
    *plVar1 = *plVar1 + lVar5;
    if (*plVar1 == 0) goto code_r0x00018003a3b8;
  }
  do {
    uVar8 = (ulonglong)*(uint *)(plVar9 + 0x3e);
    plVar9[0x3b] = uVar8;
    *(uint *)((longlong)plVar9 + 0x1d4) = *(uint *)(plVar9 + 0x3e);
    plVar9[0x39] = uVar8 - 0x26;
  } while (0x25 < uVar8 && uVar8 - 0x26 != 0);
code_r0x00018003a3b8:
                    /* WARNING: Could not recover jumptable at 0x00018003a3cd. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18003bcb8 + *(int *)(&UNK_18003bcb8 + plVar9[0x3b] * 4)))
            (plVar9[0x3b],&UNK_18003bcb8 + *(int *)(&UNK_18003bcb8 + plVar9[0x3b] * 4),param_3);
  return;
}

