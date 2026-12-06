
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x00018025fdc8) */

void FUN_18025fc40(undefined8 param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  longlong lVar1;
  int iVar2;
  char *pcVar3;
  ulonglong uVar4;
  longlong unaff_RBX;
  undefined8 *puVar5;
  longlong unaff_RBP;
  longlong unaff_RDI;
  undefined8 unaff_R12;
  undefined8 unaff_R15;
  byte in_ZF;
  bool bVar6;
  undefined1 auStackX_8 [8];
  undefined1 auStackX_10 [24];
  
  bVar6 = (in_ZF & 1) != 0;
  pcVar3 = (char *)func_0x00018031d6d0();
  puVar5 = (undefined8 *)auStackX_8;
  if (bVar6) {
    puVar5 = (undefined8 *)auStackX_10;
    param_2 = *(undefined8 *)(unaff_RBX + 0x13);
    unaff_RDI = param_3 + 0x18;
  }
  pcRam0000000000001c63 = pcVar3 + (longlong)pcRam0000000000001c63;
  puVar5[1] = unaff_R15;
  if (pcRam0000000000001c63 == (char *)0x0) {
    if (unaff_RDI == 0) {
      param_3 = (param_3 - param_4) - 0x4d81;
      *(ulonglong *)(unaff_RBP + 0x2e8) = 0x1c52 - param_3;
    }
    else {
      *(undefined8 **)(unaff_RBP + 0x15) = puVar5 + 1;
      *puVar5 = &UNK_18025fcaa;
      func_0x00018025fdea();
      param_3 = ~param_3;
      puVar5[1] = unaff_R12;
    }
  }
  else {
    *puVar5 = param_2;
    *pcVar3 = *pcVar3 + (char)pcVar3;
    *(int *)(unaff_RBP + 0x220) = *(int *)(unaff_RBP + 0x20c) + -6;
    lVar1 = *(longlong *)(unaff_RBP + 0x2b8);
    *(undefined8 *)(unaff_RBP + 0x1c8) = *(undefined8 *)(unaff_RBP + 0x1d0);
    *(undefined4 *)(puVar5 + -2) = 0x1c;
    *(int *)(unaff_RBP + 0x1c4) = (int)pcVar3;
    puVar5[-7] = &UNK_18025fe77;
    iVar2 = FUN_180088df0(param_4 + -0x7823,lVar1 + -0x7ec4);
    param_3 = (ulonglong)(uint)-(-0x792b - iVar2);
    *(int *)(unaff_RBP + 0x300) = -(-0x792b - iVar2);
  }
  do {
    uVar4 = (ulonglong)*(uint *)(unaff_RBP + 0x220);
    *(ulonglong *)(unaff_RBP + 0x210) = uVar4;
    *(uint *)(unaff_RBP + 0x20c) = *(uint *)(unaff_RBP + 0x220);
    *(ulonglong *)(unaff_RBP + 0x200) = uVar4 - 0x16;
  } while (0x15 < uVar4 && uVar4 - 0x16 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018025fcf4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180261750 + *(int *)(&UNK_180261750 + *(longlong *)(unaff_RBP + 0x210) * 4)))
            (*(longlong *)(unaff_RBP + 0x210),
             &UNK_180261750 + *(int *)(&UNK_180261750 + *(longlong *)(unaff_RBP + 0x210) * 4),
             param_3);
  return;
}

