
undefined8 * FUN_1800070e0(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 != 0) {
    puVar1 = (undefined8 *)
             FUN_1801a49f0(param_1,&framework::ModuleConfig::RTTI_Type_Descriptor,0x38);
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = framework::ModuleConfig::vftable;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      *(undefined4 *)(puVar1 + 6) = 0;
    }
    FUN_1801a4990(param_1,puVar1,&LAB_180007320);
    return puVar1;
  }
  puVar1 = operator_new(0x38);
  if (puVar1 == (undefined8 *)0x0) {
    return (undefined8 *)0x0;
  }
  *puVar1 = framework::ModuleConfig::vftable;
  puVar1[1] = 0;
  puVar1[3] = 0;
  puVar1[4] = 0;
  puVar1[5] = 0;
  puVar1[2] = 0;
  *(undefined4 *)(puVar1 + 6) = 0;
  return puVar1;
}

