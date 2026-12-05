
void FUN_1801a63e0(undefined8 param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  code *pcVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  longlong unaff_RBP;
  
  uVar6 = func_0x0001801e13e5();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar6;
  uVar7 = SUB168(auVar3 % auVar1,0);
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar7;
  auVar4._8_8_ = uVar7;
  auVar4._0_8_ = SUB168(auVar3 / auVar1,0);
  LOCK();
  UNLOCK();
  LOCK();
  UNLOCK();
  func_0x0001801a623a(param_1,SUB168(auVar4 % auVar2,0));
  pcVar5 = (code *)swi(7);
  (*pcVar5)();
  pcVar5 = (code *)swi(3);
  (*pcVar5)();
  return;
}

