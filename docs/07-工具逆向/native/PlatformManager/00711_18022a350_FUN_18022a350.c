
void FUN_18022a350(longlong param_1,ulonglong param_2)

{
  char *pcVar1;
  byte bVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  byte *pbVar8;
  ulonglong uVar9;
  longlong unaff_RBP;
  
  uVar7 = func_0x0001802fb1f0();
  auVar3._8_8_ = 0;
  auVar3._0_8_ = param_2;
  auVar4._8_8_ = param_2;
  auVar4._0_8_ = uVar7;
  pbVar8 = SUB168(auVar4 / auVar3,0);
  pcVar1 = (char *)((param_1 + -1) * 5 + -0x7b);
  *pcVar1 = *pcVar1 + (char)(param_1 + -1);
  *pbVar8 = *pbVar8 << 1 | (char)*pbVar8 < '\0';
  bVar2 = *pbVar8;
  cVar5 = SUB161(auVar4 / auVar3,0);
  *pbVar8 = *pbVar8 + cVar5;
  if (*pbVar8 == 0 || SCARRY1(bVar2,cVar5) != (char)*pbVar8 < '\0') {
    *(undefined4 *)(unaff_RBP + 0x100) = 10;
    *(undefined2 *)(unaff_RBP + 0xfc) = 0x4a74;
  }
  else {
    **(undefined8 **)(unaff_RBP + 0xd0) = FUN_1802d2170;
    iVar6 = FUN_180073d88();
    *(int *)(unaff_RBP + 0x100) = *(int *)(unaff_RBP + 0xe4) + 8;
    *(int *)(unaff_RBP + 0x150) = iVar6 + 2;
  }
  do {
    uVar9 = (ulonglong)*(uint *)(unaff_RBP + 0x100);
    *(ulonglong *)(unaff_RBP + 0xe8) = uVar9;
    *(uint *)(unaff_RBP + 0xe4) = *(uint *)(unaff_RBP + 0x100);
    *(ulonglong *)(unaff_RBP + 0xd8) = uVar9 - 0x19;
  } while (0x18 < uVar9 && uVar9 - 0x19 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018022a3df. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18022b2e4 + *(int *)(&UNK_18022b2e4 + *(longlong *)(unaff_RBP + 0xe8) * 4)))
            (*(longlong *)(unaff_RBP + 0xe8),
             &UNK_18022b2e4 + *(int *)(&UNK_18022b2e4 + *(longlong *)(unaff_RBP + 0xe8) * 4));
  return;
}

