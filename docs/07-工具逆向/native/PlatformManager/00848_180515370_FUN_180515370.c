
/* WARNING: Instruction at (ram,0x0001805153d5) overlaps instruction at (ram,0x0001805153d1)
    */

void FUN_180515370(undefined8 param_1,ulonglong param_2,ulonglong param_3)

{
  ulonglong uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined8 uVar6;
  char *pcVar7;
  ulonglong uVar8;
  longlong unaff_RBP;
  undefined8 unaff_R12;
  longlong unaff_R14;
  longlong unaff_R15;
  longlong unaff_retaddr;
  
  uVar6 = func_0x000180527133();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  LOCK();
  uVar1 = *(ulonglong *)(unaff_retaddr + 0x19);
  *(ulonglong *)(unaff_retaddr + 0x19) = param_3;
  UNLOCK();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar4._8_8_ = param_2;
  auVar4._0_8_ = uVar6;
  uVar8 = SUB168(auVar4 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar8;
  auVar5._8_8_ = uVar8;
  auVar5._0_8_ = SUB168(auVar4 / auVar2,0);
  pcVar7 = SUB168(auVar5 / auVar3,0);
  if (unaff_R14 != *(longlong *)(unaff_R15 + 0x1f)) {
    *pcVar7 = *pcVar7 + SUB161(auVar5 / auVar3,0);
    pcVar7[-1] = pcVar7[-1] + '1';
    register0x00000020 = (BADSPACEBASE *)(unaff_RBP + 8);
  }
  *(longlong *)((longlong)register0x00000020 + -8) = unaff_R15;
  *(undefined8 *)((longlong)register0x00000020 + -0x10) = unaff_R12;
  LOCK();
  *(ulonglong *)(*(longlong *)((longlong)register0x00000020 + -0x10) + 0x19) = ~uVar1;
  UNLOCK();
  do {
                    /* WARNING: Do nothing block with infinite loop */
  } while( true );
}

