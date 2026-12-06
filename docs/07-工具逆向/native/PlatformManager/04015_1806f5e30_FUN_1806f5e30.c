
undefined8 FUN_1806f5e30(longlong param_1,int param_2,longlong *param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong lStack_58;
  longlong lStack_50;
  undefined8 uStack_48;
  int iStack_40;
  undefined8 uStack_3c;
  undefined2 uStack_34;
  int iStack_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined8 uStack_18;
  undefined8 uStack_10;
  
  lStack_50 = param_2 + param_1;
  uStack_48 = 0;
  uStack_3c = 0;
  uStack_34 = 0;
  uStack_2c = 0;
  uStack_28 = 0x4000000;
  uStack_24 = 0x2000000;
  uStack_20 = uRam0000000180852068;
  uStack_1c = uRam0000000180852068;
  uStack_18 = 0;
  uStack_10 = 0;
  lStack_58 = param_1;
  iStack_40 = param_2;
  iStack_30 = param_2;
  (**(code **)(*param_3 + 0x30))(param_3);
  cVar1 = (**(code **)(*param_3 + 0x50))(param_3,&lStack_58);
  if ((cVar1 == '\0') || ((char)uStack_34 == '\0')) {
    uVar2 = 0;
  }
  else {
    uVar2 = 1;
  }
  FUN_1806f7480(&lStack_58);
  return uVar2;
}

