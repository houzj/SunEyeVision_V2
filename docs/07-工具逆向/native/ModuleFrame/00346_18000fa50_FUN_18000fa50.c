
undefined8 *
FUN_18000fa50(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)
           FUN_1801a49f0(param_1,&vm::ModuleResultPB::RTTI_Type_Descriptor,0x38,param_4,
                         0xfffffffffffffffe);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = vm::ModuleResultPB::vftable;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[5] = 0;
    FUN_18000c800(puVar1);
  }
  FUN_1801a4990(param_1,puVar1,&LAB_180007320);
  return puVar1;
}

