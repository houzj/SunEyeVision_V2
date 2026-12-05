
void FUN_18002d7e0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined8 uVar3;
  undefined1 local_290 [648];
  
  uVar3 = 0xfffffffffffffffe;
  uVar1 = FUN_1800270f0(local_290);
  FUN_18002d8a0(param_1 + 1000,uVar1,param_3,param_4,uVar3);
  FUN_18002d4b0(local_290);
  FUN_1800343d0(param_1 + 0x670);
  FUN_180033220(param_1 + 0x4b0);
  FUN_1800335b0(param_1 + 0x4c8);
  FUN_180033900(param_1 + 0x4e0);
  FUN_180033dd0(param_1 + 0x4f8);
  FUN_1800342c0(param_1 + 0x670,1);
  FUN_18002eca0(param_1);
  lVar2 = 2;
  do {
    FUN_18002df00(param_1);
    lVar2 = lVar2 + -1;
  } while (lVar2 != 0);
  return;
}

