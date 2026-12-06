
undefined8 FUN_18000f930(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  void *pvVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  if (param_1 == 0) {
    pvVar1 = operator_new(0x88);
    if (pvVar1 == (void *)0x0) {
      uVar2 = 0;
    }
    else {
      uVar2 = FUN_18000a070(pvVar1);
    }
  }
  else {
    lVar3 = FUN_1801a49f0(param_1,&vm::FieldResult::RTTI_Type_Descriptor,0x88,param_4,
                          0xfffffffffffffffe);
    if (lVar3 == 0) {
      uVar2 = 0;
    }
    else {
      uVar2 = FUN_18000a070(lVar3);
    }
    FUN_1801a4990(param_1,uVar2,&LAB_180007320);
  }
  return uVar2;
}

