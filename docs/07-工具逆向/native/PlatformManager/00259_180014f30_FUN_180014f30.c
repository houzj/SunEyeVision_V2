
/* WARNING: Instruction at (ram,0x000180014f72) overlaps instruction at (ram,0x000180014f6f)
    */

void FUN_180014f30(longlong param_1,undefined8 param_2,ulonglong param_3)

{
  int iVar1;
  int iVar2;
  int iVar3;
  char *pcVar4;
  ulonglong uVar5;
  longlong lVar6;
  ulonglong unaff_RBP;
  ulonglong uVar7;
  longlong unaff_RDI;
  undefined1 in_ZF;
  undefined8 unaff_retaddr;
  
  pcVar4 = (char *)func_0x00018001cd29();
  if (!(bool)in_ZF) {
    *(longlong *)(param_1 + 0x11) = (longlong)(pcVar4 + *(longlong *)(param_1 + 0x11));
    *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
    uVar7 = unaff_RBP & 0x1a76;
    *pcVar4 = *pcVar4 + (char)pcVar4;
    while( true ) {
      uVar5 = (ulonglong)pcVar4 & 0xffffffff;
      *(ulonglong *)(uVar7 + 0x138) = uVar5;
      *(int *)(uVar7 + 0x134) = (int)pcVar4;
      *(ulonglong *)(uVar7 + 0x128) = uVar5 - 0x1f;
      if (uVar5 < 0x1f || uVar5 - 0x1f == 0) break;
      pcVar4 = (char *)(ulonglong)*(uint *)(uVar7 + 0x150);
    }
                    /* WARNING: Could not recover jumptable at 0x000180014fb2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_1800163a0 + *(int *)(&UNK_1800163a0 + *(longlong *)(uVar7 + 0x138) * 4)))
              (*(longlong *)(uVar7 + 0x138),
               &UNK_1800163a0 + *(int *)(&UNK_1800163a0 + *(longlong *)(uVar7 + 0x138) * 4),~param_3
               ,unaff_retaddr);
    return;
  }
  iVar1 = func_0x000180014700();
  iVar2 = FUN_1800147ac(*(undefined8 *)(unaff_RDI + 0x68),0x1808536e0,8);
  if (iVar2 != 0) {
    iVar2 = FUN_1800147ac(*(undefined8 *)(unaff_RDI + 0x68),0x1808536e8,9);
    if (iVar2 == 0) {
      iVar2 = FUN_1800147ac(*(undefined8 *)(unaff_RDI + 0x68),0x1808536f8,9);
      if (iVar2 == 0) {
        iVar2 = FUN_1800147ac(*(undefined8 *)(unaff_RDI + 0x68),0x180853710,9);
        if (iVar2 == 0) goto code_r0x000180014eec;
        iVar2 = 3;
      }
      else {
        iVar2 = 2;
      }
    }
    else {
      iVar2 = 1;
    }
    iVar3 = FUN_180013d40();
    if (iVar3 == 0) {
      lVar6 = (longlong)iVar2 * 0x80;
      (**(code **)(lVar6 + 0x1808525b8))(unaff_RBP - 0x50);
      (**(code **)(lVar6 + 0x1808525c0))(unaff_RBP - 0x50);
      (**(code **)(lVar6 + 0x1808525c8))(unaff_RBP - 0x50,unaff_RBP + 0x80);
      iVar1 = FUN_180014320(pcVar4 + 1,iVar1 + -1,unaff_RBP + 0x80,
                            *(undefined4 *)(lVar6 + 0x18085256c),1);
      if (iVar1 == 0) {
        FUN_180013cf8(&stack0x00000060);
      }
      else {
        FUN_180013cf8(&stack0x00000060);
      }
    }
  }
code_r0x000180014eec:
  FUN_180745b60(*(ulonglong *)(unaff_RBP + 0xc0) ^ (ulonglong)&stack0x00000000);
  return;
}

