
void FUN_180392ea0(void)

{
  int iVar1;
  uint uVar2;
  longlong lVar3;
  ulonglong uVar4;
  longlong unaff_RBP;
  longlong lVar5;
  byte in_CF;
  
  lVar3 = func_0x0001803b1f2f();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  iVar1 = *(int *)(lVar3 + -0x73);
  uVar2 = (int)lVar3 + 1;
  *(char *)(ulonglong)uVar2 = *(char *)(ulonglong)uVar2 + (char)uVar2;
  *(ulonglong *)(unaff_RBP + 0xe8) = (ulonglong)((0x2632 - iVar1) - (uint)in_CF) + 0x30;
  if (*(short *)(unaff_RBP + 0x120) < (short)uVar2) {
    lVar5 = **(longlong **)(unaff_RBP + 0xe8) + -0x262f;
    lVar3 = *(longlong *)(unaff_RBP + 0x1e0);
    *(int *)(unaff_RBP + 0x130) = *(int *)(unaff_RBP + 0x10c) + -0xb;
    *(longlong *)(*(longlong *)(unaff_RBP + 0x150) + -0x336a) = lVar5;
    lVar3 = *(longlong *)(lVar3 + -0x6632);
    *(undefined1 *)(unaff_RBP + 0x180) = 0;
    *(bool *)(unaff_RBP + 0x180) = lVar3 == lVar5;
  }
  else {
    *(int *)(unaff_RBP + -0x14) = *(int *)(unaff_RBP + 0x10c) + 3;
    *(longlong *)(unaff_RBP + -0x20) = unaff_RBP + 0x140;
    if (*(short *)(unaff_RBP + 0x124) < 0x2de1) {
      *(undefined8 *)(unaff_RBP + -0x30) = *(undefined8 *)(unaff_RBP + 0x1f8);
      if (*(short *)(unaff_RBP + 0x120) < 0x4c41) {
        *(int *)(unaff_RBP + 0x130) = -(-2 - *(int *)(unaff_RBP + 0x10c));
        *(longlong *)(*(longlong *)(unaff_RBP + 0x200) + -0x4b38) =
             *(longlong *)(unaff_RBP + -0x30) + -0x4272;
      }
      else {
        *(undefined4 *)(unaff_RBP + 0x130) = 0x12;
        *(undefined2 *)(unaff_RBP + 0x11c) = 0x772e;
      }
    }
    else {
      *(undefined4 *)(unaff_RBP + 0x130) = *(undefined4 *)(unaff_RBP + -0x14);
      *(undefined4 *)(*(longlong *)(*(longlong *)(unaff_RBP + -0x20) + 0x60) + -0x51) = 2;
    }
  }
  do {
    uVar4 = (ulonglong)*(uint *)(unaff_RBP + 0x130);
    *(ulonglong *)(unaff_RBP + 0x110) = uVar4;
    *(uint *)(unaff_RBP + 0x10c) = *(uint *)(unaff_RBP + 0x130);
    *(ulonglong *)(unaff_RBP + 0x100) = uVar4 - 0x1d;
  } while (0x1c < uVar4 && uVar4 - 0x1d != 0);
                    /* WARNING: Could not recover jumptable at 0x000180392f6c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180393fc4 + *(int *)(&UNK_180393fc4 + *(longlong *)(unaff_RBP + 0x110) * 4)))
            (*(longlong *)(unaff_RBP + 0x110),
             &UNK_180393fc4 + *(int *)(&UNK_180393fc4 + *(longlong *)(unaff_RBP + 0x110) * 4));
  return;
}

