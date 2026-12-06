
/* WARNING: Instruction at (ram,0x00018012b532) overlaps instruction at (ram,0x00018012b52f)
    */
/* WARNING: Removing unreachable block (ram,0x00018012b5a2) */

void FUN_18012b4c0(ulonglong param_1,uint param_2)

{
  uint *puVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  longlong unaff_RBP;
  longlong in_R10;
  uint7 in_register_00000099;
  longlong unaff_R14;
  longlong unaff_R15;
  bool bVar4;
  bool bVar5;
  
  uVar2 = func_0x000180138e89();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  if (unaff_R14 == *(longlong *)(unaff_R15 + 0x1f)) {
    **(ulonglong **)(unaff_RBP + 8) = (ulonglong)(param_2 - (int)uVar2);
    do {
      uVar2 = (ulonglong)*(uint *)(unaff_RBP + 0x70);
      *(ulonglong *)(unaff_RBP + 0x60) = uVar2;
      *(uint *)(unaff_RBP + 0x5c) = *(uint *)(unaff_RBP + 0x70);
      *(ulonglong *)(unaff_RBP + 0x50) = uVar2 - 0xf;
    } while (0xe < uVar2 && uVar2 - 0xf != 0);
                    /* WARNING: Could not recover jumptable at 0x00018012ac38. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_18012b474 + *(int *)(&UNK_18012b474 + *(longlong *)(unaff_RBP + 0x60) * 4)))
              (*(longlong *)(unaff_RBP + 0x60),
               &UNK_18012b474 + *(int *)(&UNK_18012b474 + *(longlong *)(unaff_RBP + 0x60) * 4));
    return;
  }
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + uVar2;
  if (in_R10 == *(longlong *)((ulonglong)in_register_00000099 * 0x100 + 0x1b)) {
    puVar1 = (uint *)(param_1 - 0x3576b738);
    *puVar1 = *puVar1 >> 8 | *puVar1 << 0x18;
    bVar4 = param_2 < 0xf;
    uVar3 = (ulonglong)(param_2 - 0xf);
    bVar5 = param_2 - 0xf == 0;
    while( true ) {
      *(ulonglong *)(unaff_RBP + 0x40) = param_1;
      *(int *)(unaff_RBP + 0x3c) = (int)uVar2;
      *(ulonglong *)(unaff_RBP + 0x30) = uVar3;
      if (bVar4 || bVar5) break;
code_r0x00018012b532:
      uVar2 = (ulonglong)*(uint *)(unaff_RBP + 0x50);
      bVar4 = uVar2 < 0xf;
      uVar3 = uVar2 - 0xf;
      bVar5 = uVar3 == 0;
      param_1 = uVar2;
    }
                    /* WARNING: Could not recover jumptable at 0x00018012b563. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_18012bd54 + *(int *)(&UNK_18012bd54 + *(longlong *)(unaff_RBP + 0x40) * 4)))
              (*(longlong *)(unaff_RBP + 0x40),
               &UNK_18012bd54 + *(int *)(&UNK_18012bd54 + *(longlong *)(unaff_RBP + 0x40) * 4));
    return;
  }
  *(undefined4 *)(unaff_RBP + 0x50) = 8;
  *(undefined2 *)(unaff_RBP + 0x4a) = 0x365f;
  goto code_r0x00018012b532;
}

