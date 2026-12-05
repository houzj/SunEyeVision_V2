
undefined8 *
FUN_1800072a0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)
           FUN_1801a49f0(param_1,&framework::SingleRunParamBinding::RTTI_Type_Descriptor,0x30,
                         param_4,0xfffffffffffffffe);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    *puVar1 = framework::SingleRunParamBinding::vftable;
    puVar1[1] = 0;
    FUN_1800052b0(puVar1);
  }
  FUN_1801a4990(param_1,puVar1,&LAB_180007320);
  return puVar1;
}

