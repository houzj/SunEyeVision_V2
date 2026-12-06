
undefined8 FUN_180715420(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar1 = func_0x000180745d1e(0xe8);
  if (lVar1 == 0) {
    uVar2 = 0;
  }
  else {
    uVar2 = FUN_1807069a0(lVar1);
  }
  if (param_2 != 0) {
    func_0x000180706240(param_2,uVar2,param_3,param_4,uVar3);
  }
  return uVar2;
}

