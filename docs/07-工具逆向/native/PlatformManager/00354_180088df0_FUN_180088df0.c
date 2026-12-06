
void FUN_180088df0(undefined8 param_1,longlong param_2,undefined4 param_3,undefined8 param_4,
                  undefined4 param_5)

{
  int iVar1;
  undefined4 uStack_2c;
  undefined8 uStack_28;
  longlong lStack_20;
  undefined4 uStack_14;
  undefined8 uStack_10;
  undefined4 uStack_4;
  
  uStack_4 = param_5;
  uStack_2c = 0x22;
  uStack_28 = param_1;
  lStack_20 = param_2;
  uStack_14 = param_3;
  uStack_10 = param_4;
  func_0x0001800852fc(param_1);
  FUN_180085310(uStack_28,0x100,&uStack_2c,4);
  FUN_180085310(uStack_28,0x107,&uStack_14,4);
  if (lStack_20 != 0) {
    iVar1 = func_0x00018074668e(lStack_20);
    FUN_180085310(uStack_28,0x108,lStack_20,iVar1 + 1);
  }
  FUN_180085310(uStack_28,0x701,uStack_10,uStack_4);
  FUN_180085144(uStack_28);
  return;
}

