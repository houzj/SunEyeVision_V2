
/* WARNING: Instruction at (ram,0x000180402199) overlaps instruction at (ram,0x000180402196)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x000180402089) */
/* WARNING: Removing unreachable block (ram,0x000180402193) */

void FUN_180402190(longlong param_1,ulonglong param_2,ulonglong param_3,longlong param_4)

{
  int *piVar1;
  byte *pbVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  longlong lVar5;
  undefined8 uVar6;
  longlong lVar7;
  byte bVar8;
  undefined8 *puVar9;
  longlong in_R10;
  ulonglong in_R11;
  undefined8 unaff_R12;
  undefined8 unaff_R13;
  undefined8 unaff_R14;
  undefined8 unaff_R15;
  byte in_CF;
  byte in_PF;
  byte in_AF;
  byte in_ZF;
  byte in_SF;
  byte in_TF;
  byte in_IF;
  bool bVar10;
  byte in_OF;
  byte in_NT;
  byte in_AC;
  byte in_VIF;
  byte in_VIP;
  byte in_ID;
  ulonglong uVar11;
  
  bVar10 = false;
  while( true ) {
    *(ulonglong *)((longlong)register0x00000020 + -8) =
         (ulonglong)(in_NT & 1) * 0x4000 | (ulonglong)(in_OF & 1) * 0x800 |
         (ulonglong)bVar10 * 0x400 | (ulonglong)(in_IF & 1) * 0x200 | (ulonglong)(in_TF & 1) * 0x100
         | (ulonglong)(in_SF & 1) * 0x80 | (ulonglong)(in_ZF & 1) * 0x40 |
         (ulonglong)(in_AF & 1) * 0x10 | (ulonglong)(in_PF & 1) * 4 | (ulonglong)(in_CF & 1) |
         (ulonglong)(in_ID & 1) * 0x200000 | (ulonglong)(in_VIP & 1) * 0x100000 |
         (ulonglong)(in_VIF & 1) * 0x80000 | (ulonglong)(in_AC & 1) * 0x40000;
                    /* WARNING: Bad instruction - Truncating control flow here */
    uVar11 = *(ulonglong *)((longlong)register0x00000020 + -8);
    in_NT = (uVar11 & 0x4000) != 0;
    bVar10 = (uVar11 & 0x400) != 0;
    in_IF = (uVar11 & 0x200) != 0;
    in_TF = (uVar11 & 0x100) != 0;
    in_AF = (uVar11 & 0x10) != 0;
    in_ID = (uVar11 & 0x200000) != 0;
    in_AC = (uVar11 & 0x40000) != 0;
    in_VIP = 0;
    in_VIF = 0;
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_18040219f;
    uVar6 = func_0x00018047aa50();
    *(undefined8 *)((longlong)register0x00000020 + -8) = unaff_R15;
    auVar3._8_8_ = 0;
    auVar3._0_8_ = param_2;
    auVar4._8_8_ = param_2;
    auVar4._0_8_ = uVar6;
    lVar7 = SUB168(auVar4 / auVar3,0);
    param_2 = SUB168(auVar4 % auVar3,0);
    *(undefined8 *)((longlong)register0x00000020 + -0x10) = unaff_R15;
    uVar11 = ~param_3;
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar7;
    *(undefined8 *)((longlong)register0x00000020 + -0x18) = unaff_R13;
    if (in_R10 != *(longlong *)(in_R11 + 0x1b)) {
      piVar1 = (int *)(lVar7 + -0x21);
      *piVar1 = *piVar1 + 1;
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    in_R11 = *(ulonglong *)((longlong)register0x00000020 + -0x18);
    *(undefined8 *)((longlong)register0x00000020 + -0x10) = unaff_R14;
    lVar5 = *(longlong *)((longlong)register0x00000020 + -0x10);
    lVar7 = *(longlong *)(in_R11 + 0x1b);
    *(undefined8 *)((longlong)register0x00000020 + -0x10) = unaff_R15;
    LOCK();
    param_3 = *(ulonglong *)(param_4 + 0x19);
    *(ulonglong *)(param_4 + 0x19) = uVar11;
    UNLOCK();
    *(undefined8 *)((longlong)register0x00000020 + -0x18) = unaff_R12;
    in_R11 = in_R11 & 0xffffffffffffff00;
    puVar9 = (undefined8 *)((longlong)register0x00000020 + -0x20);
    register0x00000020 = (BADSPACEBASE *)((longlong)register0x00000020 + -0x20);
    *puVar9 = unaff_R15;
    if (lVar5 - lVar7 != *(longlong *)(in_R11 + 0x1b)) break;
    pbVar2 = (byte *)(param_1 + -0x74);
    bVar8 = (byte)(param_1 + -1);
    in_CF = CARRY1(*pbVar2,bVar8);
    in_OF = SCARRY1(*pbVar2,bVar8);
    *pbVar2 = *pbVar2 + bVar8;
    in_SF = (char)*pbVar2 < '\0';
    in_ZF = *pbVar2 == 0;
    in_PF = (POPCOUNT(*pbVar2) & 1U) == 0;
    in_R10 = 0;
    param_1 = param_1 + -1;
  }
  do {
                    /* WARNING: Do nothing block with infinite loop */
  } while( true );
}

