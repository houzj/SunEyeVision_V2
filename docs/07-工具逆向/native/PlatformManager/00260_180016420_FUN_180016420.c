
longlong FUN_180016420(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  int *piVar1;
  undefined8 uVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  ulonglong uVar6;
  longlong lVar7;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  longlong unaff_R14;
  
  uVar6 = func_0x00018001d571();
  LOCK();
  uVar2 = *(undefined8 *)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar6;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar4 * auVar5,8);
  lVar7 = SUB168((auVar4 * auVar5) / auVar3,0);
  LOCK();
  *(undefined8 *)(unaff_R14 + 0x19) = uVar2;
  UNLOCK();
  if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) != 0) {
    return lVar7;
  }
  piVar1 = (int *)(lVar7 + -0x48);
  *piVar1 = *piVar1 + -1;
  return *(longlong *)(*(longlong *)(unaff_RBP + -0x48) + -0x5a58);
}

