
undefined8 FUN_18008d490(int param_1,longlong param_2,int param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [12];
  undefined8 uVar3;
  longlong lStack_38;
  int iStack_2c;
  longlong lStack_28;
  
  lStack_28 = 0;
  if (param_1 == 2) {
    auVar2._8_4_ = 0;
    auVar2._0_8_ = (longlong)param_3;
    iStack_2c = SUB124(auVar2 / ZEXT812(0x24),0);
    lStack_38 = func_0x0001807466ac((longlong)iStack_2c,0x1c);
    if (lStack_38 == 0) {
      return 0;
    }
    FUN_18008d5b0(param_2,iStack_2c,lStack_38);
    lStack_28 = lStack_38;
  }
  else {
    auVar1._8_8_ = 0;
    auVar1._0_8_ = (longlong)param_3;
    iStack_2c = SUB164(auVar1 / ZEXT816(0x1c),0);
    lStack_38 = param_2;
  }
  func_0x00018074608e(lStack_28);
  uVar3 = FUN_18008d7c0(lStack_38,iStack_2c);
  return uVar3;
}

