
undefined8 *
FUN_180005390(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  puVar1 = operator_new(0x30);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    *puVar1 = framework::SingleRunParamBinding::vftable;
    puVar1[1] = 0;
    FUN_1800052b0(puVar1);
  }
  if (param_2 != 0) {
    FUN_180006920(param_2,puVar1,param_3,param_4,uVar2);
  }
  return puVar1;
}

