
/* WARNING: Instruction at (ram,0x0001800fddf2) overlaps instruction at (ram,0x0001800fddf0)
    */
/* WARNING: Removing unreachable block (ram,0x0001800fdde4) */
/* WARNING: Removing unreachable block (ram,0x0001800fddf2) */

void FUN_1800fdd50(longlong param_1,int param_2,ulonglong param_3,longlong param_4)

{
  undefined8 uVar1;
  undefined4 uVar2;
  longlong lVar3;
  int *piVar4;
  undefined1 *puVar5;
  undefined1 *unaff_RBP;
  longlong unaff_RSI;
  ulonglong uVar6;
  longlong lVar7;
  longlong in_R10;
  ulonglong uVar8;
  undefined8 unaff_R12;
  longlong unaff_R13;
  undefined8 unaff_R14;
  longlong in_FS_OFFSET;
  byte in_ZF;
  bool bVar9;
  float10 in_ST0;
  float10 in_ST1;
  float10 in_ST2;
  float10 in_ST3;
  float10 in_ST4;
  float10 in_ST5;
  float10 in_ST6;
  float10 in_ST7;
  ulonglong unaff_retaddr;
  
  bVar9 = (in_ZF & 1) != 0;
  lVar3 = func_0x000180117823();
  if (bVar9) {
    *(int *)(in_FS_OFFSET + lVar3) = *(int *)(in_FS_OFFSET + lVar3) + (int)lVar3;
    *(char *)(param_1 + 0x185754ea) = *(char *)(param_1 + 0x185754ea) + (char)lVar3;
    *(int *)(unaff_RBP + 0x180) = param_2 + 0x42185764;
    in_R10 = *(longlong *)(unaff_RBP + 0x270) + -0x7443;
    lVar7 = *(longlong *)(unaff_RBP + 0x1c0) + (param_3 - 0x6487);
    piVar4 = (int *)(param_1 + 200);
  }
  else {
    piVar4 = (int *)0x26b2;
    uVar8 = unaff_retaddr & 0xffffffffffffff00;
    LOCK();
    uVar6 = *(ulonglong *)(param_4 + 0x19);
    *(ulonglong *)(param_4 + 0x19) = param_3;
    UNLOCK();
    puVar5 = (undefined1 *)register0x00000020;
    while( true ) {
      in_R10 = in_R10 - *(longlong *)(uVar8 + 0x1b);
      *(undefined8 *)(puVar5 + -8) = unaff_R14;
      *(longlong *)(puVar5 + -0x10) = lVar3;
      *(longlong *)(puVar5 + -0x18) = unaff_R13;
      *(undefined **)(puVar5 + -0x20) = &UNK_1800fdda7;
      func_0x0001800fdbe7();
      *(undefined8 *)(puVar5 + -0x20) = unaff_R14;
      *(undefined **)(puVar5 + -0x28) = &UNK_1800fddae;
      lVar3 = func_0x0001800fdd0e();
      uVar6 = ~uVar6;
      lVar7 = *(longlong *)(puVar5 + -0x20);
      *(longlong *)(puVar5 + -0x20) = unaff_R13;
      lVar3 = lVar3 * unaff_RSI;
      *(undefined8 *)(puVar5 + -0x28) = unaff_R12;
      uVar8 = *(ulonglong *)(puVar5 + -0x28);
      if (uVar6 == 0xffffffffffffffe8) break;
      *(int *)(unaff_RBP + -0x79) = (int)in_ST0;
      *piVar4 = (*piVar4 + -0xf000000) - (uint)(uVar6 != 0xffffffffffffffe8);
      *(char *)((longlong)piVar4 + 0x56) = *(char *)((longlong)piVar4 + 0x56) + (char)piVar4;
      puVar5 = puVar5 + -0x20;
      in_ST0 = in_ST1;
      in_ST1 = in_ST2;
      in_ST2 = in_ST3;
      in_ST3 = in_ST4;
      in_ST4 = in_ST5;
      in_ST5 = in_ST6;
      in_ST6 = in_ST7;
    }
    if (unaff_R13 == -0xcfe) {
      *(longlong *)((longlong)piVar4 + 0x11) = *(longlong *)((longlong)piVar4 + 0x11) + lVar3;
      goto code_r0x0001800fde00;
    }
    register0x00000020 = (BADSPACEBASE *)(puVar5 + -0x20);
    *(undefined1 **)(puVar5 + -0x20) = unaff_RBP;
    unaff_RBP = puVar5 + -0x20;
  }
  *(int **)(unaff_RBP + 0x128) = piVar4;
  *(longlong *)(unaff_RBP + 0x120) = in_R10;
  *(longlong *)(unaff_RBP + 0x118) = lVar7;
  if (*(short *)(unaff_RBP + 0x17a) < (short)lVar3) {
    *(longlong *)(unaff_RBP + 0x90) = -(-0x2f - *(longlong *)(unaff_RBP + 0x120));
    *(undefined8 *)(unaff_RBP + 0x98) = *(undefined8 *)(unaff_RBP + 0x128);
    if (*(short *)(unaff_RBP + 0x17a) < 0x25f1) {
      **(undefined8 **)(unaff_RBP + 0x98) = *(undefined8 *)(unaff_RBP + 0x90);
      *(longlong *)(unaff_RBP + 0x218) = **(longlong **)(unaff_RBP + 0x118) + 0x34d3;
    }
    else {
      do {
        *(undefined8 *)(unaff_RBP + 0x150) =
             *(undefined8 *)(*(longlong *)(unaff_RBP + 0x1c0) + -0x6487);
      } while (0x8ce < *(short *)(unaff_RBP + 0x17a));
      *(int *)(unaff_RBP + 0x180) = *(int *)(unaff_RBP + 0x164) + 9;
      *(longlong *)(unaff_RBP + 0x198) = *(longlong *)(unaff_RBP + 0x150) + 0x40c;
    }
  }
  else {
    *(int *)(unaff_RBP + 0x14) = *(int *)(unaff_RBP + 0x164) + -0x15;
    *(undefined1 **)(unaff_RBP + 8) = unaff_RBP + 0x288;
    if (*(short *)(unaff_RBP + 0x17c) < 0x421c) {
      *(undefined4 *)(unaff_RBP + 0x180) = *(undefined4 *)(unaff_RBP + 0x14);
      *(int *)(*(longlong *)(unaff_RBP + 0x1a0) + -0xa6d) = **(int **)(unaff_RBP + 8) + -0x5426;
    }
    else {
      do {
        *(undefined8 *)(unaff_RBP + 0x40) = *(undefined8 *)(unaff_RBP + 0x280);
        *(longlong *)(unaff_RBP + 0x38) = *(longlong *)(unaff_RBP + 0x1d0) + -0x3b59;
        if (0x2265 < *(short *)(unaff_RBP + 0x17a)) {
          lVar3 = *(longlong *)(unaff_RBP + 0x40);
          *(int *)(unaff_RBP + 0x180) = *(int *)(unaff_RBP + 0x164) + 2;
          lVar7 = *(longlong *)(unaff_RBP + 600);
          uVar1 = *(undefined8 *)(unaff_RBP + 0x38);
          *(longlong *)(unaff_RBP + -0x48) = *(longlong *)(unaff_RBP + 0x230) + -0x1ee0;
          *(undefined **)((longlong)register0x00000020 + -0x28) = &UNK_1800fed83;
          uVar2 = FUN_1800327c0(uVar1,lVar3 + -0x3a1e,lVar7 + -0x2f,0x20);
          **(undefined4 **)(unaff_RBP + -0x48) = uVar2;
          goto code_r0x0001800fde00;
        }
        *(short *)(unaff_RBP + 0x17a) = *(short *)(unaff_RBP + 0x17a) + 0x77cd;
        *(undefined1 **)(unaff_RBP + 200) = unaff_RBP + 0x218;
      } while (*(short *)(unaff_RBP + 0x17a) < 0x4be1);
      lVar3 = **(longlong **)(unaff_RBP + 200);
      *(int *)(unaff_RBP + 0x180) = *(int *)(unaff_RBP + 0x164) + -6;
      *(longlong *)(unaff_RBP + 0x280) = lVar3 + 0x5c7;
    }
  }
code_r0x0001800fde00:
  do {
    uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x180);
    *(ulonglong *)(unaff_RBP + 0x168) = uVar6;
    *(uint *)(unaff_RBP + 0x164) = *(uint *)(unaff_RBP + 0x180);
    *(ulonglong *)(unaff_RBP + 0x158) = uVar6 - 0x1d;
  } while (0x1c < uVar6 && uVar6 - 0x1d != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800fde40. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800ff118 + *(int *)(&UNK_1800ff118 + *(longlong *)(unaff_RBP + 0x168) * 4)))
            (*(longlong *)(unaff_RBP + 0x168),
             &UNK_1800ff118 + *(int *)(&UNK_1800ff118 + *(longlong *)(unaff_RBP + 0x168) * 4));
  return;
}

