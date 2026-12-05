
/* WARNING: Instruction at (ram,0x00018050960d) overlaps instruction at (ram,0x00018050960c)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x000180509509) */
/* WARNING: Removing unreachable block (ram,0x000180509393) */
/* WARNING: Removing unreachable block (ram,0x000180509516) */
/* WARNING: Removing unreachable block (ram,0x00018050960a) */

void FUN_180509490(longlong param_1,longlong param_2)

{
  short sVar1;
  undefined4 uVar2;
  longlong lVar3;
  longlong lVar4;
  uint *puVar5;
  int iVar6;
  char *pcVar7;
  undefined8 uVar8;
  ulonglong uVar9;
  undefined1 *puVar10;
  ulonglong unaff_RBP;
  ulonglong uVar11;
  longlong unaff_RDI;
  int *piVar12;
  longlong in_R10;
  longlong unaff_R13;
  
  pcVar7 = (char *)func_0x000180560bf1();
  if (unaff_R13 == -0x91dc) {
    *pcVar7 = *pcVar7 + (char)pcVar7;
    *(BADSPACEBASE **)((unaff_RBP & 0x6336) + 0x15) = register0x00000020;
    return;
  }
  *(BADSPACEBASE **)((unaff_RBP & 0x6336) + 0x15) = register0x00000020;
  puVar10 = &stack0xfffffffffffffff8;
  uVar11 = unaff_RBP & 0x2216;
  uVar9 = (ulonglong)pcVar7 & 0xffffffffffffff00;
  if (unaff_RDI == 0) {
    puVar10 = &stack0xffffffffffffffe0;
    pcVar7 = (char *)func_0x000180509315();
    if (in_R10 == *(longlong *)(uVar9 + 0x1b)) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
  }
  else {
    puVar5 = (uint *)(param_1 * 3);
    *puVar5 = *puVar5 >> 3 | *puVar5 << 0x1d;
    *(int *)(param_2 + 0x66) = *(int *)(param_2 + 0x66) << 0x1b;
    *(int *)(uVar11 + 0x260) = (int)param_1;
  }
  *pcVar7 = *pcVar7 + (char)pcVar7;
  *(int *)(uVar11 + 0x2c0) = *(int *)(uVar11 + 0x29c) + 4;
  *(ulonglong *)(uVar11 + 0x260) = uVar11 + 0x2d0;
  *(longlong *)(uVar11 + 600) = *(longlong *)(uVar11 + 0x310) + -0x50b6;
  if (*(short *)(uVar11 + 0x2ae) < 0x4ea) {
    do {
      uVar8 = *(undefined8 *)(uVar11 + 0x488);
      *(short *)(uVar11 + 0x2ae) = *(short *)(uVar11 + 0x2ae) + 0x360c;
      sVar1 = *(short *)(uVar11 + 0x2ae);
      *(int *)(uVar11 - 0x34) = *(int *)(uVar11 + 0x29c) + -0xc;
      *(undefined8 *)(uVar11 - 0x40) = uVar8;
      if (sVar1 < 0x2345) {
        *(undefined4 *)(uVar11 + 0x2c0) = *(undefined4 *)(uVar11 - 0x34);
        *(longlong *)(uVar11 + 0x4b8) =
             *(longlong *)(*(longlong *)(uVar11 - 0x40) + -0x193) + 0x4521;
        goto code_r0x000180509548;
      }
      *(short *)(uVar11 + 0x2ba) = *(short *)(uVar11 + 0x2ba) + 0x734a;
      *(ulonglong *)(uVar11 + 0x188) = uVar11 + 0x388;
      if (0x684f < *(short *)(uVar11 + 0x2ba)) {
        *(longlong *)(uVar11 + 0x60) = *(longlong *)(uVar11 + 0x468) + -0x1003;
        *(longlong *)(uVar11 + 0x50) = *(longlong *)(uVar11 + 0x3f0) + -0x6930;
        *(longlong *)(uVar11 + 0x58) = *(longlong *)(uVar11 + 0x480) + -0x2202;
        if (0x5bbc < *(short *)(uVar11 + 0x2ae)) goto code_r0x00018050a559;
        *(longlong *)(uVar11 + 0x2e0) = *(longlong *)(uVar11 + 0x60) + 0x40;
        *(int *)(uVar11 + 900) = **(int **)(uVar11 + 0x58) + 0x7b7e;
        *(int *)(uVar11 + 0x2c0) = *(int *)(uVar11 + 0x29c) + 0x10;
        *(longlong *)(uVar11 + 0x318) = *(longlong *)(uVar11 + 0x50) + 0x17d8;
        goto code_r0x000180509548;
      }
      *(undefined8 *)(uVar11 + 0x180) = *(undefined8 *)(uVar11 + 0x188);
    } while (0x108a < *(short *)(uVar11 + 0x2ba));
    if (**(longlong **)(uVar11 + 0x180) + -0x544 == *(longlong *)(uVar11 + 0x4f8) + -0x405d) {
      *(undefined2 *)(uVar11 + 0x2be) = 0x2346;
      *(undefined4 *)(uVar11 + 0x2c0) = 0x2d;
    }
    else {
      *(undefined4 *)(uVar11 + 0x2c0) = 0x31;
      *(undefined2 *)(uVar11 + 0x2b4) = 0x6aec;
    }
  }
  else {
    *(longlong *)(uVar11 + 0x108) = *(longlong *)(uVar11 + 0x260) + 0x198;
    if (*(short *)(uVar11 + 0x2ae) < 0x4e85) {
      *(int *)(uVar11 + 0x2c0) = *(int *)(uVar11 + 0x29c) + -0x19;
      *(undefined8 *)(uVar11 + 0x168) = *(undefined8 *)(uVar11 + 0x480);
      *(int *)(uVar11 + 0x11c) = *(int *)(uVar11 + 0x300) + -0x741;
      if (*(short *)(uVar11 + 0x2ae) < 0x4614) {
        *(short *)(uVar11 + 0x2ae) = *(short *)(uVar11 + 0x2ae) + 0x7d3b;
        *(longlong *)(uVar11 + 0x160) = *(longlong *)(uVar11 + 0x168) + -0x2202;
        if (*(short *)(uVar11 + 0x2ae) < 0x3838) goto code_r0x00018050b328;
        lVar4 = *(longlong *)(uVar11 + 0x428);
        piVar12 = *(int **)(uVar11 + 0x160);
        *piVar12 = *(int *)(uVar11 + 0x11c);
        *(longlong *)(uVar11 + 0x340) = *(longlong *)(lVar4 + -0x37f8) + 0x73ca;
        *(int *)(uVar11 + 0x4b4) = *piVar12 + 0x4cfd;
      }
      else {
        *(undefined2 *)(uVar11 + 0x2b0) = 0x28d2;
        *(undefined4 *)(uVar11 + 0x2c0) = 0x1f;
      }
    }
    else {
      **(longlong **)(uVar11 + 0x108) = *(longlong *)(uVar11 + 600) + 0x1003;
    }
  }
  goto code_r0x000180509548;
  while( true ) {
    if (*(short *)(uVar11 + 0x2b8) < 0xce6) {
      *(int *)(uVar11 + 0x2c0) = *(int *)(uVar11 + 0x29c) + 0x2e;
      *(longlong *)(*(longlong *)(uVar11 + 0x3f8) + -0x435e) =
           *(longlong *)(uVar11 + 0x4e8) + -0x5750;
      goto code_r0x000180509548;
    }
    *(short *)(uVar11 + 0x2ae) = *(short *)(uVar11 + 0x2ae) + 0x3346;
    *(undefined8 *)(uVar11 + 0x270) = *(undefined8 *)(uVar11 + 0x480);
    if (*(short *)(uVar11 + 0x2ae) < 0x4980) {
      lVar4 = *(longlong *)(uVar11 + 0x3f0);
      uVar2 = *(undefined4 *)(*(longlong *)(uVar11 + 0x270) + -0x2202);
      *(longlong *)(uVar11 + 0x10) = *(longlong *)(uVar11 + 1000) + -0x1ab3;
      uVar8 = *(undefined8 *)(uVar11 + 0x10);
      *(undefined4 *)(puVar10 + -0x10) = 1;
      *(undefined **)(puVar10 + -0x38) = &UNK_18050ab0c;
      iVar6 = FUN_180085400(lVar4 + -0x6930,uVar2,1,uVar8);
      *(int *)(uVar11 + 0x2c0) = -(-0x20 - *(int *)(uVar11 + 0x29c));
      *(int *)(uVar11 + 0x4c8) = iVar6 + 0x7166;
      goto code_r0x000180509548;
    }
    *(short *)(uVar11 + 0x2ba) = *(short *)(uVar11 + 0x2ba) + 0x4977;
    *(undefined8 *)(uVar11 + 0xd8) = *(undefined8 *)(uVar11 + 0x480);
    if (0x28a7 < *(short *)(uVar11 + 0x2ba)) {
      *(int *)(uVar11 + 0x2c0) = *(int *)(uVar11 + 0x29c) + -0x1a;
      *(longlong *)(uVar11 + 0x388) =
           -(-0x544 - (longlong)*(int *)(*(longlong *)(uVar11 + 0xd8) + -0x2202));
      goto code_r0x000180509548;
    }
    *(ulonglong *)(uVar11 + 0x250) = uVar11 + 0x450;
    if (0x573b < *(short *)(uVar11 + 0x2b8)) {
      lVar4 = **(longlong **)(uVar11 + 0x250);
      lVar3 = *(longlong *)(uVar11 + 0x4d0);
      *(int *)(uVar11 + 0x2c0) = *(int *)(uVar11 + 0x29c) + 0x16;
      *(longlong *)(uVar11 + 0x198) = *(longlong *)(uVar11 + 0x428) + -0x37f8;
      *(undefined **)(puVar10 + -0x28) = &UNK_180509bb5;
      uVar8 = func_0x0001807466ac(lVar4 + -0x672f,lVar3 + -0x7a55);
      **(undefined8 **)(uVar11 + 0x198) = uVar8;
      goto code_r0x000180509548;
    }
code_r0x00018050b328:
    *(longlong *)(uVar11 + 0x210) = *(longlong *)(uVar11 + 0x398) + -0x5fbd;
    if (0x2505 < *(short *)(uVar11 + 0x2ae)) break;
code_r0x00018050a559:
    if (*(short *)(uVar11 + 0x2ae) < 0x6fa8) {
      *(int *)(uVar11 + 0x2c0) = -(-0xd - *(int *)(uVar11 + 0x29c));
      *(int *)(*(longlong *)(uVar11 + 0x480) + -0x2202) = *(int *)(uVar11 + 0x32c) + -0x4e;
      goto code_r0x000180509548;
    }
    *(short *)(uVar11 + 0x2ae) = *(short *)(uVar11 + 0x2ae) + 0x16da;
    *(ulonglong *)(uVar11 + 200) = uVar11 + 0x408;
    *(int *)(uVar11 + 0xc4) = *(int *)(uVar11 + 0x494) + -0x2de4;
    if (*(short *)(uVar11 + 0x2ae) < 0x7377) {
      piVar12 = (int *)(**(longlong **)(uVar11 + 200) + -0x7508);
      *piVar12 = *(int *)(uVar11 + 0xc4);
      iVar6 = *piVar12;
      *(int *)(uVar11 + 0x2c0) = *(int *)(uVar11 + 0x29c) + -1;
      *(int *)(uVar11 + 0x430) = iVar6 + 0x544a;
      goto code_r0x000180509548;
    }
  }
  *(longlong *)(uVar11 + 0x370) = *(longlong *)(uVar11 + 0x210) + 0x27be;
  *(int *)(uVar11 + 0x2c0) = *(int *)(uVar11 + 0x29c) + -8;
code_r0x000180509548:
  do {
    uVar9 = (ulonglong)*(uint *)(uVar11 + 0x2c0);
    *(ulonglong *)(uVar11 + 0x2a0) = uVar9;
    *(uint *)(uVar11 + 0x29c) = *(uint *)(uVar11 + 0x2c0);
    *(ulonglong *)(uVar11 + 0x290) = uVar9 - 0x33;
  } while (0x32 < uVar9 && uVar9 - 0x33 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180509588. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18050b764 + *(int *)(&UNK_18050b764 + *(longlong *)(uVar11 + 0x2a0) * 4)))
            (*(longlong *)(uVar11 + 0x2a0),
             &UNK_18050b764 + *(int *)(&UNK_18050b764 + *(longlong *)(uVar11 + 0x2a0) * 4));
  return;
}

