
undefined8 FUN_1801c39b0(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  void *pvVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  pvVar1 = operator_new(0xe8);
  if (pvVar1 == (void *)0x0) {
    uVar2 = 0;
  }
  else {
    uVar2 = FUN_1801b4f70(pvVar1);
  }
  if (param_2 != 0) {
    FUN_1801b4a30(param_2,uVar2,param_3,param_4,uVar3);
  }
  return uVar2;
}

